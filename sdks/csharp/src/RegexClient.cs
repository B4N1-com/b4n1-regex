using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace B4n1Regex
{
    /// <summary>A typed SDK failure (invalid pattern, usage, missing engine).</summary>
    public class RegexError : Exception
    {
        public RegexError(string message) : base(message) {}
    }

    /// <summary>Thin .NET client over the b4n1-regex engine binary.</summary>
    public sealed class RegexClient
    {
        private readonly string _binary;

        public RegexClient(string binaryPath = null)
        {
            _binary = string.IsNullOrEmpty(binaryPath) ? Resolver.Resolve() : binaryPath;
        }

        public static string ResolveBinary() { return Resolver.Resolve(); }

        public string Version() { return Text("--version"); }
        public string Help() { return Text("--help"); }
        public string Licenses() { return Text("licenses"); }
        public string Demo() { return Text("demo"); }

        public string Docs(string section = null)
        {
            return section == null ? Text("docs") : Text("docs", "--section", section);
        }

        public string DocsList() { return Text("docs", "--list"); }

        public bool IsMatch(string pattern, string text, bool multiline = false, int? steps = null)
        {
            Outcome outcome = Match(pattern, text, multiline, steps, null);
            return outcome.Status == 0;
        }

        public int[] Find(string pattern, string text, bool multiline = false, int? steps = null)
        {
            Outcome outcome = Match(pattern, text, multiline, steps, "--find");
            if (outcome.Status == 1) return null;
            return Pair(outcome.Text);
        }

        public List<int[]> FindAll(string pattern, string text, bool multiline = false, int? steps = null)
        {
            Outcome outcome = Match(pattern, text, multiline, steps, "--all");
            List<int[]> found = new List<int[]>();
            if (outcome.Status == 1) return found;
            foreach (string raw in outcome.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int[] item = Pair(raw);
                if (item != null) found.Add(item);
            }
            return found;
        }

        private static int[] Pair(string text)
        {
            string[] parts = text.Trim().Split(new[] { '-' }, 2);
            if (parts.Length != 2) return null;
            int start, end;
            if (!int.TryParse(parts[0].Trim(), out start) || !int.TryParse(parts[1].Trim(), out end)) return null;
            return new[] { start, end };
        }

        private string Text(params string[] args)
        {
            Outcome outcome = Exec(args);
            if (outcome.Status != 0)
                throw new RegexError(string.IsNullOrEmpty(outcome.Text) ? "b4n1-regex refused the request" : outcome.Text);
            return outcome.Text;
        }

        private Outcome Match(string pattern, string text, bool multiline, int? steps, string extra)
        {
            List<string> args = new List<string> { pattern, "--text", text };
            if (multiline) args.Add("--multiline");
            if (steps.HasValue) { args.Add("--steps"); args.Add(steps.Value.ToString()); }
            if (extra != null) args.Add(extra);
            Outcome outcome = Exec(args.ToArray());
            if (outcome.Status == 2)
                throw new RegexError(string.IsNullOrEmpty(outcome.Text) ? "urn:b4n1:error:regex-usage" : outcome.Text);
            return outcome;
        }

        private Outcome Exec(string[] args)
        {
            ProcessStartInfo info = new ProcessStartInfo
            {
                FileName = _binary,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            StringBuilder argumentLine = new StringBuilder();
            foreach (string arg in args)
            {
                if (argumentLine.Length > 0) argumentLine.Append(' ');
                argumentLine.Append(Quote(arg));
            }
            info.Arguments = argumentLine.ToString();
            using (Process process = new Process { StartInfo = info })
            {
                process.Start();
                var stdout = process.StandardOutput.ReadToEndAsync();
                var stderr = process.StandardError.ReadToEndAsync();
                process.WaitForExit();
                string text = (stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult()).Trim();
                return new Outcome { Text = text, Status = process.ExitCode };
            }
        }

        private static string Quote(string arg)
        {
            return "\"" + arg.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }

        private sealed class Outcome
        {
            public string Text;
            public int Status;
        }
    }
}
