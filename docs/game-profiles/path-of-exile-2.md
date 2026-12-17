# Path of Exile 2

Profile: `src/DefaultProfiles/Path of Exile 2.kpad` (ships with the app).

## Where things are

- Game folder: wherever Steam installed it, named `Path of Exile 2` (Steam app 2694490).
- Settings: `%USERPROFILE%\Documents\My Games\Path of Exile 2\poe2_production_Config.ini`.
- Cache: `%LOCALAPPDATA%\Path of Exile 2`.
- Log: `logs\Client.txt` in the game folder. It records each launch, connected HID controllers and areas entered.

## Findings (2026-12-16, from the files on the game PC, version 1.0.0b)

- `PathOfExileSteam.exe` (85 MB) is the game client; `PathOfExile_x64Steam.exe` (500 KB) is a stub.
  `GameProcess = PathOfExileSteam`.
- The log says `Selected XInput.dll is xinput1_4.dll`, so the game reads XInput pads, and the virtual
  Xbox 360 pad is seen. It also reads the DualSense directly over HID
  (`[GAMEPAD] HID device ...VID&0002054c_PID&0ce6... Connected`).
- There is no `InputConfig` folder or Steam Input manifest in the game folder.
- `poe2_production_Config.ini`:
  - `[DISPLAY] borderless_windowed_fullscreen=true`, `[UI] confine_mouse_to_window=false`.
    A click with the cursor on another monitor would take focus away from the game, and the game filter
    then stops the pad. Hence `LockCursor = 1`.
  - `[GENERAL] user_input_mode=gamepad`, `auto_input_method_switching=true`,
    `auto_logout_on_controller_disconnect=true`.
  - `[Gamepad_UI]` has a `_player_2` copy of every gamepad setting, and `[UI]` has
    `show_coop_player_indicator_labels` and `cx_show_name_player_2`: the PC build carries couch co-op.
  - `[ACTION_KEYS]` and `[WASD_ACTION_KEYS]` hold the game's own keyboard bindings, as Windows key codes
    (`2` after a code means with Shift; 1, 2 and 4 are the left, right and middle mouse buttons).
    In WASD mode: WASD move, left/middle/right click and Q E R T F skills, Shift + those for skills 9 to 13,
    1 and 2 flasks, 6 and 7 temporary skills, Space dodge roll, Shift attack in place, X weapon swap,
    Alt highlight, Z highlight toggle, Tab map, I inventory, Enter chat, O options, F8 screenshot.
  - `[ACTION_KEYS]` has `use_gamepad_bound_skill1` to `24`, all unbound by default: buttons get skills in the game.

## Couch co-op on PC (from guides, December 2026)

- Shared screen, not split screen. Two players at most on one PC.
- Both players need a controller. A keyboard and mouse player next to a controller player is not
  supported. This is the gap Co-op Warrior fills.
- Setup: at character select, the cog (top left) > Input, input method Controller, then a different
  device for Controller 1 and Controller 2. If Player 2 never appears, the same pad is in both slots.
  The game picks the pads here, so Co-op Warrior's player number matters less than in other games.
- Since 1.0 each player can sign in with their own account.

Sources: [pathofexile2guide.com/couch-co-op](https://pathofexile2guide.com/couch-co-op/),
[PC Gamer](https://www.pcgamer.com/games/rpg/path-of-exile-2-multiplayer-couch-co-op/).

## Default gamepad layout (from guides; they disagree)

Guides read: [PoExile](https://poexile.com/controller/setup/) (seen on a PS5 pad, patch 1.0.0b),
[keymap.io](https://keymap.io/controls/path-of-exile-2/), and search summaries of Overgear and GamerBlurb.

| Button | Agreed | Disputed |
| --- | --- | --- |
| Left stick | Move | |
| Right stick | Aim | |
| A | Interact, pick up | |
| B | Dodge roll (hold to sprint, seen on PS5) | |
| R3 | Highlight items on the ground | |
| Menu | Inventory | |
| RB | | Basic attack (PoExile) or a skill slot (keymap) |
| X, Y, RT | | Skill slots (keymap); unknown (PoExile) |
| LT | | Hold for the second skill set (PoExile) or flasks with face buttons (keymap) |
| LB | | Second skill set (two guides); unknown (PoExile) |
| D-pad left, right | | Life and mana flask (PoExile, one wiki); two guides put flasks on LT |
| D-pad down, View | | Map on D-pad down (PoExile) or on View (keymap); View held opens the bind screen (PoExile) |
| D-pad up, L3 | | Unknown |

## How the keys were chosen

- Agreed buttons get the key a PoE player already knows from the game's own keyboard layout:
  Space dodge roll, Z highlight, I inventory, Tab View (map in the keyboard layout), 1 and 2 flasks.
- Skill buttons follow the keyboard skill bar: left click / R basic attack (RB), right click / T (RT),
  Q (X), E / middle click (Y). F is interact (A).
- LT and LB are held while pressing a skill button, whichever of them the game uses for the second
  skill set, so they sit on Shift and Ctrl. Alt is left out: Alt + Tab would switch windows.
- Enter is left out: in the game's keyboard layout it opens chat.
- The mouse drives the right stick, so moving it aims like a mouse in a PC ARPG. The stick returns to
  center when the mouse stops, and the game then aims on its own.

## Risks the notes cover

- The game reads the keyboard and mouse itself. With `auto_input_method_switching=true`, a key press
  might switch the game to keyboard and mouse. Not yet seen; the profile says how to turn it off.
- With `auto_logout_on_controller_disconnect=true`, F12 (which removes the virtual pad) may log a player
  out. The profile suggests F9 to pause, which keeps the pad connected and neutral.

## Seen on the game PC (2026-12-16 evening, before this profile)

- Co-op Warrior 2.2.0 installed, Default profile, Player 1, with a DualSense over Bluetooth. Five
  launches between 21:36 and 21:51. The log shows the DualSense connecting and disconnecting, and many
  `Trying to show popup without a valid player index` warnings, which may come from a second player
  being set up. No result is recorded.

## Played on the game PC (2026-12-16 and 17, Co-op Warrior 2.2.0, before sticky aim)

- The owner bound A to left click (and the back side button), X right click, Y middle click,
  LB Q, RB E, RT R, Start the key left of 1. A on left click feels right.
- With `auto_input_method_switching=false`, a left click used as A inside menus, especially the skill
  binding menu, still turns that player's interface to keyboard and mouse. The click reaches the game
  as a real mouse click: Co-op Warrior reads buttons without blocking them, and the cursor hold only
  keeps the pointer in the corner of the game window. Setting off does not help, so the game reacts to
  mouse clicks in menus directly. Fix: keep bound mouse buttons from reaching the game, in 2.3.0 ("Keep mouse clicks from the game",
  on by default). It removes the click messages Windows sends; if the game reads clicks through Raw Input,
  it still sees them. Not yet tried in the game.
- The mouse aim felt finicky: the stick centered 30 ms after the mouse stopped. Sticky aim (on in the
  profile, 1 second) is the answer; not yet tried in the game.

## To check on the game PC

See [the backlog](../plans/backlog.md).
