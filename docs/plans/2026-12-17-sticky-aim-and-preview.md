# Sticky aim, and live pictures while Co-op Warrior is in front

- Date: 2026-12-17
- Status: Done

## Goal

- **Sticky aim**, a Mouse page option: the mouse stick keeps pointing the way the mouse last moved,
  instead of going back to the center 30 ms after the mouse stops. For games where the right stick
  aims, such as Path of Exile 2.
- **Preview while the app is in front**: with a profile limited to one game, the Dashboard keyboard,
  its controller picture, the caption and the Mouse page picture follow the keys and the mouse while
  the Co-op Warrior window is in front. Today they stay still until the game is in front, so there is
  nothing to show that the keys work.

## Approach

Sticky aim
- `MouseSettings` gets `StickyAim` (bool) and `StickyAimHold` (seconds; infinity for "until the mouse
  moves another way"). New `.kpad` settings `StickyAim = 0|1` and `StickyAimHold = <seconds>|Never`.
  Default off and 1 second, so existing profiles behave as before.
- `MouseInput.Stick`: when sticky aim is on, a mouse move of at least a tenth of a full-tilt move sets
  the held direction. The stick points that way all the way and stays there until the mouse moves
  another way, or until the hold time passes with no such move; then it goes back to the center.
  Smaller moves are hand jitter and leave the direction alone.
- Mouse page: a "Sticky aim" toggle and a "Let go after" choice in the "Mouse moves a stick" group.

Preview
- `Engine.Loop`: when the profile's game is not in front but Co-op Warrior is, the report is built
  as usual and shown (`Current`, `ActionDown`), but the virtual pad gets the neutral report.
  New `Engine.Previewing`.
- Dashboard caption: while previewing, "The game gets your keys while it is in front".
- See [decision 0009](../decisions/0009-preview-without-sending.md) for why the pad stays neutral.

## Steps

- [x] `GameProfile`: `MouseSettings` fields, parse and write `StickyAim`, `StickyAimHold`.
- [x] `MouseInput.Stick`: sticky aim.
- [x] `Engine`: preview while the app is in front; `ActionDown` and `Current` follow it.
- [x] Mouse page: toggle, hold choice, hint text.
- [x] Dashboard caption and state text.
- [x] Path of Exile 2 profile: sticky aim on.
- [x] Docs: `package/README.txt` settings list, architecture, game notes.

## Testing

- Parse and write round trip of a profile with and without the new settings (old files keep loading).
- On the dev PC with a game-limited profile: the Dashboard lights up with Co-op Warrior in front, and
  `[T]::Pads()` reads the virtual pad neutral meanwhile.
- Mouse page with sticky aim: the stick keeps pointing after the mouse stops, lets go after the hold
  time, and turns at once when the mouse moves another way.
- Game PC: aim in Path of Exile 2 with sticky aim on.

## Out of scope

- Keeping mouse clicks and keys from reaching the game (low-level hooks). Separate plan.
