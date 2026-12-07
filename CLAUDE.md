# KUDUCOPY

Fast, reliable file copying for Windows, built on Windows' own Robocopy.
Part of the KUDU family of free, open-source (MIT) Windows apps by Azeem Bukhari.

## Working with Azeem (the owner)

- **Branches:** work on `main` and push to `main`. Ask before creating any other branch.
- **New features:** first say what you understood, and ask your doubts and suggestions, one question at a time.
  Only start building when Azeem says "build".
- **Look:** keep the app's current look. No redesigns unless asked.
- **About window credit:** "Made by Azeem, with Claude and ♥" (the heart in the accent colour). Keep it.
- **Commits:** author `Azeem Bukhari <12558389+azeembukhariprivate@users.noreply.github.com>`. Clear messages that say
  what changed and why. Don't put AI model names or versions in commits, code or docs.
- **Words:** the app's text, README and release notes use plain everyday words, not technical jargon.
- **Before pushing:** build and run the tests locally, and re-read the diff. After pushing, watch the GitHub Actions
  build until it's green; fix failures, never skip or disable a test to get green.

## How the app is built

- .NET Framework 4.8 WPF app. The screens are built in C# (no XAML compiler); the themes (`Themes/Light.xaml`,
  `Dark.xaml`, `Styles.xaml`) are XAML loaded at startup as embedded resources, using resource keys such as `Accent`,
  `Text`, `SurfaceBg`. Use the helpers in `Controls/Ui.cs` and existing keys rather than hard-coded colours.
- It builds with the plain .NET SDK on any OS (Microsoft.NETFramework.ReferenceAssemblies); it runs on Windows 10/11.
- Logic that doesn't need Windows lives in `Core/` and is tested by `tests/KUDUCOPY.Tests` (a .NET 8 console program).
- `KUDUCOPY.exe --self-test` drives the real app on Windows (GitHub Actions runs it, keeping screenshots of every window as
  a build download). Add a self-test step for new screens and features.
- Settings live in `HKEY_CURRENT_USER\Software\KUDUCOPY`; a portable copy (1.7: `KUDUCOPY.portable` next to the exe, put
  in the portable zip by the workflow) keeps them in `Data\settings.txt` and its files in `Data\` (shared
  `Core/Portable.cs`: `SettingsStore`, `Portable.Place`; its first start brings this PC's settings and files, leaving
  out `AppInfo.PortableLeaveOut`: the folder for files needed only for a moment). The Inno Setup installer
  (`installer/KUDUCOPY.iss`) installs per user, without administrator rights.

```
dotnet run --project tests/KUDUCOPY.Tests -c Release
dotnet build src/KUDUCOPY/KUDUCOPY.csproj -c Release -o out/KUDUCOPY
out\KUDUCOPY\KUDUCOPY.exe --self-test        (Windows only)
```

## Other languages (1.4)

The shared `Lang`/`LangUi` (kudu-common) put each window into the chosen language as it's shown. Texts built in code
(job titles, counts, the conflict question, the preview notes, History rows) call `Lang.T` or `Format.Count` on whole
sentences. Robocopy's switches, the log files, the checksum file and the compare report stay in English. Texts are in
`src/KUDUCOPY/Lang/<code>.txt`, made and checked with kudu-common's `tools/lang.py`; when adding or changing a text, add
it to every language file (`tools/lang.py check ../kuducopy`). The rule below applies to translations too.

## Command line for scripts (1.6)

`Core/Commands.cs`: `--copy`/`--move <sources> --to <folder>` and `--mirror <folder> --to <folder>` (`Spec` makes the
`JobSpec`: `--existing` skip (the usual)/replace/newer/keep-both, never Ask; `--verify`, `--checksum`, `--save-checksums`;
`--preview` uses `CopyJob.PreviewAsync`), each run as a `CopyJob` (History and log as usual); `--compare a b`
(`FolderCompare`, `--contents`, `--report`). Exit 0 done/same, 1 files couldn't be copied/folders differ, 2 wrong command
line, 3 couldn't. Built on the shared `ScriptArgs`/`ScriptOutput` (kudu-common's `Core/Scripting.cs`); `Program.Main`
runs it before anything else (no window, not handed to a running copy). File Explorer's `--copy-to`/`--move-to` still
open the window. `cli/` is kudu-common's console helper, built in the workflow as `KUDUCOPY.com`; the self-test runs the
commands with real copies and the workflow tries the .com from PowerShell and a batch file. Output stays in English.

## Shared code (kudu-common)

The files listed in `.kudu-common` (the look and controls in `Controls/`, `Core/Admin.cs`, `AppInfo.cs`, `Args.cs`,
`ThemeManager.cs`, `Unelevated.cs`, `UpdateChecker.cs`, `Views/Dialogs.cs`, `Views/Screenshots.cs`, ...) are copied from
[kudu-common](https://github.com/azeembukhariprivate/kudu-common) and start with a comment saying so.
**Don't edit them here**: change them in kudu-common, then run `python sync.py ../kuducopy` there and commit both repos.
The build fails when a copy differs from kudu-common. App-specific details go in `Core/AppDetails.cs`.

## Releasing

1. Raise `<Version>` in `src/KUDUCOPY/KUDUCOPY.csproj` (and `MyAppVersion` in `installer/KUDUCOPY.iss`).
2. Commit and push to `main`.
3. GitHub Actions (`.github/workflows/build.yml`, Windows) tests and builds the app. When no release exists yet for that
   version it creates the `v` tag and publishes the installer and portable zip on the Releases page, plus a copy named
   `KUDUCOPY-setup.exe` that the README's download button links to (`releases/latest/download/KUDUCOPY-setup.exe`).
   Pushes that keep the same version only build.

## Special rule

- **Never mention any other file-copy product by name**, anywhere: code, comments, README, release notes,
  commit messages, issue replies. Describe features in KUDUCOPY's own words.
