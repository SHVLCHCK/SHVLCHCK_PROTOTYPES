# The hillside

Seen from the side: the heroine runs and jumps across a hillside, throws clods of earth and jumps on enemies. Beetles walk to and fro, frogs hop, bees fly, and toads stand still and spit after a warning. Only beetles, frogs and bees hurt when she touches them. A boar with two stages guards the flag, and before it is a place at which she begins again.

It shows the libraries `Shvlchck.Platforming`, `Shvlchck.Fights`, `Shvlchck.Enemies`, `Shvlchck.FightViews` and `Shvlchck.MapViews`. The guide explains [running and jumping](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#run-and-jump) and [fights seen from the side](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#fights-seen-from-the-side).

| File | What it does |
|---|---|
| [HillsideField.cs](HillsideField.cs) | The rules. This is the file to read first |
| [HillsidePicture.cs](HillsidePicture.cs) | Says in which order the engine draws the level, everybody and the signs |
| [HillsideCorner.cs](HillsideCorner.cs) | Connects the rules to the keys and the sounds |
| [HillsideFiles.cs](HillsideFiles.cs) | What is in the data files |
| [data/hillside/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/data/hillside) | How she runs and jumps, the moves, the enemies, the level and the look |

To use it in a game of your own, make one that starts from it: `dotnet run --project tools/Shvlchck.Cli -- new <Name> <folder> --like hillside`. Such a game has this corner and everything that it needs, and nothing of the others. For a game that you have already, make one beside it and take the parts that you want from there.

Start the game right here:

```sh
dotnet run --project games/CommonGround/src -- hillside
```
