using System;
using System.Collections.Generic;
using B4n1Regex;

int failures = 0;
void Check(string label, Func<bool> probe)
{
    try
    {
        if (!probe()) { failures++; Console.WriteLine($"FAIL: {label}"); }
    }
    catch (Exception error)
    {
        failures++;
        Console.WriteLine($"FAIL: {label}: {error.Message}");
    }
}

RegexClient client = new RegexClient();

Check("version", () => client.Version().Contains("0.1.1"));
Check("manual", () => client.Docs().ToLowerInvariant().Contains("quickstart"));
Check("manual section", () => client.Docs("quickstart").Length > 0);
Check("manual list", () => client.DocsList().Contains("quickstart"));
Check("match", () => client.IsMatch("[0-9]+", "abc123"));
Check("no match", () => !client.IsMatch("[0-9]+", "abc"));
int[] hit = client.Find("[0-9]+", "abc123def45");
Check("find", () => hit != null && hit[0] == 3 && hit[1] == 6);
Check("find none", () => client.Find("[0-9]+", "abc") == null);
List<int[]> all = client.FindAll("[0-9]+", "abc123def45");
Check("find all", () => all.Count == 2 && all[0][0] == 3 && all[1][0] == 9 && all[1][1] == 11);
int[] uni = client.Find("a.o", "x año y");
Check("unicode", () => uni != null && uni[0] == 2 && uni[1] == 5);
Check("multiline", () => client.IsMatch("^b$", "a\nb", multiline: true));
bool typed = false;
try { client.Find("[0-9]+", "123456", false, 2); }
catch (RegexError error) { typed = error.Message.Contains("regex-step-budget"); }
Check("step budget", () => typed);
bool invalid = false;
try { client.IsMatch("(", "x"); }
catch (RegexError error) { invalid = error.Message.Contains("regex-unbalanced-group"); }
Check("typed error", () => invalid);
Check("demo", () => client.Demo().Contains("demo ok"));
Check("licenses", () => client.Licenses().Length > 0);

Console.WriteLine(failures == 0 ? "csharp SDK: all checks passed" : $"csharp SDK: {failures} failed");
return failures == 0 ? 0 : 1;
