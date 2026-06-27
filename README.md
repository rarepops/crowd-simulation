# crowd-simulation

A Unity **flow-field pathfinding** crowd simulation — thousands of agents stream
toward a goal across an obstacle grid by following a precomputed vector field,
rather than each running its own path search.

## How it works

The grid does the path-finding once; the agents just follow it:

- **GridManager** builds an `Length × Width` grid of tiles (stored as a 1D array)
  with random obstacles. For a target tile it runs a **brushfire BFS** to fill a
  **distance field**, then derives a **vector (flow) field** pointing every tile
  one step closer to the goal — with corner-correction so paths don't clip
  diagonally through obstacle corners.
- **Tile** holds its grid coordinates, neighbours, obstacle flag, and the
  per-target distance/vector fields.
- **Actor** follows the flow field at its tile, picking a new random free target
  on arrival. With `UseRaycast` on, it casts a small **vision cone** (one forward
  ray plus two side rays) for local avoidance — steering around neighbours and
  damping speed when something's ahead. `Direction` is the 4-way enum used by the
  field, and **TileGizmo** draws the field for debugging.
- **Utility/LoadScene** plus the **Menu** scene let you switch between demos
  (Esc returns to the menu).

The bundled scenes scale the same system up — `1_Actor`, `9_Actors`,
`200_Actors`, `2000_Actors_NoRigidbody`, each with a `_Raycast` avoidance variant,
plus a `Flow_Grid_Generator_Demo`.

## Project layout

```
Assets/
  Scenes/      1/9/200/2000-actor demos (+ _Raycast variants), Flow_Grid_Generator_Demo, Menu
  Scripts/     GridManager, Tile, Actor, Direction, TileGizmo, Utility/LoadScene
Packages/      Unity Package Manager manifest
ProjectSettings/
```

## Running it

Open the folder as a project in the Unity Hub. It was created with **Unity
2018.2.3f1**; a current editor will offer to upgrade it on first open. Open
`Assets/Scenes/Menu.unity` (or any actor-count scene) and press Play. On a grid
selected in `GridManager`, tweak `Length`/`Width`/`RandomOccupiedTiles` to change
the map.

## License

Copyright © 2018–2026 Rares-Sebastian Popa.

Licensed under the **PolyForm Strict License 1.0.0** — see [LICENSE.md](LICENSE.md).
This permits noncommercial use only, with no distribution of the software or of
changes or new works based on it.
