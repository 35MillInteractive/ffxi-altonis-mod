# Guardian updates

**Guardian 5.0.0** installs **Altonis 6.0.0** for the **English Windows version of XI: Forever Offline v0.4.27**.

[Windows Setup and release notes](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.0.0) · [First installation and both Forever download options](../README.md#new-windows-installation)

## Update an existing world

1. Log out and shut down your server normally. Close Forever and make a backup before changing versions.
2. Confirm your Forever kit and server are **v0.4.27**. If you upgraded from an older version, use **Play** once to prepare the English client and close everything again. **Never downgrade a world with characters.** If you already have a newer server, wait for a matching Altonis update.
3. In Guardian, choose **Settings → Check for updates → Install and restart**. This release opens the full Windows Setup. Choose **Install Guardian** to install the new app, patch files and guides together.
4. Open Guardian 5.0.0. Under **Settings**, choose your existing installation and backup folder, then save. Open **Patch → Apply patch → Back up and apply**. Check the result in **History**.
5. In Forever’s **Options → Mods**, turn on **Kingdom of Altonis** and select **Hold updates until my mods support them**. Restart the launcher for the presets. If Play asks to reapply after a supported update, allow it.

> [!WARNING]
> Playing with mods on permanently removes the shield badge from Hardcore and Randomized characters. Their rules and titles stay in place.

## If something looks wrong

- **Wrong version or installation.** Check the path to `VERSION.txt` in Guardian’s warning. **Settings → Find installations** shows server versions next to detected folders. **Browse** lets you choose the folder containing `launcher.bat`.
- **Missing XIPivot.** In Forever, install **XIPivot** from **Options → Get More**. Close Forever, refresh Guardian and apply again.
- **Update unavailable.** Run [Guardian 5.0.0 Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.0.0) directly, then apply the patch in Guardian.
- **Need to restore a world.** Close the game, launcher and servers. Use Guardian’s **Backups** page and check the date of the recovery point before restoring. Progress made after that backup may be lost.
- **Remove the app.** Turn off Altonis in Mods and close Forever. In Guardian, choose **Settings → Uninstall Guardian**. Review the backup location before confirming. Guardian keeps backups, settings and changed files. Turning off the entry or uninstalling the app leaves applied game changes in place.

## Verify the download

The [stable update feed](stable.json) describes the small program that opens Setup. The [Setup release manifest](../guardian/setup/release.json) gives the size and SHA-256 of `FFXI-Altonis-Guardian-Setup.exe`. These downloads have different hashes. Guardian checks both files during an in-app upgrade.
