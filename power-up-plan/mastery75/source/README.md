# Rebuilding Step 4.2.2

This is a local build of the Forever map server for version 0.4.17. Keep the matching stock executable and source revision together. The installer checks both the server revision and executable hashes. A new Forever release needs a source review, rebuild and repeat of the isolated tests before replacing those hashes.

## Source

Use the [exact Forever server archive](https://github.com/Hurami89/xi-forever-offline-server/archive/0ca30bfe4ea41edaf5bf98730629d283712bdfb6.zip) in a short, clean directory outside the game and any other Git checkout. Keep the original line endings. From this folder run `py -3 rebuild.py C:\build\forever`. The script uses Git to check and apply `mastery.patch`, then verifies all resulting files against `sources.json`. Use `--verify-only` on an already patched tree. The source license is included.

## Windows x64 build

Use an x64 Visual Studio developer terminal, the C++ build tools, CMake, Ninja, Git and Python. The local build used Visual Studio 18 Build Tools, Python 3.14, Jinja2, jsonschema, ruamel.yaml, PyYAML, regex and colorama. Use the upstream dependencies pinned in the project, including Catch2 v3.7.1. For an offline build supply extracted dependency trees as `-DCPM_<name>_SOURCE=<directory>` for each package. Run these commands from the patched source root.

```powershell
cmake -S . -B ..\build -G Ninja -DCMAKE_BUILD_TYPE=Release -DENABLE_IPO=OFF -DSTAGE_PDB=OFF -DCMAKE_POLICY_VERSION_MINIMUM=3.5
cmake --build ..\build --target xi_map xi_test
```

For the test runner, apply the separate `tests/mastery75/traits-fixture.patch` to the test source and rebuild `xi_test`. It updates two stock assertions to match the earlier Dancer trait changes. It does not change the map executable. The source archive has no Git checkout metadata, so the compiled help banner may say `unknown`. Use the source revision and file hashes in this folder for identification.

Stage the runtime with `stage.py` in a disposable server copy using the installed Power-Up modules. Run the normal SQL import against an isolated database, including the enabled modules. Use the freshly built test executable with the project's `tests/mastery75` suite. Never point the test executable at player saves. Check the map executable's DLL dependencies against the matching game installation.

For a verified private build, keep the original executable as `mastery75/bin/xi_map.stock` and the rebuilt one as `mastery75/bin/xi_map.mastery`. Record their SHA-256 digests as `stock` and `mastery` in `mastery75/build.json` with the full upstream `commit`. Build timestamps can change binary hashes. Rehearse install, repair and removal before using the package on a real character database.

## Scope

The native code changes the caps used for player training, level sync, player-based companions and eligible weapon skill merits. It leaves the base skill dataset in place for monsters, regular Trusts and pets. Both the merit menu and the fallback command share the same validation and save logic. The associated Lua, data and SQL files in the parent folder are required.


Step 3.7 also includes the second special ability changes. Enable sp37/sql and sp37/lua after mastery75. Run the tests/sp37 suites on a disposable database alongside the mastery tests. The combined patch starts from clean upstream source. Restore a full backup to undo 3.7.

4.1 includes the world equipment and Squad checks. Use the matching world41 policy, SQL, Lua and client records from the manager. Build from clean pinned source with the combined patch. Restore a matching full backup to return to an earlier world.
