CENTER DUEL CREST
=================
AI-generated transparent stone engraving for the center of Maze Duel's arena.
Scene object: CenterDuelCrest, at (0, 0), approximately 3.8 floor tiles across.
Sprite sorting order -8: above Floor/FloorDetails, below traps, walls and fighters.
No collider, damage, or gameplay interaction. Muted tint and partial opacity keep attacks and traps readable.
The original transparent PNG is retained; Unity imports it at 128px with Point filtering for the pixel-art map.

Three additional fixed trap instances are under PlacedSpikeTraps in MainMaze.
Their positions can be moved in Edit mode. RandomSpikeTraps avoids placing its traps within Minimum Spacing of fixed traps.

Current scene uses StoneDuelCrestBloodied.png: distressed warm paint, branching cracks and visible crimson floor stains. Blood marks are static decoration, not a dynamic damage effect.
