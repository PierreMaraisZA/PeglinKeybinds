# PeglinKeybinds

Rebind Peglin's keyboard and controller controls from inside the game, with the game's own button prompts following your bindings.

## Features

- **Controls in the Options menu.** It's the first row in the main menu's Options. It's built from the game's own Options panel, so it looks like it belongs.
- **Keyboard and controller columns.** Every action shows its keys and controller buttons, with their icons. No controller plugged in? You see the game's default pad buttons, greyed out.
- **Readable names.** Actions are sorted into Gameplay, Menus, Loadout & Encirclepedia, Mouse and Mods, and called things like "Aim Left" instead of the game's internal names.
- **Replace, Add, Default or Unbind.** Pick a binding and choose what to do with it. Add keeps your current keys and adds another, the way Fire has three by default. Works with the mouse, keyboard or a controller.
- **Page jumps.** **LT** and **RT**, or **Page Up** and **Page Down**, move **10 rows** at a time.
- **Back and Reset.** Back closes the screen, and so does your usual back button. Reset puts the keyboard, controller or mouse column back to defaults. It has no shortcut, so you won't hit it by accident.
- **Ctrl + F5 from the main menu.** Opens Options and then Controls. The pause menu has no Options screen, so set your controls before a run. Change the key with `OpenControlsKey`.
- **Other mods' keys.** Key settings from every installed BepInEx mod show up in a Mods section, with each mod's own description. Changes go straight into that mod's config. Debug and testing keys are left out.
- **Clash warnings.** A binding turns amber when a mod or another action uses the same key, and its pop-up tells you which. Keys the game shares on purpose, like Enter for Select and Fire, aren't flagged.
- **Button prompts follow your bindings.** On-screen prompts, including the Fire and discard buttons in battle, show the key you actually bound. Unbind an action and its prompt goes away. Keys the game has no icon for get one drawn in the same pixel style.
- **Saved per controller model.** Your bindings survive restarts and come back when you plug the same kind of controller in again.

## Installation

**With a mod manager (recommended):**
1. Install r2modman or the Thunderstore Mod Manager.
2. Search for PeglinKeybinds and install it. BepInEx is installed for you.
3. Launch Peglin.

**Manually:**
1. Install [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).
2. Put `PeglinKeybinds.dll` in `Peglin/BepInEx/plugins/`.
3. Start the game once to create the config file.

## Settings

Change these in `BepInEx/config/PeglinKeybinds.cfg` (start the game once to create it). Restart the game after changing them.

| Setting | Default | What it does |
|---|---|---|
| `ListenSeconds` | 5 | How long the Controls screen waits for a key or button after you pick a binding to change |
| `OpenControlsKey` | Ctrl + F5 | Opens Options > Controls from the main menu. `None` turns it off |

Your bindings are saved in `BepInEx/config/PeglinKeybinds.bindings`. Delete that file while the game is closed to go back to the game's defaults.

## Compatibility

- Built for **Peglin v2.0.20**.
- Requires [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).

## Good to know

- Shared keys stay shared. Peglin uses some keys for both a menu action and a gameplay action (Enter is both Menu Select and Fire). Rebinding one doesn't change the other, so rebind both if you want them to move together.
- Single keys only. Combos like Ctrl + Right Arrow can't be recorded; changing a binding replaces it with a single key.
- A few keys are hard-wired in the game itself and can't be rebound: left click, Ctrl+C to copy a seed, and the mouse wheel for stopping scrolling text.
- Some mods read their keys only at startup. If a mod key change doesn't take effect, restart the game. Mods that keep their keys outside their main BepInEx config don't appear in the Mods section.

## Some of my other mods

- [PeglinBalatroScore](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinBalatroScore/) — a Balatro-style pegs × damage score, with flames and a bomb chest.
- [PeglinEggAutoDiscard](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinEggAutoDiscard/) — spend a discard on the Egg automatically, so you never shoot it by accident.
- [PeglinFonts](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinFonts/) — change the font of every text in the game.
- [PeglinMaxSpeed](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinMaxSpeed/) — play at up to 15× speed without physics bugs.
- [PeglinQuickRestart](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinQuickRestart/) — hold a button to restart your run.
- [PeglinRelicRerolls](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinRelicRerolls/) — reroll the relics you're offered.

[Check out all my Peglin mods](https://old.thunderstore.io/c/peglin/p/PierreMarais/)

### [Please consider buying me a coffee ☕](https://ko-fi.com/pierremarais)
