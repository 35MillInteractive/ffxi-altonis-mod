# Guardian updates

Open **Settings → Check for updates**, then choose **Install and restart**. Guardian verifies the update before launching it.

For a full release such as Guardian 4.2.0, the update opens the verified Windows Setup. Choose **Install Guardian** to install the new app, guides, and worker together. You can also open [Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-4.2.0) directly.

## Publish a full release

Publish and verify the GitHub Setup asset and its `guardian/setup/release.json` first. Run `guardian/setup/upgrade/build.ps1 -Destination OUTPUT`. Test the generated executable with `--test-setup-handoff "EMPTY FIXTURE FOLDER"`. Publish the resulting version directory with `updates/stable.json` in the same commit. The small executable hands off to the release's pinned Setup.

Launcher-only updates can use `guardian/build_update.py` when the new executable is compatible with the installed worker, guides, and payload.
