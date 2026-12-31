# The lane

The lane of the village, seen from above, with the baker, the beekeeper, a chest by the well and the gate of the garden. One quest leads through the green, the hillside and the yard: the ways at the ends of the lane lead there, and a win brings the heroine back. What happened, what she carries and where she stands are in one saved game.

It shows the libraries `Shvlchck.Finds`, `Shvlchck.Quests`, `Shvlchck.Conversations`, `Shvlchck.SavedGames`, `Shvlchck.StoryMaps` and `Shvlchck.MapViews`: [the guide](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#quests-doors-keys-and-chests) explains them.

| File | What it does |
|---|---|
| [LaneField.cs](LaneField.cs) | The rules: walking, talking, opening, and keeping the story. This is the file to read first |
| [LanePicture.cs](LanePicture.cs) | Says in which order the engine draws the lane and everybody in it |
| [LaneCorner.cs](LaneCorner.cs) | Connects the rules to the keys, the gamepad, the words on the screen and the sounds |
| [LaneFiles.cs](LaneFiles.cs) | What is in the files of the lane |
| [data/lane/](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/CommonGround/src/data/lane) | The map (`lane.json`), the look and the words (`look.json`), the chest, the gate and the things (`finds.json`), the quest (`quests.json`) and what the two say |

Before it begins, `LaneField` walks through the story in thought, with `StoryCheck` of the engine. A key behind its own gate, a fact that nothing sets or a step that can never be done stops the game at the start, with the file and the line.

The corners know nothing of the lane. What the frame learns from them becomes a fact: `won-green`, `won-hillside` and `won-yard`, in [Story.cs](../Shared/Story.cs). A corner of your own that shall be a step of a quest needs nothing but its `IsWon`.

To use it in a game of your own, make one that starts from it: `dotnet run --project tools/Shvlchck.Cli -- new <Name> <folder> --like lane`. Such a game has all four corners, because the quest leads through them. For a game that you have already, make one beside it and take the parts that you want from there.

Start the game right here:

```sh
dotnet run --project games/CommonGround/src -- lane
```
