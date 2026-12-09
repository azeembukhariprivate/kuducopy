<p align="center">
  <img src="docs/logo-512.png" alt="KUDUCOPY logo" width="128">
</p>

<h1 align="center">KUDUCOPY</h1>

<p align="center">Fast, reliable file copying for Windows, built on Windows' own Robocopy.</p>

<p align="center">
  <a href="https://github.com/azeembukhariprivate/kuducopy/releases/latest/download/KUDUCOPY-setup.exe"><img src="https://img.shields.io/badge/Download-KUDUCOPY%20for%20Windows-2ea44f?style=for-the-badge" alt="Download KUDUCOPY for Windows"></a>
  <br>
  <sub>The installer for Windows 10 and 11, always the latest version · <a href="https://github.com/azeembukhariprivate/kuducopy/releases/latest">portable zip and what's new</a></sub>
</p>

<p align="center">
  <img src="docs/screenshot-1.png" alt="KUDUCOPY's main window: what to copy, where to, and what to do when a file is already there" width="820">
  <br><br>
  <img src="docs/screenshot-2.png" alt="KUDUCOPY in its dark look" width="820">
</p>

---

## Features

**Standard mode** — simple copy, cut and paste:

- **Copy or move** files and folders. Drag them in, use *Add files* / *Add folder*, or press **Ctrl+V** to paste what you copied in File Explorer (a cut becomes a move).
- **Right-click menu in File Explorer**: *Paste with KUDUCOPY*, plus *Copy to…* and *Move to…* with your favourite folders.
- **Clear progress**: overall percentage, speed, time left, the file being copied, and a list of every file with its status.
- **Pause, resume, skip a file, cancel.** A half-copied file is removed when you skip or cancel (never a file that was already there).
- **When a file already exists**: ask me, overwrite, replace if newer, skip, keep both (copies get a "(2)" name), or decide for each file.
- **Keep going** when a file can't be copied: it's retried, then listed at the end with the reason, and one click retries just the failed files.
- **Verify copies** (off by default): compares MD5, SHA-1, SHA-256 or CRC32 checksums after copying, and can save them to a checksum file. When moving with verify on, originals are only removed after their copies check out.
- **Queue**: jobs to the same drive wait their turn; jobs to different drives run at the same time.
- **Favourite folders**, **History** with failed files and logs, and **when finished**: close, play a sound, sleep or shut down.
- **Preview** before copying: see which files are new, which will be replaced and why, which are skipped or kept as copies, and (with `/MIR` or `/PURGE` in Advanced mode) which files would be deleted. Nothing is copied until you press Start.
- **Mirror / sync** a folder: make the destination an exact copy of the source. New and changed files are copied, and files that exist only in the destination are deleted. A mirror always opens the preview first so you can see every deletion before anything happens, and History shows how many files were deleted.
- **Compare two folders** without copying: see which files are only on the left or the right, newer on one side, different, or the same, by size and date or (optionally) by contents too. Filter the list, copy selected files across in either direction into the matching subfolders, and copy or save the comparison as a report.
- **For scripts**: `kuducopy --copy "D:\Photos" --to "E:\Backup" --verify` copies without a window and says by its exit code how it went; `--move`, `--mirror`, `--preview` and `--compare` too (see [Command line](#command-line)).
- **Free space check** before copying, **light and dark mode**, and an **update check**.
- **In your language**: English, Malayalam (മലയാളം), Hindi (हिन्दी), Tamil (தமிழ்), Spanish, French, German and Arabic (with the windows mirrored for right-to-left). KUDUCOPY starts in the same language as Windows when it has it; choose another in Settings. Robocopy's own options and logs stay in English.

**Advanced mode** — every Robocopy option:

- All of Robocopy's options in groups (copy, files to include or skip, retry, speed and threads, logging, monitoring), each with a plain-English description.
- Only the options your Windows version supports are shown (read from `robocopy /?`).
- A live Robocopy command you can copy, an *Extra options* box, and Robocopy job files (`.rcj`) to load and save.
- Options that need administrator rights are marked, and KUDUCOPY offers to restart as administrator. Options that delete files (`/MIR`, `/PURGE`) are marked and ask before running.

## How it works

KUDUCOPY runs `robocopy.exe`, which is part of Windows, to do the copying. First it lists what will be copied (Robocopy's list-only mode), asks about files that already exist, then runs Robocopy and shows its progress. After copying it checks that every file arrived, and verifies checksums if you switched that on. "Keep both" and per-file choices are copied by KUDUCOPY itself, because Robocopy can't rename files.

## Download

**[Download the installer](https://github.com/azeembukhariprivate/kuducopy/releases/latest/download/KUDUCOPY-setup.exe)** (`KUDUCOPY-setup.exe`, always the latest version), or get any of these from the [Releases page](https://github.com/azeembukhariprivate/kuducopy/releases/latest):

- `KUDUCOPY-x.y.z-setup.exe`: installs for your user account, adds a Start menu entry and (optionally) the right-click menu.
- `KUDUCOPY-x.y.z-portable.zip` runs without installing: unzip it anywhere (a USB stick, say) and open `KUDUCOPY.exe`. It keeps its settings and everything it saves in a `Data` folder next to it, so nothing is left on the PC. The first time, it brings along the settings and files KUDUCOPY already has on that PC. (Delete `KUDUCOPY.portable` to have it use Windows' usual places instead.)

Requires Windows 10 or 11. The .NET Framework 4.8 it uses is already part of Windows.

Windows SmartScreen may warn about a new app from an unknown publisher. Choose **More info → Run anyway**.

## No administrator rights needed

KUDUCOPY runs as a normal user. Settings and the right-click menu are stored for your Windows account only. A few Advanced options (backup mode `/B`, copying owner or auditing information) need administrator rights; KUDUCOPY tells you and offers to restart as administrator.

On Windows 11 the right-click entries are under **Show more options**.

## Command line

```
KUDUCOPY.exe [files or folders]                 open with these to copy
KUDUCOPY.exe --paste "D:\Folder"                paste what was copied or cut in File Explorer
KUDUCOPY.exe --copy-to "D:\Backup" files…       copy straight to a folder
KUDUCOPY.exe --move-to "D:\Backup" files…       move straight to a folder
```

These open KUDUCOPY's window. For scripts, `KUDUCOPY.com` (next to `KUDUCOPY.exe`) runs without a window, prints
what happens and ends with an exit code, so it works in batch files, PowerShell scripts and Task Scheduler. In a
console, typing `kuducopy` in its folder finds it first (installed: `"%LOCALAPPDATA%\Programs\KUDUCOPY\kuducopy"`).

```
kuducopy --copy "D:\Photos" --to "E:\Backup"                  copy a folder (files already there are left)
kuducopy --copy a.docx b.xlsx --to "E:\Backup" --verify        copy files and check every copy
kuducopy --move "D:\Scans" --to "E:\Archive" --existing newer  move, replacing only older files
kuducopy --mirror "D:\Photos" --to "E:\Backup" --preview       see what a mirror would copy and delete
kuducopy --compare "D:\Photos" "E:\Backup\Photos" --contents   list the files that differ
kuducopy --help                                               every option
```

`--existing` can be `skip` (the usual), `replace`, `newer` or `keep-both`; `--checksum md5|sha1|sha256|crc32` picks
the check and `--save-checksums` saves a checksum file. A script is never asked anything. Every job is kept in History
with its log. The exit code is 0 when everything was done (or, for `--compare`, the folders are the same), 1 when some
files couldn't be copied (or the folders differ), 2 when the command line was wrong and 3 when it couldn't be done.
What it prints is in English, whatever language KUDUCOPY is in, so scripts can read it.

## Privacy

Everything stays on your computer. History and logs are in `%LOCALAPPDATA%\KUDUCOPY`, settings in `HKEY_CURRENT_USER\Software\KUDUCOPY`. KUDUCOPY only goes online to check GitHub for a newer version, which you can turn off in Settings.

## Build from source

You need the [.NET SDK](https://dotnet.microsoft.com/download) (8 or later). The app builds and runs on Windows; the core tests run anywhere.

```
git clone https://github.com/azeembukhariprivate/kuducopy.git
cd kuducopy
dotnet run --project tests/KUDUCOPY.Tests
dotnet build src/KUDUCOPY/KUDUCOPY.csproj -c Release -o out/KUDUCOPY
out\KUDUCOPY\KUDUCOPY.exe --self-test
```

`--self-test` makes real copies with Robocopy in a temporary folder (conflicts, keep both, move, verify, a locked file and retry, advanced options, cancel, preview, mirror, compare), opens every window in both themes, writes `self-test.log` and exits. To build the installer, install [Inno Setup 6](https://jrsoftware.org/isinfo.php) and compile `installer/KUDUCOPY.iss`.


### Shared code

Some files (the look, dialogs, the update check, administrator helpers) are shared by the KUDU apps and come from
[kudu-common](https://github.com/azeembukhariprivate/kudu-common); each starts with a comment saying so, and `.kudu-common`
lists them. You don't need kudu-common to build this app, but change those files there, not here: the build checks that
they match.

## Publishing a new version

1. Change `<Version>` in `src/KUDUCOPY/KUDUCOPY.csproj` (and `MyAppVersion` in `installer/KUDUCOPY.iss`).
2. Commit and push to `main`.
3. GitHub Actions tests and builds the app. When no release exists yet for that version, it creates the `v` tag and publishes the installer and portable zip on the Releases page. Pushes that keep the same version only build.

## License

KUDUCOPY is free and open source software by Azeem Bukhari, released under the [MIT License](LICENSE).

KUDUCOPY uses Robocopy, which is part of Windows and is not included with KUDUCOPY. KUDUCOPY is not affiliated with, sponsored or endorsed by Microsoft. Windows and Robocopy are names of Microsoft Corporation. See [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

The names and logos aren't part of the licence: a changed copy needs a name and logo of its own. See [TRADEMARKS.md](TRADEMARKS.md).
