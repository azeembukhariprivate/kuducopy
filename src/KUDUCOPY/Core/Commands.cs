// KUDUCOPY's commands for scripts (no window): copy, move or mirror to a folder (or only see what would be done), and
// compare two folders. What this writes stays in English. lang.py: only Lang.T texts
using System;
using System.IO;
using System.Linq;

namespace Kuducopy.Core
{
    public static class Commands
    {
        /// <summary>What --help shows.</summary>
        public const string HelpText =
@"Commands for scripts (they open no window):

  kuducopy --copy <file or folder> [...] --to <folder>
  kuducopy --move <file or folder> [...] --to <folder>
      Copies (or moves) the files and folders into the folder, one after another, with Windows' Robocopy.
      --existing skip|replace|newer|keep-both
                             a file already there: leave it (the usual), replace it, replace it only when
                             yours is newer, or keep both (the copy gets a number)
      --verify               read every copy back and check it against the original
      --checksum md5|sha1|sha256|crc32
                             the checksum used to check (md5 unless given; it also turns on --verify)
      --save-checksums       save a checksum file of the copies in the folder (needs --verify)
      --preview              only say what would be done; nothing is copied
      Exit code 0 when everything was copied (or was already there), 1 when some files couldn't be,
      3 when it couldn't be done.

  kuducopy --mirror <folder> --to <folder>
      Makes <folder>\<name> an exact copy of the folder: files that are only in the copy are deleted.
      Use --preview first to see what would be deleted. --verify, --checksum and --save-checksums as above.

  kuducopy --compare <folder> <folder> [--contents] [--report <file.txt>]
      Lists the files that differ: only on the left, only on the right, newer on one side, or different.
      --contents             also read files of the same size and date and compare what's inside
      --report <file.txt>    save the full list (tab separated)
      Exit code 0 when the folders are the same, 1 when they differ.

  kuducopy --help | --version

Every job is kept in KUDUCOPY's History, with its log.";

        /// <summary>True when the command line asks for a script command rather than a window.</summary>
        public static bool IsScript(string[] args)
        {
            var first = args.FirstOrDefault(a => a.StartsWith("--", StringComparison.Ordinal))?.ToLowerInvariant();
            return first == "--copy" || first == "--move" || first == "--mirror" || first == "--compare" ||
                   first == "--help" || first == "--version" || args.Any(a => a == "-h" || a == "/?");
        }

        /// <summary>Runs a script command and returns its exit code.</summary>
        public static int Run(string[] args) => ScriptOutput.Run(() =>
        {
            if (args.Any(a => a == "-h" || a == "/?")) return ScriptOutput.Help(HelpText);
            var cmd = ScriptArgs.Parse(args, "verify", "save-checksums", "preview", "contents");
            switch (cmd.Command)
            {
                case "help": return ScriptOutput.Help(HelpText);
                case "version":
                    ScriptOutput.Line($"{AppInfo.Name} {AppInfo.VersionText}");
                    return ScriptExit.Done;
                case "copy":
                case "move":
                case "mirror":
                    var spec = Spec(cmd, out var preview, out var saveSums);
                    return preview ? Preview(spec) : Copy(spec, saveSums);
                case "compare": return Compare(cmd);
                default: throw new ScriptUsageException($"Unknown command --{cmd.Command}.");
            }
        });

        /// <summary>The job a --copy, --move or --mirror command line asks for.</summary>
        public static JobSpec Spec(ScriptArgs cmd, out bool preview, out bool saveChecksums)
        {
            var mode = cmd.Command == "move" ? CopyMode.Move : cmd.Command == "mirror" ? CopyMode.Mirror : CopyMode.Copy;
            var sources = cmd.AtLeastOne(mode == CopyMode.Mirror ? "a folder to mirror and --to <folder>" : "the files or folders and --to <folder>");
            var to = cmd.Value("to") ?? throw new ScriptUsageException($"--{cmd.Command} needs --to <folder>: where to put them.");
            var existing = cmd.Choice("existing", "skip", "skip", "replace", "newer", "keep-both");
            if (mode == CopyMode.Mirror && cmd.Has("existing")) throw new ScriptUsageException("--mirror always makes the copy the same as the original, so --existing doesn't apply.");
            var checksum = cmd.Choice("checksum", null, "md5", "sha1", "sha256", "crc32");
            var verify = cmd.Has("verify") || checksum != null;
            saveChecksums = cmd.Has("save-checksums");
            if (saveChecksums && !verify) throw new ScriptUsageException("--save-checksums needs --verify (or --checksum).");
            preview = cmd.Has("preview");
            cmd.NothingElse();
            if (mode == CopyMode.Mirror && sources.Count != 1) throw new ScriptUsageException("--mirror takes one folder.");

            return new JobSpec
            {
                Sources = sources.Select(Planner.Full).ToList(),
                Destination = Planner.Full(to),
                Mode = mode,
                Conflict = existing == "replace" ? Conflict.Overwrite
                    : existing == "newer" ? Conflict.ReplaceIfNewer
                    : existing == "keep-both" ? Conflict.KeepBoth
                    : Conflict.Skip,
                Verify = verify,
                Hash = checksum == "sha1" ? HashKind.Sha1 : checksum == "sha256" ? HashKind.Sha256 : checksum == "crc32" ? HashKind.Crc32 : HashKind.Md5,
                KeepGoing = true,
                After = AfterFinish.Nothing
            };
        }

