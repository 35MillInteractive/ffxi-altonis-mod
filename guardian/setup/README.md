# Install Guardian on Windows

[Download Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-2.9.1) or use the [direct download](https://raw.githubusercontent.com/35MillInteractive/ffxi-altonis-mod/main/downloads/setup-2.9.1/FFXI-Altonis-Guardian-Setup.exe). Setup needs the full `FFXI-Altonis-Mod-2.9-Private.zip` kit supplied by the project owner. The kit contains the local gameplay payload, guides, and assets. Setup finds the kit automatically when both files are in the same folder.

1. Run `FFXI-Altonis-Guardian-Setup.exe`. Use **Browse** if the kit is stored elsewhere.
2. Choose **Install Guardian**. Setup verifies and extracts the kit into **Local AppData → Programs → FFXI Altonis Mod** and creates a desktop shortcut.
3. Open Guardian and select your initialized XI Forever Offline installation and backup folder in **Settings**. Close Forever before applying the gameplay patch.

Guardian needs 64-bit Windows 10 or 11, .NET Framework 4.8, and Python 3.11 or newer. The full kit was verified against Forever server v0.4.16. For an existing Guardian installation, use **Settings → Check for updates**. [Guardian update channel](../../updates/README.md)

## Build and verify

From the project root, run `pwsh -File guardian/setup/build.ps1`. The build embeds the original Altonis harbor art and icon from `guardian/assets`. It writes Setup to `guardian/setup/bin`.

Run Setup with `--test-setup "PATH TO KIT.zip" "EMPTY FIXTURE FOLDER"` to test with a disposable desktop and installation directory. `results.txt` records the result. Run `python -B guardian/setup/package.py` to produce the local first-time bundle and release checksum reference. The public GitHub Release carries the Setup executable.
