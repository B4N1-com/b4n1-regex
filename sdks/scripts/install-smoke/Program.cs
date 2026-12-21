using B4n1Regex;

var client = new RegexClient();
var version = client.Version();
if (string.IsNullOrWhiteSpace(version))
{
    throw new System.Exception("the installed engine answered an empty version");
}
if (string.IsNullOrWhiteSpace(client.Docs("quickstart")))
{
    throw new System.Exception("the manual is not embedded in the engine");
}
System.Console.WriteLine("ok");
