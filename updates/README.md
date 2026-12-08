# Guardian updates

Guardian 2.9 adds **Check for updates** in **Settings**. When a newer launcher is available, choose **Install and restart**. The launcher checks the GitHub listing, verifies the download’s SHA-256, then replaces the executable and restarts. It keeps the prior executable in the app folder as `.guardian-previous.exe`.

To switch from an earlier Guardian, exit it from its tray menu. Download [FFXI Altonis Mod.exe](./2.9.1/FFXI%20Altonis%20Mod.exe) and replace the executable in the existing Guardian folder. Open the replacement and select **Settings → Check for updates**. The existing folder supplies the gameplay payload, field guides, and other local inputs.

Guardian 3.1 installs the updated worker, gameplay patch, and runtime together. Use [Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-3.1.0) to move from an earlier version. The stable executable feed is for compatible launcher-only releases.

## Publishing a launcher update

Build the versioned Guardian executable, run the updater fixture, and generate the release listing with `python -B guardian/build_update.py`. Publish the versioned executable and its matching `stable.json` together. The check reads the stable listing from the same GitHub repository. Gameplay is applied through the Patch page using the local sealed payload.
