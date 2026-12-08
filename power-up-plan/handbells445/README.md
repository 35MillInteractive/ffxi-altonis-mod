# Geomancer handbells · Altonis 4.4.5

| Bell | Level | Use |
| --- | ---: | --- |
| Matre #21460 | 1 | MP +30, Handbell skill +5, Conserve MP +15 |
| Filiae #21461 | 1 | MP +8, Handbell skill +2, Indicolure duration +45 seconds, including Entrust |
| Eminent #21462 | 40 | MP +25, Handbell skill +10, Geomancy +3, Fast Cast +12%, Magic Accuracy +25 |
| Nepote #21463 | 70 | MP +40, Handbell skill +15, Geomancy +5, Luopan damage taken −12%, Luopan Regen +12 HP per tick |
| Dunna #21372 | 75 | Handbell skill +45, Geomancy +8, Luopan damage taken −10%, and a ward on a fresh Luopan |

Dunna requires Adoulin Finale, ten Pioneer assignments, and two Cavern Breach clears. Claim it from Moogli for six Delve marks. The ward absorbs up to 30% of the new Luopan’s maximum HP for 30 seconds. Luopan decay and periodic HP loss continue. The 90-second cooldown is saved on the character. For Squad, each mate has its own cooldown saved on the owner. Swapping bells removes the ward without restarting the cooldown. Idris and Dunna use the higher Geomancy bonus, +10.

Build the map and test executables with `guardian/native445.py`, then seal the payload with `guardian/build445.py`. The native builder expects the previously reviewed 4.4.4 native tree and stock source archive. The two fixture commands below use the disposable server and its own database.

```powershell
python -B -X utf8 power-up-plan/reisenjima44/run.py 3 --handbells
python -B -X utf8 power-up-plan/reisenjima44/run.py 5 --handbells --combat
```
