# Guardian updates

This hotfix adds the server support for the upcoming Signal Pearl Bar public beta. The bar is a separate mod. Players using Altonis on its own can keep playing as usual.

**Altonis 6.4.2 is for XI: Forever Offline v0.5.7 on Windows x64 with the English client.** Guardian comes with it. [Which version do I need?](../README.md#which-version-do-i-need) · [New installation](../README.md#new-windows-installation) · [Update from v0.4.28](../README.md#update-from-forever-v0428)

**Stay on Forever v0.5.7 until Altonis supports a newer version.** Turn on **Hold updates until my mods support them**. You can still update Altonis on the Mods page.

> [!WARNING]
> Playing with mods permanently removes the shield badge from Hardcore and Randomized characters. Their rules and titles stay in place. Never downgrade a world in place.

## Update an existing world

**On Forever v0.5.7:** make a backup, then open **Options → Mods → Check for mod updates** and install **6.4.2**. If the list looks the same, click **Refresh**. Check your characters and World State.

**On Forever v0.4.28:** update Altonis to **6.3.7** first, then let Forever update to v0.5.7, then press PLAY to get 6.4.2. [Full steps](../README.md#update-from-forever-v0428)

**A world that only Guardian installed (6.0.0, 6.0.1 or 6.1.0):** keep the original pre-patch backup in its default location. The 6.3.7 installer checks it. Bring the world into the launcher with 6.3.7 on Forever v0.4.28 before you update Forever.

[Guardian Setup 5.4.4](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.4.4) is a separate program for v0.4.28 worlds. It also migrates a v0.4.29 world into a new, empty v0.4.28 folder.

## If the launcher holds an update

Keep the hold on until the newer Forever version has a compatible Altonis release. **Update anyway** can turn off the mod and park items and job selections. [How removal and recovery work](../README.md#world-stages-and-removal).

## If something looks wrong

- **Kept restore folder, or an update that stops at an old restore copy**. Close Forever and open **Guardian → Recovery → Check my world**. If your characters and items look right, choose **Remove old restore copy**, then try again.
- **FFXI-2003 on the Celcius or Ring**. Version 6.2.0 fixes the missing bump-mapping files. Check that XIPivot is installed in **Options → Get More**, confirm the mod is on and restart Forever. If you are still on 6.1.0, turn bump mapping off until you update.
- **Status icons**. Altonis preserves compatible HD and XIView icons. If the installer stops, include the resource names and hashes in your report. Remove private paths first.
- **Remove the mod**. Turn Altonis off in Forever. Uninstalling the standalone Guardian app is a separate action under **Settings → Uninstall Guardian**.
- **Restore a world**. Verify the recovery date before using Forever’s Restore. You can lose progress made after that date.

## Verify the download

The [stable update feed](stable.json) describes the small program that opens Setup. The [Setup release manifest](../guardian/setup/release.json) gives the size and SHA-256 of `FFXI-Altonis-Guardian-Setup.exe`. These downloads have different hashes. Guardian checks both files during an in-app upgrade.
