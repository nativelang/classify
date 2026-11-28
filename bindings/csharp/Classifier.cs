using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.Json;

namespace NativeLang.Classify;

public sealed record Category(string Id, string Description, params string[] Examples);
public sealed record Classification(string Status, string? Category, double? Score,
    IReadOnlyDictionary<string, double> Probabilities, double UnknownProbability);

/// <summary>Classifies requests locally. Reuse the instance and dispose it when finished.</summary>
public sealed class Classifier : IDisposable
{
    private readonly object gate = new();
    private Process? child;
    private bool closed;

    /// <summary>Returns an offered category, or null when the model abstains.</summary>
    public string? Classify(string text, params string[] categories)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(categories);
        return Request(JsonSerializer.Serialize(new {text, categories})).GetProperty("category").GetString();
    }

    /// <summary>Returns the decision and a score for every supplied category.</summary>
    public Classification ClassifyDetailed(string text, IReadOnlyList<Category> categories, double? minScore = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(categories);
        var settings = new Dictionary<string, object> { ["maxAlternatives"] = categories.Count };
        if (minScore.HasValue) settings["minScore"] = minScore.Value;
        var request = new {text, categories = categories.Select(c => new {
            id = c.Id, description = c.Description, examples = c.Examples }), settings};
        var reply = Request(JsonSerializer.Serialize(request));
        var probabilities = new Dictionary<string, double>();
        foreach (var item in reply.GetProperty("alternatives").EnumerateArray())
            probabilities.Add(item.GetProperty("category").GetString()!, item.GetProperty("score").GetDouble());
        string? category = reply.GetProperty("category").GetString();
        double? score = category is null ? null : reply.GetProperty("score").GetDouble();
        if (category is not null) probabilities.Add(category, score!.Value);
        return new Classification(reply.GetProperty("status").GetString()!, category, score,
            probabilities, Math.Max(0, 1 - probabilities.Values.Sum()));
    }

    private JsonElement Request(string request)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            string? errorMessage;
            try
            {
                child ??= Start();
                child.StandardInput.WriteLine(request);
                child.StandardInput.Flush();
                var line = child.StandardOutput.ReadLine() ?? throw new IOException("Classify exited without returning a result");
                using var reply = JsonDocument.Parse(line);
                if (!reply.RootElement.TryGetProperty("error", out var error))
                {
                    var result = reply.RootElement;
                    var category = result.GetProperty("category").ValueKind;
                    var status = result.GetProperty("status").GetString();
                    if ((status == "matched" && category == JsonValueKind.String) ||
                        (status == "unknown" && category == JsonValueKind.Null))
                        return result.Clone();
                    throw new IOException("Unexpected Classify response");
                }
                errorMessage = error.GetProperty("message").GetString();
            }
            catch (Exception failure)
            {
                try { DiscardWorker(); }
                catch (Exception cleanup) { failure.Data["ClassifyWorkerCleanup"] = cleanup; }
                throw;
            }
            // A well-formed request error leaves the worker ready for the next call.
            throw new IOException(errorMessage);
        }
    }

    private static Process Start()
    {
        bool windows = OperatingSystem.IsWindows();
        string name = windows ? "install.ps1" : "bootstrap.sh";
        using var resource = typeof(Classifier).Assembly.GetManifestResourceStream("NativeLang.Classify." + name)
            ?? throw new IOException("Classify package is missing " + name);
        using var reader = new StreamReader(resource, Encoding.UTF8);
        var info = new ProcessStartInfo("/bin/sh")
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8
        };
        if (windows)
        {
            var shell = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
            var install = new ProcessStartInfo(shell) { UseShellExecute = false, RedirectStandardInput = true, StandardInputEncoding = new UTF8Encoding(false), RedirectStandardOutput = true, StandardOutputEncoding = Encoding.UTF8 };
            foreach (var arg in new[] { "-NoProfile", "-NonInteractive", "-Command", "& ([ScriptBlock]::Create([Console]::In.ReadToEnd()))" })
                install.ArgumentList.Add(arg);
            using var proc = Process.Start(install) ?? throw new IOException("Could not install Classify");
            proc.StandardInput.Write(reader.ReadToEnd());
            proc.StandardInput.Close();
            var path = proc.StandardOutput.ReadToEnd().TrimEnd();
            proc.WaitForExit();
            if (proc.ExitCode != 0 || path.Length == 0) throw new IOException("Classify installation failed");
            info.FileName = path;
            info.ArgumentList.Add("infer");
            info.ArgumentList.Add("--profile");
            info.ArgumentList.Add(Path.Combine(Path.GetDirectoryName(path)!, "model", "profile.json"));
        }
        else
        {
            info.ArgumentList.Add("-c");
            info.ArgumentList.Add(reader.ReadToEnd());
        }
        return Process.Start(info) ?? throw new IOException("Could not start Classify");
    }

    private void DiscardWorker()
    {
        if (child is null) return;
        var worker = child;
        child = null;
        using (worker)
        using (worker.StandardOutput)
        using (worker.StandardInput)
        {
            if (!worker.HasExited)
            {
                worker.Kill(entireProcessTree: true);
                worker.WaitForExit();
            }
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (closed) return;
            closed = true;
            if (child is null) return;
            try
            {
                child.StandardInput.Close();
                if (!child.WaitForExit(5000))
                    throw new IOException("Classify did not shut down on EOF");
                if (child.ExitCode != 0) throw new IOException($"Classify exited with code {child.ExitCode}");
            }
            finally
            {
                DiscardWorker();
            }
        }
    }
}
