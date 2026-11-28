//! Classify text locally using the Classify runtime.

use serde_json::{json, Value};
use std::collections::BTreeMap;
use std::io::{self, BufRead, BufReader, Write};
use std::process::{Child, ChildStdin, ChildStdout, Command, Stdio};
use std::sync::Mutex;

static SESSION: Mutex<Option<Session>> = Mutex::new(None);

struct Session {
    child: Child,
    input: ChildStdin,
    output: BufReader<ChildStdout>,
}

#[cfg(not(windows))]
fn worker_command() -> io::Result<Command> {
    let mut command = Command::new("/bin/sh");
    command.args(["-c", include_str!("../bootstrap.sh")]);
    Ok(command)
}

#[cfg(windows)]
fn worker_command() -> io::Result<Command> {
    use std::path::PathBuf;
    let root =
        std::env::var_os("SystemRoot").ok_or_else(|| io::Error::other("missing SystemRoot"))?;
    let shell = PathBuf::from(root).join(r"System32\WindowsPowerShell\v1.0\powershell.exe");
    let mut bootstrap = Command::new(shell)
        .args([
            "-NoProfile",
            "-NonInteractive",
            "-Command",
            "& ([ScriptBlock]::Create([Console]::In.ReadToEnd()))",
        ])
        .stdin(Stdio::piped())
        .stdout(Stdio::piped())
        .stderr(Stdio::inherit())
        .spawn()?;
    bootstrap
        .stdin
        .take()
        .expect("piped stdin")
        .write_all(include_bytes!("../install.ps1"))?;
    let install = bootstrap.wait_with_output()?;
    if !install.status.success() {
        return Err(io::Error::other("Classify installation failed"));
    }
    let path = String::from_utf8(install.stdout).map_err(io::Error::other)?;
    let exe = PathBuf::from(path.trim());
    let profile = exe.with_file_name("model").join("profile.json");
    let mut command = Command::new(exe);
    command.arg("infer").arg("--profile").arg(profile);
    Ok(command)
}

impl Session {
    fn start() -> io::Result<Self> {
        let mut command = worker_command()?;
        let mut child = command
            .stdin(Stdio::piped())
            .stdout(Stdio::piped())
            .spawn()?;
        Ok(Self {
            input: child.stdin.take().expect("piped stdin"),
            output: BufReader::new(child.stdout.take().expect("piped stdout")),
            child,
        })
    }

    fn request(&mut self, payload: &Value) -> io::Result<Value> {
        writeln!(self.input, "{payload}")?;
        self.input.flush()?;
        let mut line = String::new();
        self.output.read_line(&mut line)?;
        Ok(serde_json::from_str(&line)?)
    }
}

impl Drop for Session {
    fn drop(&mut self) {
        let _ = self.child.kill();
        let _ = self.child.wait();
    }
}

/// Returns the matching category, or `None` when the model abstains.
/// Calls reuse one local runtime process.
pub fn classify(text: &str, categories: &[&str]) -> io::Result<Option<String>> {
    let reply = infer(json!({"text":text,"categories":categories}))?;
    Ok(reply["category"].as_str().map(str::to_owned))
}

pub struct Category<'a> {
    pub id: &'a str,
    pub description: &'a str,
    pub examples: &'a [&'a str],
}

#[derive(Debug)]
pub struct Classification {
    pub status: String,
    pub category: Option<String>,
    pub score: Option<f64>,
    pub probabilities: BTreeMap<String, f64>,
    pub unknown_probability: f64,
}

/// Return the decision and the scores for all supplied categories.
pub fn classify_detailed(
    text: &str,
    categories: &[Category<'_>],
    min_score: Option<f64>,
) -> io::Result<Classification> {
    let mut settings = json!({"maxAlternatives":categories.len()});
    if let Some(value) = min_score {
        if !value.is_finite() {
            return Err(io::Error::new(
                io::ErrorKind::InvalidInput,
                "min_score must be finite",
            ));
        }
        settings["minScore"] = json!(value);
    }
    let categories: Vec<_> = categories
        .iter()
        .map(|c| {
            json!({
                "id":c.id,"description":c.description,"examples":c.examples
            })
        })
        .collect();
    let reply = infer(json!({"text":text,"categories":categories,"settings":settings}))?;
    let invalid = || io::Error::new(io::ErrorKind::InvalidData, "missing Classify score");
    let mut probabilities = BTreeMap::new();
    for item in reply["alternatives"].as_array().ok_or_else(invalid)? {
        probabilities.insert(
            item["category"].as_str().ok_or_else(invalid)?.to_owned(),
            item["score"].as_f64().ok_or_else(invalid)?,
        );
    }
    let category = reply["category"].as_str().map(str::to_owned);
    let score = reply["score"].as_f64();
    if let Some(ref id) = category {
        probabilities.insert(id.clone(), score.ok_or_else(invalid)?);
    }
    let unknown_probability = (1.0 - probabilities.values().sum::<f64>()).max(0.0);
    Ok(Classification {
        status: reply["status"].as_str().ok_or_else(invalid)?.to_owned(),
        category,
        score,
        probabilities,
        unknown_probability,
    })
}

fn infer(payload: Value) -> io::Result<Value> {
    let mut guard = SESSION
        .lock()
        .map_err(|_| io::Error::other("Classify session lock failed"))?;
    if guard.is_none() {
        *guard = Some(Session::start()?);
    }
    let reply = match guard.as_mut().unwrap().request(&payload) {
        Ok(value) => value,
        Err(err) => {
            *guard = None;
            return Err(err);
        }
    };
    if let Some(message) = reply["error"]["message"].as_str() {
        return Err(io::Error::other(message.to_owned()));
    }
    match (reply["status"].as_str(), reply.get("category")) {
        (Some("matched"), Some(Value::String(_))) | (Some("unknown"), Some(Value::Null)) => {
            Ok(reply)
        }
        _ => {
            *guard = None;
            Err(io::Error::new(
                io::ErrorKind::InvalidData,
                "unexpected Classify response",
            ))
        }
    }
}
