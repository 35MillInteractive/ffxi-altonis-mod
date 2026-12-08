# Kingdom of Altonis roadmap

## The first playable stretch

Start in Selbina and build a round trip to the Kingdom’s coastal capital. The ferry, harbor, a small part of the city, and one quest are enough to establish how the expansion will feel. Use the harbor and ferry prototypes in `altonis-pier`. The public prototype scripts generate the pier, ferry, gangway, and waterline. The editable scene is part of the development handoff.

1. Build a small **isolated development fixture** with the proven level-75 rules and a disposable character. Check the Selbina transport pattern and prove that the test player can board, arrive, leave, and reconnect at either end.
2. Add the arrival interaction, a return route, and a safe recovery position. Keep the same server-side transit state through zoning and reconnecting. Exercise missed boarding, a canceled passage, and another player arriving at the same time. Use a dedicated test entrance while the real story trigger is open for design.
3. Put one original quest in the harbor or nearby city. Give it an actual objective, a failure and retry path, an earned receipt, and a clear reward. Test it at two existing World States. The second version should change something the player can feel or see, such as the accessible route, the objective, or the encounter.
4. Move one small Moogli-facing interaction behind the same existing rules. A reward inquiry or an earned dispatch is a good low-risk first candidate. Verify an existing save, a fresh save, one step down in World State, a full inventory, and duplicate delivery before moving a repeatable trade.
5. Once transit and the quest work in the English client, prove a custom zone in isolation with terrain, collision, spawned NPCs, movement, a return exit, and synchronized client and server IDs. A reuse of an existing test area can prove gameplay while the custom map pipeline is being evaluated.

## Build out a continent

The coastal capital is a home base. The rest of the expansion should open as a series of districts and distinct biomes rather than one big map import. The geography, biome lineup, characters, and chapter names are still open. Build one region at a time and use each to introduce a local story, memorable enemies, and rewards that fit that part of the world.

| World progression | Possible change in Altonis |
| --- | --- |
| First visit, once the eventual story trigger is met | The port and core services are available. First quests fit the gear players can earn in the active state. |
| Wings eras | New leads or expedition routes become available as the player proves themselves. Early equipment and support jobs keep a role. |
| Adoulin Opening and Finale | Expand the expeditions and their rewards. Make more of the continent reachable. Consider stronger encounter phases once the player has suitable equipment and Job Points. |
| Reisenjima and after the Rhapsodies bridge | Connect the high-end arc to the Rhapsodies handover. Once that story is complete, Kingdom of Altonis can become the remaining main storyline. |

These are examples for design. The user still needs to choose the first canonical entry event and how the Kingdom’s story intersects with Rhapsodies. Use the six existing World States as the first system for selecting content. Track a player’s own quest receipts separately. A character starting late should be able to begin the early Altonis chapter with sensible objectives and rewards. A world downgrade should pause later eligibility and keep earned receipts and owned gear. For an active encounter, record the chosen profile when the instance starts so rewards, difficulty, and victory checks agree.

## Put Moogli’s jobs into the world

Separate quest entry, gear delivery, and trade logic from who presents it. Over time, port officials can manage transit, local suppliers can stock job equipment, and specialist workshops can run earned upgrades. Story bridges can become quests with their own places and characters. Select destinations and order after the first slice proves the workflow. The [service map](MOOGLI-MIGRATION.md) gives owners, persistence rules, and migration checks.

## Decisions to keep open

- First canonical entry event, earliest intended World State, and whether the first visit involves an immediate quest or an optional introduction.
- Which custom-zone pipeline works with the exact Forever build and English client, including zone IDs, collision, water, lighting, navmesh, and loading on both sides.
- Final continent shape, biome order, settlement names, and which regions react to each stage.
- Where the current Rhapsodies report becomes the first or final Altonis story handover. Preserve the earned 4.4.5 route while testing the eventual ending.
- Which encounter and gear rewards suit each role. Verify physical, caster, healer, support, ranged, and pet play at 75 before defining the final tuning.
