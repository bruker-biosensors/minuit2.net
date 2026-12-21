using System.Runtime.CompilerServices;
using System.Text;

namespace minuit2.net.UnitTests.TestUtilities;

public static class Snapshot
{
    public static void ShouldMatch(IEnumerable<string> actual, [CallerFilePath] string sourceFile = "")
    {
        var test = TestContext.CurrentContext.Test;
        // ClassName reports the declaring (abstract base) class, whereas FullName contains the concrete fixture.
        var fixtureName = test.FullName[..test.FullName.LastIndexOf("." + test.MethodName, StringComparison.Ordinal)];
        var className = fixtureName.Split('.', '+').Last();
        var directory = Path.GetDirectoryName(sourceFile)!;

        actual.ShouldMatchContentOf(Path.Combine(directory, $"{className}.{test.MethodName}.verified.txt"));
    }

    private static void ShouldMatchContentOf(this IEnumerable<string> actual, string verifiedPath)
    {
        var actualLines = actual.ToList();
        var verifiedLines = File.Exists(verifiedPath)
            ? File.ReadAllText(verifiedPath).Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Length > 0).ToList()
            : [];

        if (actualLines.SequenceEqual(verifiedLines))
            return;

        var added = actualLines.Except(verifiedLines).ToList();
        var removed = verifiedLines.Except(actualLines).ToList();

        File.WriteAllText(verifiedPath, string.Concat(actualLines.Select(line => line + "\n")), new UTF8Encoding(false));

        var message = new StringBuilder();
        message.AppendLine("Snapshot mismatch. The verified file has been updated; review the changes in the diff viewer.");
        message.AppendLine($"Verified: {verifiedPath}");
        message.AppendLine($"Added ({added.Count}):");
        foreach (var line in added)
            message.AppendLine($"  + {line}");
        message.AppendLine($"Removed ({removed.Count}):");
        foreach (var line in removed)
            message.AppendLine($"  - {line}");

        Assert.Fail(message.ToString());
    }
}
