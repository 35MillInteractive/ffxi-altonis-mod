# FFXI Altonis Mod

Altonis is a level-75 progression mod for XI Forever Offline. Its goal is to make Wings of the Goddess, Seekers of Adoulin, and Rhapsodies of Vana’diel playable to completion without raising the character level cap. Earn story milestones, advance the server’s World State in Guardian, and build stronger level-75 sets from the rewards that open along the way. Capacity Points become an earned unlock in Adoulin Opening, with later upgrades in Adoulin Finale and Reisenjima.

## Progression at level 75

| World State | Rewards and progression |
| --- | --- |
| Base | Rebalanced gear, jobs, and skill training from level 1 to 75 |
| I · Wings Opening | The first earned World State and its equipment tier |
| II · Wings Finale | Three national story routes, the Wings finale, and Shinryu |
| III · Adoulin Opening | Pioneer assignments, Opening rewards, and Job Point ranks 1–10 |
| IV · Adoulin Finale | Finale story and rewards, Job Point ranks 11–15, and Dunna |
| V · Reisenjima | Island trials, earned endgame weapons, and Job Mastery at rank 20 |

Guardian backs up and restores a local server, reapplies compatible gameplay patches, and verifies milestones before the player advances the world. The equipment, job, combat, and world route guides work offline with the full local build. [Geomancer handbells](power-up-plan/handbells445/README.md)

## Guardian updates

Download [Guardian Setup](https://github.com/35MillInteractive/ffxi-altonis-mod/releases/tag/setup-3.1.0) to install Guardian 3.1, the Altonis 4.4.6 patch, and the field guides in one step. Guardian works with an initialized English XI Forever Offline v0.4.17 installation. It creates a desktop shortcut and applies gameplay changes only when you choose **Back up and apply** in Guardian. [First-time installation](guardian/setup/README.md)

Guardian 3.1 loads item icons from your English Forever client and shuffles music you add from your own files or folders. Use the full Setup download to move from an earlier version. Compatible launcher-only updates use **Settings → Check for updates**. [Guardian update channel](updates/README.md)

## Kingdom of Altonis

The next project is a custom expansion with a new continent, multiple biomes, and encounters and rewards that respond to the active World State. Moogli currently bridges missing Forever activities and offers temporary reward exchanges. The expansion will move those services into its quests, locations, and NPCs while carrying forward earned progress. The Kingdom’s story and new zones are in development. [Expansion roadmap](kingdom-of-altonis/ROADMAP.md) · [Harbor and ferry prototypes](altonis-pier/)

## Source and build inputs

Gameplay patch 4.4.5 gives each GEO handbell a distinct use. Dunna stays in Adoulin Finale and wards a newly placed Luopan against bursts of damage. [Handbell balance and behavior](power-up-plan/handbells445/)

The repository contains reviewed Guardian source, the handbell implementation, progression documentation, and original harbor prototypes. The released map uses the exact Forever v0.4.17 server revision. Guardian reconstructs its client edits locally from the initialized English client. [Upstream native code license](power-up-plan/mastery75/source/LICENSE)
