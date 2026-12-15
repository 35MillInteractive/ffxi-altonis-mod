# Kingdom of Altonis

**Altonis 6.0.0 · Guardian 5.0.0 · XI: Forever Offline v0.4.27 · Windows x64, English client**

[Download Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.0.0) · [New installation](#new-windows-installation) · [Update an existing world](#guardian-updates) · [Unlock Time Mage](#unlock-time-mage)

Altonis brings the stories of Wings of the Goddess, Seekers of Adoulin and Rhapsodies of Vana’diel to level 75. Earn new World States through story milestones, take the Celcius from Selbina to Port Altonis and learn to turn back time as **Time Mage**. Set a Rewind checkpoint on an ally, echo your next spell with Double or Triple, and raise your Time Magic skill as you cast.

> [!WARNING]
> Playing a **Hardcore or Randomized** character with launcher mods on permanently removes its shield badge. The character keeps its rules and title.
>
> **Never downgrade a world with characters.** If your server is newer than v0.4.27, wait for a compatible Altonis release.

## New Windows installation

Use both Windows ZIPs from one row. Both provide the same v0.4.27 files. The Altonis copies are hosted with Hurami’s permission. For Linux builds and the complete official release, see Hurami’s links.

| Forever v0.4.27 | Launcher kit | Server |
| --- | --- | --- |
| Official release by Hurami | [Official kit](https://github.com/Hurami89/xi-forever-offline/releases/tag/v0.4.27) | [Official server](https://github.com/Hurami89/xi-forever-offline-server/releases/tag/v0.4.27) |
| Altonis Windows mirror | [Mirrored kit](https://github.com/35MillInteractive/xi-forever-offline/releases/tag/v0.4.27) | [Mirrored server](https://github.com/35MillInteractive/xi-forever-offline-server/releases/tag/v0.4.27) |

1. Choose the files ending in `-v0.4.27-win64.zip`. Forever’s standalone Setup downloads the newest kit, which may be newer than the version supported here.
2. Extract the launcher kit into a new folder. In **XI Forever Offline**, create a **server** folder. Extract the server ZIP and copy the **contents** of `xi-forever-offline-server-v0.4.27` into that folder. Check that `server/xi_map.exe` and `server/sql/` are directly inside the installation.
3. Run `launcher.bat`. Complete first setup with the English client. Install **XIPivot** from **Options → Get More** if needed. Use **Play** once so Forever prepares its client files. Decline updates beyond v0.4.27.
4. Log out, shut down the servers normally and close the game, Ashita and launcher.
5. Run `FFXI-Altonis-Guardian-Setup.exe` from the [Guardian 5.0.0 release](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.0.0) and choose **Install Guardian**. Open Guardian and follow the patch steps below.

## Apply Altonis and turn it on

1. In Guardian **Settings**, choose the folder containing `launcher.bat`. **Find installations** lists detected folders and server versions. Use **Browse** for a custom location. Save a backup location outside the game and app folders.
2. Select **Patch → Apply patch → Back up and apply**. Guardian verifies a recovery backup before making changes. Let the operation finish and check **History**.
3. Open Forever’s **Options → Mods** and turn on **Kingdom of Altonis**. Select **Hold updates until my mods support them**. Restart the launcher so the new presets appear.
4. If **Play** asks to reapply Altonis after a supported update, accept the prompt. Keep Guardian installed for reapply, backups, restore, World State changes and the offline guides.

Guardian installs Altonis. The launcher’s **Add from GitHub** option is available for the separate [Squad Chatter 4.1.0](https://github.com/35MillInteractive/squad-chatter/releases/tag/v4.1.0) mod, which also works on unmodified Forever. Guardian’s **Mods and Squad Chatter** card shows what it finds.

## Guardian updates

1. Back up your current world **before** updating Forever. For an older installation, update the kit and server to **v0.4.27**. Use Play once, then close the game, servers and launcher.
2. In Guardian select **Settings → Check for updates → Install and restart**. The updater opens the verified Windows Setup for Guardian 5.0.0. Choose **Install Guardian**. You can also [download Setup directly](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-5.0.0).
3. Open Guardian 5.0.0, select your **existing** installation and [apply Altonis 6.0.0](#apply-altonis-and-turn-it-on). Keep the recovery backup through your first play session.

Guardian checks the selected server’s `VERSION.txt`. If the version looks wrong, compare the file path in the warning with the installation you use to play. [Update and recovery help](updates/README.md)

## Unlock Time Mage

Earn a **Boarding Permit** through *The Road to Aht Urhgan* or *Inescapable Binds*. Take the **Celcius** from Selbina toward Port Altonis. Talk to **Nomadi** on deck to start **The Stopped Clock**. Examine the three stuck moments marked `???` and report back to Nomadi. Pirates can board during the quest. If you run out of time, continue on another outbound crossing.

The **Ferryman** unlocks TIM at Port Altonis and gives you a **Secondhand Dirk** and **99 Aether Rounds**. If your bag was full, make two free slots and speak to him again.

| Need | Where to go |
| --- | --- |
| Scrolls and supplies through level 50 | **Moogle Cadets** in Windurst Woods, Bastok Markets, Southern San d’Oria, Ru’Lude Gardens and Aht Urhgan Whitegate |
| The full range of scrolls and gear for gil | Finish the harbor welcome, then beat **Time Mage Mog** in the plaza on a level 30+ job. His trial opens the shop. |
| Minute Hand, Hour Hand and Aeon Hand | **Clockmaker Mog** in Port Altonis. Bring your previous dagger and trade materials. Aeon Hand also costs 120 Bounty. |

## Progression at level 75

Use Guardian’s World State guide to check milestones and advance one pack at a time.

| World State | Rewards and progression |
| --- | --- |
| Base | Rebalanced gear, jobs and skill training from level 1 to 75 |
| I · Wings Opening | First earned equipment tier |
| II · Wings Finale | Three national story routes and the Wings finale |
| III · Adoulin Opening | Pioneer assignments, Capacity Points and Job Point ranks 1–10 |
| IV · Adoulin Finale | Finale rewards, Job Point ranks 11–15 and Dunna |
| V · Reisenjima | Island trials, endgame weapons and Job Mastery at rank 20 |

**Stuck at Rhapsodies 2-26?** The Hall of Transference gives a hint for the Altonis route. Once World State IV is open and you’ve cleared **Undying Light**, take a level 75 job to the Crag of Holla and use `!reisenjima crossing`, then `!reisenjima rift`.

**Still on the list** are Shinryu’s battle for *The Wyrm God*, the remaining Vana’versary objectives, and DNC, SCH, GEO and RUN as squad mates.

## Project references

[Kingdom roadmap](kingdom-of-altonis/ROADMAP.md) · [Harbor and ferry prototypes](altonis-pier/) · [Geomancer handbells](power-up-plan/handbells445/README.md) · [Upstream native code license](power-up-plan/mastery75/source/LICENSE)
