# Guardian Windows Setup

[Download Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-4.4.1) and run `FFXI-Altonis-Guardian-Setup.exe`. Setup includes Guardian 4.4.1, Altonis 5.3.13, the field guides, and its Python runtime. It installs for the current Windows account and creates a desktop shortcut.

1. Install and update **XI Forever Offline v0.4.24** separately. Use **Play** once to initialize its English client, then close the game, Forever server, and Forever launcher.
2. Run **Guardian Setup** and select **Install Guardian**.
3. In Guardian, confirm your Forever folder in **Settings**. Open **Patch** and choose **Back up and apply**. Guardian verifies the backup and the changes before you restart Forever.

Use 64-bit Windows 10 or 11 with .NET Framework 4.8. Guardian reads compatible item and spell records from your local English client. Open Equipment, World Gear, Armor Paths, or Moogli through Guardian to build a local icon cache from your English game files. Click the soundtrack title or use **Settings → Manage soundtrack** to add MP3, WAV, or WMA files. You can select the `assets` folder of your earlier personal build to pick up your existing playlist. Guardian remembers the original file locations.

If you already have Guardian, use **Settings → Check for updates** to download and open Setup. If you run Setup directly, exit the older tray app first.

## Rebuild and verify

Use `guardian/native446.py` and `guardian/build446.py` to reproduce the gameplay payload from the prior sealed build and verified Forever inputs. Build Guardian with `guardian/build.ps1 -Public -Destination APP -PayloadSource STAGED_PAYLOAD`. Run `python -B guardian/setup/public_app.py APP PYTHON_EMBED_ZIP guardian.zip` using the official Python 3.13.17 Windows x64 embeddable package. Then run `guardian/setup/build.ps1 -Package guardian.zip -Destination OUTPUT`.

Setup accepts `--test-setup "EMPTY FIXTURE FOLDER"` to rehearse installation with a disposable desktop. The full patch rehearsal uses the bundled Python worker from that installation and a freshly initialized Forever server copy. [Official Python runtime](https://www.python.org/downloads/release/python-31317/)
