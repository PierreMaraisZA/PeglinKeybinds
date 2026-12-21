# Building PeglinKeybinds

You need the .NET SDK and Peglin with BepInEx installed.

- `dotnet build -c Release` builds the plugin and copies it into the game's `BepInEx/plugins/PeglinKeybinds` folder.
  Pass `-p:GamePath="D:\Games\Peglin"` if the game isn't in the default Steam folder.
- `dotnet test tests/PeglinKeybinds.Tests.csproj` runs the unit tests (they don't need the game).
- `powershell -NoProfile -ExecutionPolicy Bypass -File pack.ps1` checks versions, runs the tests, builds Release and
  writes the Thunderstore zip to `dist\`.

Debug builds include a UI test harness (`src/DevDump.cs`). It only runs if `BepInEx/config/PeglinKeybinds.dump`
exists: it opens Options and the Controls screen, takes screenshots and then quits the game.
