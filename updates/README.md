# Guardian updates

**Guardian 5.1.0** installs **Altonis 6.1.0** for the **English Windows version of XI: Forever Offline v0.4.28**.

[Windows Setup and release notes](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.1.0) · [First installation and both Forever download options](../README.md#new-windows-installation)

## Update an existing world

**You can go straight from Forever v0.4.24 and Altonis 5.3.15 to v0.4.28 and Altonis 6.1.0.** If you already have v0.4.27, use the same steps. If your kit and server are already v0.4.28, skip step 2.

> [!WARNING]
> Never downgrade a world with characters. If your installation is newer than v0.4.28, wait for a matching Altonis update. Playing with launcher mods on permanently removes the shield badge from Hardcore and Randomized characters. Their rules and titles stay in place.

1. Log out and stop your servers normally. Close the game, Ashita and launcher. In your current Guardian, select **Backups → New backup → Create backup**. Let it finish, keep that backup private and close Guardian.
2. Open your existing Forever launcher. When it offers **v0.4.28**, choose **Update now**. Let the kit and server update, including the database migration. Allow the launcher to restart as needed. Verify both versions, then close Forever. If Guardian still reports the old version or missing setup files, follow [the recovery steps](#if-something-looks-wrong) before applying. Keep the ZIP instructions for fresh installations only.
3. In Guardian choose **Settings → Check for updates → Install and restart**, or [download the Windows Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.1.0). Choose **Install Guardian**.
4. In Guardian 5.1.0 open **Settings**, choose your existing installation and backup folder, then save. Select **Patch → Apply patch → Back up and apply**. Check **History**. After every kit update, **Apply, then restart Forever** before PLAY.
5. In Forever’s **Options → Mods**, turn on **Kingdom of Altonis** and select **Hold updates until my mods support them**. Restart the launcher for the presets. If Play asks to reapply after a supported update, allow it.
6. Check your characters and World State. Keep the backup you made in step 1. Guardian’s second backup is from after Forever migrated the world.

## If the launcher holds the update

A v0.4.27 installation can show **Update held** because the previous Altonis registration lists only that version. If the launcher names other mods, check their v0.4.28 updates first.

When the offered update is **v0.4.28** and **Kingdom of Altonis** is the only blocker, temporarily clear **Options → Mods → Hold updates until my mods support them**. Click **Update now** again, confirm **Update anyway?** and let the kit, server and world migration finish. Close Forever and follow steps 3–6 above. Turn the hold back on before playing.

## One Guardian folder

Setup updates Guardian in place. Choose your current world in Guardian and apply the patch before retiring old copies. Open any additional worlds in the new Guardian and update each registration. Review old copies before approving removal. Keep any folder you still use.

## If something looks wrong

- **The game needs to finish setup.** If Guardian still sees the old version or missing files in the updated folder, start the game once and exit so Forever finishes its update. Avoid travel during setup. Close the servers and launcher, then refresh Guardian. **Apply, then restart Forever** before resuming play.
- **Status icons.** Guardian combines the 12 Time Mage images with compatible HD tables. XIView v2.5.4 Normal and Widescreen were tested. If a scan stops, keep your files and include the reported resource names and hashes in your support request. Remove any private paths first.
- **Wrong version or installation.** Check the path to `VERSION.txt` in Guardian’s warning. **Settings → Find installations** shows server versions next to detected folders. **Browse** lets you choose the folder containing `launcher.bat`.
- **FFXI-2003 on the Celcius or Altonis Ring.** Close the game, servers and launcher. Select the correct kit in Guardian and check **Patch** for the exact XIPivot problem. Apply, then restart Forever before PLAY. If the error continues, report what Patch says.
- **Missing XIPivot.** In Forever, install **XIPivot** from **Options → Get More**. Close Forever, refresh Guardian and apply again.
- **Update unavailable.** Run [Guardian 5.1.0 Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.1.0) directly, then apply the patch in Guardian.
- **Need to restore a world.** Close the game, launcher and servers. Use Guardian’s **Backups** page and check the date of the recovery point before restoring. Progress made after that backup may be lost.
- **Remove the app.** Turn off Altonis in Mods and close Forever. In Guardian, choose **Settings → Uninstall Guardian**. Review the backup location before confirming. Guardian keeps backups, settings and changed files. Turning off the entry or uninstalling the app leaves applied game changes in place.

## Verify the download

The [stable update feed](stable.json) describes the small program that opens Setup. The [Setup release manifest](../guardian/setup/release.json) gives the size and SHA-256 of `FFXI-Altonis-Guardian-Setup.exe`. These downloads have different hashes. Guardian checks both files during an in-app upgrade.
