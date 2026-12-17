# Keep mouse clicks from the game

- Date: 2026-12-17
- Status: Done

## Goal

A mouse button bound to a controller button presses only that button while the game is in front.
In Path of Exile 2, a left click bound to A turned menus to keyboard and mouse, even with the game's
automatic input switching off, because the game also got the real click.

## Approach

- `src/Core/MouseButtonBlock.cs`: a low-level mouse hook on its own thread. It swallows the press of a
  bound button while blocking is on, and the release of every press it swallowed.
- `Engine`: blocks while the pad is live, the profile has a game filter, mouse buttons are on and the
  new setting is on. `Down` reads swallowed buttons from the hook.
- New `.kpad` setting `BlockMouseButtons` (default 1) and a Mouse page switch,
  "Keep mouse clicks from the game".

## Findings

- A test on the dev PC: a Raw Input reader still got a click the hook swallowed, and
  `GetAsyncKeyState` did not show it. So the hook hides clicks from games that use window messages
  or `GetAsyncKeyState`, not from games that read Raw Input. Path of Exile 2 is untested.
- Without a game filter the pad is live in every window, Co-op Warrior's included, so swallowing
  there would leave no way to click. The engine never blocks without a game filter.

## Steps

- [x] `MouseButtonBlock`, engine wiring, setting, Mouse page switch.
- [x] Path of Exile 2 profile: on, with a note.
- [x] Docs: `package/README.txt`, architecture, game notes, backlog.

## Testing

- Done on the dev PC with injected side-button presses: a swallowed press reads as held and not in
  `GetAsyncKeyState`, the release clears it, a release after blocking stops is still swallowed, and
  the hook thread stops at once.
- Game PC: left click as A in the skill binding menu stays in controller mode.

## Out of scope

- Keys and mouse movement still reach the game.
