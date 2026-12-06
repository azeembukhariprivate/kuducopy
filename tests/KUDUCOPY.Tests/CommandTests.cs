// The commands for scripts: what --copy, --move and --mirror ask for, --compare, and mistakes in the command line.
// The copies themselves need Windows' Robocopy, so the self-test runs those.
using System;
using System.IO;
using System.Linq;
using Kuducopy.Core;

namespace Kuducopy.Tests
{
    internal static partial class Program
    {
        /// <summary>Runs a command as a script would: its exit code and what it wrote.</summary>
        private static (int Code, string Output) Script(params string[] args)
        {
            var output = new StringWriter();
            ScriptOutput.Capture = output;
            try
            {
                return (Commands.Run(args), output.ToString().Replace("\r\n", "\n"));
            }
            finally
            {
                ScriptOutput.Capture = null;
            }
        }

        /// <summary>The job a command line asks for.</summary>
        private static JobSpec SpecOf(params string[] args) => Commands.Spec(ScriptArgs.Parse(args, "verify", "save-checksums", "preview", "contents"), out _, out _);

        private static void ScriptCommands()
        {
            var root = Path.Combine(Path.GetTempPath(), "kuducopy-script-" + Guid.NewGuid().ToString("N"));
            var left = Path.Combine(root, "Left");
            var right = Path.Combine(root, "Right");
            try
            {
                Directory.CreateDirectory(P(left, "sub"));
                Directory.CreateDirectory(right);
                File.WriteAllText(P(left, "a.txt"), "a");
                File.WriteAllText(P(left, "sub", "b.txt"), "b");
                File.WriteAllText(P(right, "a.txt"), "a");
                File.SetLastWriteTimeUtc(P(right, "a.txt"), File.GetLastWriteTimeUtc(P(left, "a.txt")));

                // What the commands ask for.
                var copy = SpecOf("--copy", P(left, "a.txt"), left, "--to", right);
                Equal(CopyMode.Copy, copy.Mode, "copy");
                Equal(2, copy.Sources.Count, "two sources");
                Equal(Planner.Full(right), copy.Destination, "destination");
                Equal(Conflict.Skip, copy.Conflict, "files already there are left as they are unless asked");
                Check(!copy.Verify && copy.KeepGoing && copy.After == AfterFinish.Nothing, "no checking, keeps going, nothing after");
                Equal(Conflict.Overwrite, SpecOf("--copy", left, "--to", right, "--existing", "replace").Conflict, "replace");
                Equal(Conflict.ReplaceIfNewer, SpecOf("--copy", left, "--to", right, "--existing", "NEWER").Conflict, "newer, any case");
                Equal(Conflict.KeepBoth, SpecOf("--copy", left, "--to", right, "--existing=keep-both").Conflict, "keep both");
                var verified = SpecOf("--move", left, "--to", right, "--checksum", "sha256");
                Check(verified.Mode == CopyMode.Move && verified.Verify && verified.Hash == HashKind.Sha256, "move, checked with SHA-256");
                Check(SpecOf("--copy", left, "--to", right, "--verify").Hash == HashKind.Md5, "MD5 unless asked");
                Commands.Spec(ScriptArgs.Parse(new[] { "--mirror", left, "--to", right, "--preview", "--verify", "--save-checksums" }, "verify", "save-checksums", "preview", "contents"), out var preview, out var save);
                Check(preview && save, "preview and save checksums");
                Equal(CopyMode.Mirror, SpecOf("--mirror", left, "--to", right).Mode, "mirror");

                // Mistakes.
                Equal(ScriptExit.WrongUse, Script("--copy", left).Code, "no --to");
                Equal(ScriptExit.WrongUse, Script("--copy", "--to", right).Code, "nothing to copy");
                Equal(ScriptExit.WrongUse, Script("--copy", left, "--to", right, "--existing", "ask").Code, "an --existing word it doesn't know");
                Equal(ScriptExit.WrongUse, Script("--copy", left, "--to", right, "--save-checksums").Code, "checksums without checking");
                Equal(ScriptExit.WrongUse, Script("--mirror", left, P(left, "sub"), "--to", right).Code, "mirror takes one folder");
                Equal(ScriptExit.WrongUse, Script("--mirror", left, "--to", right, "--existing", "skip").Code, "mirror has no --existing");
                Equal(ScriptExit.WrongUse, Script("--copy", left, "--to", right, "--fast").Code, "an unknown option");
                var missing = Script("--copy", P(root, "nothing here"), "--to", right);
                Equal(ScriptExit.Failed, missing.Code, "a source that isn't there");
                Check(missing.Output.Contains("can't be found"), "says so: " + missing.Output);
                Equal(ScriptExit.Failed, Script("--copy", left, "--to", P(left, "sub")).Code, "into itself");

                // Compare.
                var differ = Script("--compare", left, right);
                Equal(ScriptExit.Found, differ.Code, "folders that differ: 1");
                Check(differ.Output.Contains("only-left    " + P("sub", "b.txt") + "\n") && !differ.Output.Contains("a.txt"), "the file that differs: " + differ.Output);
                Check(differ.Output.Contains("1 of 2 files differ."), "the summary");
                var report = P(root, "report.txt");
                Equal(ScriptExit.Found, Script("--compare", left, right, "--contents", "--report", report).Code, "with a report");
                Check(File.ReadAllText(report).Contains("Only on the left\t" + P("sub", "b.txt")), "the report");
                Equal(ScriptExit.WrongUse, Script("--compare", left, right, "--report", P(left, "r.txt")).Code, "a report inside a compared folder");
                File.Delete(P(left, "sub", "b.txt"));
                var same = Script("--compare", left, right);
                Equal(ScriptExit.Done, same.Code, "the same: 0");
                Check(same.Output.Contains("The folders are the same (1 files)."), "says so: " + same.Output);
                Equal(ScriptExit.WrongUse, Script("--compare", left).Code, "one folder");
                Equal(ScriptExit.Failed, Script("--compare", left, P(left, "sub")).Code, "one inside the other");

                // Help and which command lines are for scripts.
                var help = Script("--help");
                Check(help.Code == 0 && help.Output.Contains("kuducopy --copy <file or folder>") && help.Output.Contains("Exit codes:"), "help");
                Check(Commands.IsScript(new[] { "--copy", "x", "--to", "y" }) && Commands.IsScript(new[] { "--compare", "a", "b" }) && Commands.IsScript(new[] { "/?" }), "script command lines");
                Check(!Commands.IsScript(new[] { "--copy-to", "D:\\x", "a" }) && !Commands.IsScript(new[] { "--paste", "D:\\x" }) && !Commands.IsScript(new[] { "C:\\file.txt" }) &&
                      !Commands.IsScript(new[] { "--self-test" }), "File Explorer's command lines still open windows");
            }
            finally
            {
                try { Directory.Delete(root, true); } catch { }
            }
        }
    }
}
