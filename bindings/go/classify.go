// Package classify classifies text locally using the Classify runtime.
package classify

import (
	_ "embed"
	"encoding/json"
	"errors"
	"fmt"
	"math"
	"os"
	"os/exec"
	"path/filepath"
	"runtime"
	"strings"
	"sync"
)

//go:embed bootstrap.sh
var bootstrap string

//go:embed install.ps1
var windowsInstaller string

var (
	mu      sync.Mutex
	current *session
)

type session struct {
	cmd     *exec.Cmd
	request *json.Encoder
	reply   *json.Decoder
}

func start() (*session, error) {
	cmd := exec.Command("/bin/sh", "-c", bootstrap)
	if runtime.GOOS == "windows" {
		powershell := filepath.Join(os.Getenv("SystemRoot"), "System32", "WindowsPowerShell", "v1.0", "powershell.exe")
		install := exec.Command(powershell, "-NoProfile", "-NonInteractive", "-Command", "& ([ScriptBlock]::Create([Console]::In.ReadToEnd()))")
		install.Stdin = strings.NewReader(windowsInstaller)
		install.Stderr = os.Stderr
		path, err := install.Output()
		if err != nil {
			return nil, fmt.Errorf("install Classify: %w", err)
		}
		exe := strings.TrimSpace(string(path))
		cmd = exec.Command(exe, "infer", "--profile", filepath.Join(filepath.Dir(exe), "model", "profile.json"))
	}
	cmd.Stderr = os.Stderr
	in, err := cmd.StdinPipe()
	if err != nil {
		return nil, err
	}
	out, err := cmd.StdoutPipe()
	if err != nil {
		in.Close()
		return nil, err
	}
	if err := cmd.Start(); err != nil {
		return nil, err
	}
	return &session{cmd: cmd, request: json.NewEncoder(in), reply: json.NewDecoder(out)}, nil
}

func reset() {
	current.cmd.Process.Kill()
	current.cmd.Wait()
	current = nil
}

// Classify returns a matching category, or nil if the model abstains.
// Calls reuse one local runtime process. A failure is returned as an error.
func Classify(text string, categories []string) (*string, error) {
	result, err := infer(map[string]any{"text": text, "categories": categories})
	if err != nil {
		return nil, err
	}
	return result.Category, nil
}

// Category describes a label using optional example phrases.
type Category struct {
	ID          string   `json:"id"`
	Description string   `json:"description"`
	Examples    []string `json:"examples,omitempty"`
}

// Classification holds the decision and the distribution including no-match.
type Classification struct {
	Status             string
	Category           *string
	Score              *float64
	Probabilities      map[string]float64
	UnknownProbability float64
}

type response struct {
	Status       string
	Category     *string
	Score        *float64
	Alternatives []struct {
		Category string
		Score    float64
	}
	Error *struct{ Message string }
}

// ClassifyDetailed scores every category. A nil minScore uses the model threshold.
func ClassifyDetailed(text string, categories []Category, minScore *float64) (*Classification, error) {
	settings := map[string]any{"maxAlternatives": len(categories)}
	if minScore != nil {
		settings["minScore"] = *minScore
	}
	result, err := infer(map[string]any{"text": text, "categories": categories, "settings": settings})
	if err != nil {
		return nil, err
	}
	probabilities := make(map[string]float64, len(categories))
	total := 0.0
	for _, item := range result.Alternatives {
		probabilities[item.Category] = item.Score
		total += item.Score
	}
	if result.Category != nil {
		if result.Score == nil {
			return nil, errors.New("missing Classify score")
		}
		probabilities[*result.Category] = *result.Score
		total += *result.Score
	}
	return &Classification{Status: result.Status, Category: result.Category, Score: result.Score,
		Probabilities: probabilities, UnknownProbability: math.Max(0, 1-total)}, nil
}

func infer(request map[string]any) (*response, error) {
	mu.Lock()
	defer mu.Unlock()
	if current == nil {
		s, err := start()
		if err != nil {
			return nil, err
		}
		current = s
	}

	if err := current.request.Encode(request); err != nil {
		reset()
		return nil, fmt.Errorf("write Classify request: %w", err)
	}
	var result response
	if err := current.reply.Decode(&result); err != nil {
		reset()
		return nil, fmt.Errorf("read Classify response: %w", err)
	}
	if result.Error != nil {
		return nil, errors.New(result.Error.Message)
	}
	if result.Status == "matched" && result.Category != nil || result.Status == "unknown" && result.Category == nil {
		return &result, nil
	}
	reset()
	return nil, errors.New("unexpected Classify response")
}
