# 0009. The pad stays neutral while Co-op Warrior is in front

- Date: 2026-12-17
- Status: Accepted

## Context

A profile limited to one game drives the pad only while that game is in front. Players asked for the
Dashboard pictures to react while the Co-op Warrior window is in front too, to see that the keys work.

## Decision

While Co-op Warrior is in front and the profile's game is not, the engine builds the report from the
keys and the mouse and shows it, but sends the neutral report to the virtual pad.

## Alternatives considered

- Send the keys to the pad while Co-op Warrior is in front: the game would get input while the player
  clicks around the app. With mouse buttons bound to face buttons, every click on a switch would also
  press a button in the game, and moving the mouse would aim.

## Consequences

- What the pictures show while the app is in front is not what the game gets; the caption says so.
- Profiles that work in any program are unchanged: their keys reach the pad wherever they are pressed.
