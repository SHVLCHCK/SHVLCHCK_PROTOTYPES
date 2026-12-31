# The green

A round of six waves on easy, normal or hard: rats, boars and toads who warn before they attack, hearts to pick up, and a badger with three stages at the end. When it charges into a hole, it is stuck. In place of a round, a crowd of up to 800 rats can be chosen. It goes around walls and trees and through doors, and boars and toads have a home, notice the heroine and give up. She has two moves: a swing with her shovel and a roll.

It shows the libraries `Shvlchck.Fights`, `Shvlchck.Enemies`, `Shvlchck.FightViews` and `Shvlchck.MapViews`. The guide explains [fights and enemies](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#fights-and-enemies) and [how the map and everybody on it are drawn](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#draw-a-map-seen-from-above).

| File | What it does |
|---|---|
| [GreenField.cs](GreenField.cs) | The rules. This is the file to read first |
| [GreenPicture.cs](GreenPicture.cs) | Says in which order the engine draws the ground, everybody and the signs |
| [GreenCorner.cs](GreenCorner.cs) | Connects the rules to the keys and the sounds |
| [GreenFiles.cs](GreenFiles.cs) | What is in the data files |
| [data/green/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/data/green) | The moves, the enemies, the waves, the map and the look |

To use it in a game of your own, make one that starts from it: `dotnet run --project tools/Shvlchck.Cli -- new <Name> <folder> --like green`. Such a game has this corner and everything that it needs, and nothing of the others. For a game that you have already, make one beside it and take the parts that you want from there.

Start the game right here:

```sh
dotnet run --project games/CommonGround/src -- green
```
