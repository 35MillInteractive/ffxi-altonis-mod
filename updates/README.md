# Guardian updates

**Stay on Forever v0.4.28. Choose No when Forever offers a newer version.** Turn on **Hold updates until my mods support them**. You can still update Altonis on the Mods page.

 **Migrating from Forever v0.4.29?** Use standalone Guardian 5.4.4. It logs map validation details and warns if the map exits abnormally after a verified startup. Back up your world, close Forever and its servers, then choose a new, empty destination for the v0.4.28 copy. Keep your original world. Altonis 6.3.5 also includes Guardian 5.4.4.

**Guardian 5.4.4 supports Altonis 6.3.5 for XI Forever Offline v0.4.28 on Windows x64 with the English client.** [New installation](../README.md#new-windows-installation) · [Windows Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.4.4)

> [!WARNING]
> Playing with mods permanently removes the shield badge from Hardcore and Randomized characters. Their rules and titles stay in place. Never downgrade a world in place.

## Update an existing world

1. Log out and stop the servers. Make a backup before switching versions. For a Guardian-installed 6.0.0, 6.0.1 or 6.1.0 world, keep the original pre-patch backup in its default location, too. The installer checks it to identify changed settings.
2. Check that both your launcher and server are **v0.4.28**. If either is newer, wait for a matching release. These steps cover v0.4.28 and the handoff from verified Guardian installations of Altonis 6.0.0, 6.0.1 and 6.1.0.
3. In Forever, open **Options → Mods**. Turn on **Hold updates until my mods support them**. Choose **Check for mod updates → Update to 6.3.5**, or **Add from GitHub** and paste `35MillInteractive/ffxi-altonis-mod`.
4. Confirm Altonis is on. **Restart Forever before PLAY** and check your characters and World State. Open the mod's tool to view this world in Guardian.
5. If you also use standalone Guardian, choose **Settings → Check for updates → Install and restart** or use Windows Setup above. Setup upgrades in place. Check each registered world before retiring an older copy.

## If the launcher holds an update

Keep the hold on until the newer Forever version has a compatible Altonis release. **Update anyway** can turn off the mod and park items and job selections. [How removal and recovery work](../README.md#world-stages-and-removal).

## If something looks wrong

- **Kept restore folder**. Verify your current world first. Open Guardian Recovery to back up both copies before discarding the previous database.
- **FFXI-2003 on the Celcius or Ring**. Version 6.2.0 fixes the missing bump-mapping files. Check that XIPivot is installed in **Options → Get More**, confirm the mod is on and restart Forever. If you are still on 6.1.0, turn bump mapping off until you update.
- **Status icons**. Altonis preserves compatible HD and XIView icons. If the installer stops, include the resource names and hashes in your report. Remove private paths first.
- **Remove the mod**. Turn Altonis off in Forever. Uninstalling the standalone Guardian app is a separate action under **Settings → Uninstall Guardian**.
- **Restore a world**. Verify the recovery date before using Forever’s Restore. You can lose progress made after that date.

## Verify the download

The [stable update feed](stable.json) describes the small program that opens Setup. The [Setup release manifest](../guardian/setup/release.json) gives the size and SHA-256 of `FFXI-Altonis-Guardian-Setup.exe`. These downloads have different hashes. Guardian checks both files during an in-app upgrade.
