# How fair are the battles?

The battles of Turned Earth have no chance in them, so the numbers in the data files decide who wins. A small program in `games/prototypes/TurnedEarth/balance` lets the computer play thousands of battles against itself, without a window, and says whether the results are as they should be. The game does not need this program, and players do not get it. The part that counts and compares is [a tool for every game](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#measure-whether-a-game-is-fair).

## Make the report

Run this in the folder of the repository:

```sh
dotnet run --project games/prototypes/TurnedEarth/balance
```

It plays 100 battles for each question, first says how long that will take, and saves the report as `artifacts/balance/report.md`. On a computer with 16 logical cores it takes about three minutes. It leaves 4 cores free and lets other programs go first.

Every battle is also a line in `artifacts/balance/battles.csv`, which a spreadsheet can open.

Play more battles for a surer answer, or only some of them for a quicker one:

```sh
dotnet run --project games/prototypes/TurnedEarth/balance -- --battles 1000
dotnet run --project games/prototypes/TurnedEarth/balance -- --battles 200 --only orchard
dotnet run --project games/prototypes/TurnedEarth/balance -- --only orchard-careful,orchard-beginner
```

| Option | What it does |
|---|---|
| `--battles 1000` | Plays 1,000 battles for each question. That takes about half an hour, and a result is then right to about 3 of 100 |
| `--only orchard` | Plays only one battle, or only some contests. `list` shows all their names |
| `--cores 4` | Plays this many battles at the same time |
| `--data my-copy` | Uses a copy of `games/prototypes/TurnedEarth/src/data`, to try something without changing the game |
| `--output my-folder` | Saves somewhere else than in `artifacts/balance` |

## Watch a battle

Each battle has a name and a number, such as `orchard-careful 12`. The same number always gives the same battle, on every computer and with any number of cores, until the numbers, the maps or the rules change.

```sh
dotnet run --project games/prototypes/TurnedEarth/balance -- watch orchard-careful 12
```

This opens the game and shows the battle as the villagers see it. Hold the left button or Enter to make it faster. **Skip** shows how the turn ends, and F5 begins again.

```sh
dotnet run --project games/prototypes/TurnedEarth/balance -- save orchard-careful 12
dotnet run --project games/prototypes/TurnedEarth/balance -- watch artifacts/balance/orchard-careful-12.json
dotnet run --project games/prototypes/TurnedEarth/balance -- pictures orchard-careful 12
```

`save` keeps everything that both sides did. So the battle can still be watched after the computer has learned to play differently, but not after the rules, the map or the people have changed. `pictures` saves a picture after every turn.

## Who plays

| Player | How it plays |
|---|---|
| Careful | Plans as the raiders do on normal, and thinks about their answer |
| Beginner | Plans as the raiders do on easy, and does what helps most right now |
| Random | Does anything that is allowed |
| Only runs | Goes away from everybody and never strikes |
| Never digs | Careful, but the heroine has no shovel to dig with |
| Hides behind heaps | Three times as careful, stays together and goes to nobody |
| Sends only the heroine | The others stay on their tile, but defend themselves |

None of them knows more than a person would. They get what their side sees and remembers, and a test changes hidden things to prove it. Everybody begins up to two steps away from their tile on the map, so that no two battles are the same.

The questions below are about two maps. On the **orchard**, three villagers have 15 rounds to drive off the raiders. On the **mirrored map**, both sides have the same people, and everything is in the same place after half a turn. It shows whether the rules themselves are fair.

## The targets

They are in `games/prototypes/TurnedEarth/balance/data/fairness.json`. Change them only when the game should be something else, and never to meet them.

The last quick check, on 2026-12-27, with 100 battles for each question. The numbers are victories of 100, unless the question says something else:

| Map | Question | Target | Result |
|---|---|---|---|
| Mirrored | Whoever begins wins | 45 to 55 | 49 |
| Mirrored | Without the baker's cakes, the slowing sting, the whistle or the push, careful wins | fewer than 50 | 33, 28, 20 and 33 |
| Mirrored | Without digging, careful wins | fewer than 50 | 47, close |
| Orchard | Careful wins on normal | 75 to 90 | 82 |
| Orchard | Careful wins on hard | at least 35 | 76 |
| Orchard | Beginner wins on easy | at least 75 | 82 |
| Orchard | Beginner wins on normal | 20 to 45 | 41 |
| Orchard | Random wins on normal | at most 2 | 0 |
| Orchard | Without digging, careful wins fewer by | at least 20 | 55 |
| Orchard | Without the push, or the slowing sting, careful wins fewer by | more than 0 | 10 and 27 |
| Orchard | Tricks, for 100 battles that careful wins: only runs, never digs, hides, sends only the heroine | at most 50 | 0, 33, 34 and 0 |
| Orchard | Won battles that take 8 to 14 rounds | at least 50 | 71 |
| Both | Without an end, against the rules, different when played again | 0 | 0 |

Turned Earth is a test for the engine, so it does not have to be balanced any better. With 100 battles a result can be wrong by about 10 of 100.

"Sure to be between" means: if all possible battles were played, the result would be between these two numbers in 95 of 100 such measurements. "Close" means that more battles could still change the answer.

## The three battles

The table above was measured with the test maps `test-mirror.json` and `test-orchard.json`. `fairness.json` now measures the orchard, the mill and the burrow of the game. They got one quick look on 2026-12-27, 50 battles each on normal with the careful player, and no more balancing:

| Battle | Careful won, of 100 | Rounds on average |
|---|---|---|
| Orchard | 82 | 8.2 in a won battle |
| Mill | 94 | 9.8 in a won battle |
| Burrow | 82 | 13.6 in a won battle |

The first look at the mill gave 100, so two more raiders were added there, and it was looked at once more.

```sh
dotnet run --project games/prototypes/TurnedEarth/balance -- --only orchard-careful,mill-careful,burrow-careful --battles 50
```

## The badger

The battle against [the giant honey badger](../../manual/README.md#the-giant-honey-badger), the burrow, has only four questions: whether it can be beaten, whether it gets stuck, whether digging is needed, and whether every battle ends.

```sh
dotnet run --project games/prototypes/TurnedEarth/balance -- --only burrow --battles 50
```

## Change something

1. Copy `games/prototypes/TurnedEarth/src/data` and change one number in the copy.
2. Measure it with `--data`, `--only` and `--battles 200`. This takes about a minute.
3. Change the real file only when the result is better than chance. With 200 battles, a result can be wrong by 7 of 100, and with 1,000 by 3.
4. Make the whole report at the end, because one number often changes something else.
