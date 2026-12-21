package b4n1regex

import (
	"os/exec"
	"strconv"
	"strings"
)

// Options controls matching.
type Options struct {
	Multiline bool
	Steps     int
}

// Match is a pair of character offsets.
type Match struct {
	Start int
	End   int
}

// Client is a thin handle over the engine binary.
type Client struct {
	binary string
}

// New returns a client bound to the resolved engine.
func New() (*Client, error) {
	binary, err := Binary()
	if err != nil {
		return nil, err
	}
	return &Client{binary: binary}, nil
}

func (c *Client) exec(args ...string) (string, int, error) {
	cmd := exec.Command(c.binary, args...)
	out, err := cmd.CombinedOutput()
	text := strings.TrimSpace(string(out))
	if err == nil {
		return text, 0, nil
	}
	if exitErr, ok := err.(*exec.ExitError); ok {
		return text, exitErr.ExitCode(), err
	}
	return text, -1, err
}

func (c *Client) text(args ...string) (string, error) {
	out, status, err := c.exec(args...)
	if status != 0 {
		return out, &ResolveError{"regex-refused", out}
	}
	if err != nil {
		return out, err
	}
	return out, nil
}

// Version returns the engine version banner.
func (c *Client) Version() (string, error) { return c.text("--version") }

// Help returns the usage text.
func (c *Client) Help() (string, error) { return c.text("--help") }

// Licenses prints the legal notices.
func (c *Client) Licenses() (string, error) { return c.text("licenses") }

// Demo runs the offline demonstration.
func (c *Client) Demo() (string, error) { return c.text("demo") }

// Docs returns the bundled manual, optionally one section.
func (c *Client) Docs(section string) (string, error) {
	if section == "" {
		return c.text("docs")
	}
	return c.text("docs", "--section", section)
}

func matchArgs(pattern, text string, opts Options, extra string) []string {
	args := []string{pattern, "--text", text}
	if opts.Multiline {
		args = append(args, "--multiline")
	}
	if opts.Steps > 0 {
		args = append(args, "--steps", strconv.Itoa(opts.Steps))
	}
	if extra != "" {
		args = append(args, extra)
	}
	return args
}

// IsMatch reports whether pattern matches anywhere in text.
func (c *Client) IsMatch(pattern, text string, opts Options) (bool, error) {
	out, status, _ := c.exec(matchArgs(pattern, text, opts, "")...)
	switch status {
	case 0:
		return true, nil
	case 1:
		return false, nil
	case 2:
		return false, &ResolveError{"regex-invalid-pattern", out}
	default:
		return false, &ResolveError{"regex-refused", out}
	}
}

// Find returns the first match's character offsets.
func (c *Client) Find(pattern, text string, opts Options) (*Match, error) {
	out, status, _ := c.exec(matchArgs(pattern, text, opts, "--find")...)
	if status == 2 {
		return nil, &ResolveError{"regex-invalid-pattern", out}
	}
	if status == 1 {
		return nil, nil
	}
	if status != 0 {
		return nil, &ResolveError{"regex-refused", out}
	}
	parts := strings.SplitN(out, "-", 2)
	if len(parts) != 2 {
		return nil, &ResolveError{"regex-bad-output", out}
	}
	start, err1 := strconv.Atoi(strings.TrimSpace(parts[0]))
	end, err2 := strconv.Atoi(strings.TrimSpace(parts[1]))
	if err1 != nil || err2 != nil {
		return nil, &ResolveError{"regex-bad-output", out}
	}
	return &Match{Start: start, End: end}, nil
}

// FindAll returns every non-overlapping match.
func (c *Client) FindAll(pattern, text string, opts Options) ([]Match, error) {
	out, status, _ := c.exec(matchArgs(pattern, text, opts, "--all")...)
	if status == 2 {
		return nil, &ResolveError{"regex-invalid-pattern", out}
	}
	if status == 1 {
		return []Match{}, nil
	}
	if status != 0 {
		return nil, &ResolveError{"regex-refused", out}
	}
	matches := []Match{}
	for _, line := range strings.Split(out, "\n") {
		line = strings.TrimSpace(line)
		if line == "" {
			continue
		}
		parts := strings.SplitN(line, "-", 2)
		if len(parts) != 2 {
			continue
		}
		start, err1 := strconv.Atoi(parts[0])
		end, err2 := strconv.Atoi(parts[1])
		if err1 != nil || err2 != nil {
			continue
		}
		matches = append(matches, Match{Start: start, End: end})
	}
	return matches, nil
}
