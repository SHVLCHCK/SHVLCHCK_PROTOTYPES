# The cellar

A small cellar in 3D, lit by a lamp. Its rooms are put together anew each time. In them lie yellow blocks, a larger lamp and quick boots. Everything goes into a bag with four squares, and three yellow blocks belong in the chest of the last room.

It shows the libraries `Shvlchck.LevelPlans`, `Shvlchck.MapRooms`, `Shvlchck.JointedFigures`, `Shvlchck.Inventory`, `Shvlchck.InventoryViews` and `Shvlchck.Numbers`. [The guide](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#things-in-a-bag-and-a-chest) explains them.

**All pictures and sounds here are placeholders**, plain blocks and beeps whose files begin with `placeholder_`. A game replaces them with its own.

| File | What it does |
|---|---|
| [CellarField.cs](CellarField.cs) | The rules: the rooms, what lies in them, the bag and what worn things change. This is the file to read first |
| [CellarPicture.cs](CellarPicture.cs) | Draws the room, the player and the things in 3D |
| [CellarCorner.cs](CellarCorner.cs) | Connects the rules to the player, the picture, the page with the bag and the sounds |
| [CellarFiles.cs](CellarFiles.cs) | What is in the files with the rules and the look |
| [data/cellar/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/data/cellar) | The rooms, the things, the page with the bag, the models, the movements and the look |
| [figures/cellar/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/figures/cellar) | The blocks of the player. The command [`figures`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Command-Line.md#figures) draws them |
| [sounds/cellar/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/sounds/cellar) | The sounds. The command [`sounds`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Command-Line.md#sounds) makes them |

To use it in a game of your own, make one that starts from it: `dotnet run --project tools/Shvlchck.Cli -- new <Name> <folder> --like cellar`. Such a game has this corner and everything that it needs, and nothing of the others. For a game that you have already, make one beside it and take the parts that you want from there.

Start the game right here:

```sh
dotnet run --project games/CommonGround/src -- cellar
```
