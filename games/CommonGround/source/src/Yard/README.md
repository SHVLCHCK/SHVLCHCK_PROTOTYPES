# The yard

A battle in turns on a map with tiles: the heroine, the beekeeper and the baker against rats, boars and a toad, on easy, normal or hard. The baker has to be safe until round 8 is over. Before each action, the ground, the squares above the heads and the text show what it will do.

It shows the libraries `Shvlchck.Battles` and `Shvlchck.BattleViews`: [the guide](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#battles-in-turns) explains them.

| File | What it does |
|---|---|
| [YardField.cs](YardField.cs) | The rules: choosing a level, and beginning a battle. This is the file to read first |
| [YardCorner.cs](YardCorner.cs) | Connects the rules to the mouse, the keys, the gamepad, the picture and the sounds |
| [YardFiles.cs](YardFiles.cs) | What is in the file with the look |
| [data/yard/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/data/yard) | The fighters with their actions, the battle with its map, and the look |

To use it in a game of your own, make one that starts from it: `dotnet run --project tools/Shvlchck.Cli -- new <Name> <folder> --like yard`. Such a game has this corner and everything that it needs, and nothing of the others. For a game that you have already, make one beside it and take the parts that you want from there.

Start the game right here:

```sh
dotnet run --project games/CommonGround/src -- yard
```
