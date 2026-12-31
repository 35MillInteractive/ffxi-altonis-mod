# Guardian updates

**The Tougher enemies setting starts ON.** In Guardian, open the Altonis patch page and use **Tougher enemies** under World rules. Save your choice and press **PLAY** in Forever. You can change equipment bonuses separately.

The HP multipliers for ordinary and notorious monsters are **1.30×** at Base, **1.45×** at Wings opening, **1.60×** at Wings finale, **1.75×** at Adoulin opening, **1.90×** at Adoulin finale and **2.00×** at Reisenjima. They multiply your launcher setting, up to **2.00×** total. Switching the rule off uses your launcher setting.

Trade exactly **500,000 gil** to the goblin for a Timeless Hourglass. Mog Tent and Signal Pearl Bar are separate mods.

**Altonis 6.5.3 is for XI: Forever Offline v0.5.10 on Windows x64 with the English client.** Guardian comes with it. [Which version do I need?](../README.md#which-version-do-i-need) · [New installation](../README.md#new-windows-installation) · [Update your world](../README.md#update-your-world)

**Stay on Forever v0.5.10 until Altonis supports a newer version.** Turn on **Hold updates until my mods support them**. You can still update Altonis on the Mods page.

> [!WARNING]
> Playing with mods permanently removes the shield badge from Hardcore and Randomized characters. Their rules and titles stay in place. Never downgrade a world in place.

## Update an existing world

**On Forever v0.5.10:** make a backup, then open **Options → Mods → Check for mod updates** and install **6.5.3**. If the list looks the same, click **Refresh**. Check your characters and World State.

**On Forever v0.5.7 or v0.5.9:** make a backup, let Forever update to v0.5.10, then install **6.5.3** on the Mods page before you press PLAY. [Full steps](../README.md#update-your-world)

**On Forever v0.4.28:** update Altonis to **6.3.7** first and make a full backup. [Then follow these steps](../README.md#update-from-forever-v0428)

**A world that only Guardian installed (6.0.0, 6.0.1 or 6.1.0):** keep the original pre-patch backup in its default location. The 6.3.7 installer checks it. Bring the world into the launcher with 6.3.7 on Forever v0.4.28 before you update Forever.

[Guardian Setup 5.4.4](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.4.4) is a separate program for v0.4.28 worlds. It also migrates a v0.4.29 world into a new, empty v0.4.28 folder.

## If the launcher holds an update

Keep the hold on until the newer Forever version has a compatible Altonis release. **Update anyway** can turn off the mod and park items and job selections. [How removal and recovery work](../README.md#world-stages-and-removal).

## If something looks wrong

- **An install stopped and names a recovery folder**. Close Forever. The folder is in **backups** and starts with `Altonis-Recovery-652`. Its **Recover.cmd** backs up both copies of your world before it removes the old one, and asks you first. Only confirm when you know the current world is right. Not sure? Keep everything and ask us.
- **Kept restore folder, or an update that stops at an old restore copy**. Close Forever and open **Guardian → Recovery → Check my world**. If your characters and items look right, choose **Remove old restore copy**, then try again.
- **FFXI-2003 on the Celcius or Ring**. Version 6.2.0 fixes the missing bump-mapping files. Check that XIPivot is installed in **Options → Get More**, confirm the mod is on and restart Forever. If you are still on 6.1.0, turn bump mapping off until you update.
- **Status icons**. Altonis preserves compatible HD and XIView icons. If the installer stops, include the resource names and hashes in your report. Remove private paths first.
- **Remove the mod**. Turn Altonis off in Forever. Uninstalling the standalone Guardian app is a separate action under **Settings → Uninstall Guardian**.
- **Restore a world**. Verify the recovery date before using Forever’s Restore. You can lose progress made after that date.

## Guardian’s own updates

Since 5.5.0, **Settings** in Guardian can check for a newer Guardian made for your Altonis version, and repair missing or changed Guardian files. It never changes your world. Finish any running operation first, then exit Guardian from the tray and reopen it on the Mods page.

## Verify the download

The [stable update feed](stable.json) describes the small program that opens Setup. The [Setup release manifest](../guardian/setup/release.json) gives the size and SHA-256 of `FFXI-Altonis-Guardian-Setup.exe`. These downloads have different hashes. Guardian checks both files during an in-app upgrade.