        /// <summary>Runs the job to the end and says how it went.</summary>
        private static int Copy(JobSpec spec, bool saveChecksums)
        {
            Planner.Tasks(spec); // a mistake in what to copy stops it before anything starts
            ScriptOutput.Line($"{spec.Verbing} {spec.SourceSummary} to {spec.Destination}...");
            var job = new CopyJob(spec)
            {
                // Scripts never get asked: the --existing rule decides (Skip unless given).
                AskConflicts = q => new ConflictAnswer { Policy = spec.Conflict == Conflict.Ask ? Conflict.Skip : spec.Conflict }
            };
            job.PhaseChanged += (phase, text) =>
            {
                if (phase != JobPhase.Finished && !string.IsNullOrEmpty(text)) ScriptOutput.Progress("  " + text + Environment.NewLine);
            };
            job.RunAsync().Wait();

            var r = job.Record;
            ScriptOutput.Line($"  {ResultWord(r.Result)}: {r.Copied} {spec.Verbed.ToLowerInvariant()}, {r.Skipped} already there, {r.Failed.Count} couldn't be" +
                              (r.Deleted > 0 ? $", {r.Deleted} deleted" : string.Empty) + (r.Verified ? ", every copy checked." : "."));
            if (r.Result != JobResult.Done && !string.IsNullOrEmpty(r.Message)) ScriptOutput.Line("  " + r.Message);
            foreach (var f in r.Failed.Take(20)) ScriptOutput.Line($"  Couldn't {spec.Verb.ToLowerInvariant()} {f.Source}: {f.Reason}");
            if (r.Failed.Count > 20) ScriptOutput.Line($"  and {r.Failed.Count - 20} more.");
            if (saveChecksums && job.Hashes.Count > 0 && Directory.Exists(spec.Destination))
            {
                var sums = Checksums.Write(spec.Destination, spec.Hash, job.Hashes.OrderBy(h => h.Key, StringComparer.OrdinalIgnoreCase));
                ScriptOutput.Line("  Checksums: " + sums);
            }
            if (File.Exists(r.LogPath)) ScriptOutput.Line("  Log: " + r.LogPath);

            switch (r.Result)
            {
                case JobResult.Done: return ScriptExit.Done;
                case JobResult.DoneWithProblems: return ScriptExit.Found;
                default: return ScriptExit.Failed;
            }
        }

        /// <summary>What the job would do, copying nothing.</summary>
        private static int Preview(JobSpec spec)
        {
            Planner.Tasks(spec);
            var result = new CopyJob(spec).PreviewAsync().GetAwaiter().GetResult();
            ScriptOutput.Line($"{spec.Verb} {spec.SourceSummary} to {spec.Destination} would:");
            foreach (var e in result.Entries)
                ScriptOutput.Line($"  {ActionWord(e.Action),-10} {e.Source ?? e.Dest}" + (e.Action == PreviewAction.Delete || e.Action == PreviewAction.Copy ? "" : "  (" + e.Note + ")"));
            if (result.Entries.Count == 0) ScriptOutput.Line("  do nothing: there are no files.");
            ScriptOutput.Line($"  In all: {result.Count(PreviewAction.Copy)} new, {result.Count(PreviewAction.Replace)} replaced, " +
                              $"{result.Count(PreviewAction.KeepBoth)} kept both, {result.Count(PreviewAction.Skip)} left as they are, " +
                              $"{result.Count(PreviewAction.Delete)} deleted; {Format.Size(result.BytesToWrite)} to write.");
            return ScriptExit.Done;
        }

        /// <summary>--compare: the files that differ, and the exit code 1 when any do.</summary>
        private static int Compare(ScriptArgs cmd)
        {
            var folders = cmd.Expect(2, "two folders");
            var contents = cmd.Has("contents");
            var report = cmd.Value("report");
            cmd.NothingElse();
            if (report != null)
            {
                var full = Path.GetFullPath(report);
                if (Planner.IsSameOrInside(full, folders[0]) || Planner.IsSameOrInside(full, folders[1]))
                    throw new ScriptUsageException("Save the report outside the folders being compared.");
            }

            var result = FolderCompare.Run(folders[0], folders[1], contents);
            foreach (var e in result.Entries.Where(e => e.State != CompareState.Same))
                ScriptOutput.Line($"{StateWord(e.State),-12} {e.Relative}");
            foreach (var p in result.Problems) ScriptOutput.Line($"{"unreadable",-12} {p}");
            var differ = result.Entries.Count(e => e.State != CompareState.Same);
            ScriptOutput.Line(result.Identical
                ? $"The folders are the same ({result.Entries.Count} files)."
                : $"{differ} of {result.Entries.Count} files differ" + (result.Problems.Count > 0 ? $"; {result.Problems.Count} couldn't be read." : "."));
            if (report != null)
            {
                File.WriteAllText(report, FolderCompare.Report(result), new System.Text.UTF8Encoding(false));
                ScriptOutput.Line("Report: " + Path.GetFullPath(report));
            }
            return result.Identical ? ScriptExit.Done : ScriptExit.Found;
        }

        private static string ResultWord(JobResult r)
        {
            switch (r)
            {
                case JobResult.Done: return "Done";
                case JobResult.DoneWithProblems: return "Done, with problems";
                case JobResult.Cancelled: return "Stopped";
                default: return "Failed";
            }
        }

        private static string ActionWord(PreviewAction a)
        {
            switch (a)
            {
                case PreviewAction.Copy: return "copy";
                case PreviewAction.Replace: return "replace";
                case PreviewAction.KeepBoth: return "keep both";
                case PreviewAction.Skip: return "leave";
                case PreviewAction.Delete: return "delete";
                default: return "ask";
            }
        }

        private static string StateWord(CompareState s)
        {
            switch (s)
            {
                case CompareState.LeftOnly: return "only-left";
                case CompareState.RightOnly: return "only-right";
                case CompareState.LeftNewer: return "left-newer";
                case CompareState.RightNewer: return "right-newer";
                case CompareState.Different: return "different";
                default: return "same";
            }
        }
    }
}
