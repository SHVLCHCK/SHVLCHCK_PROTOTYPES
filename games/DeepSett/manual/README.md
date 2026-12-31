<div align="center">

  <img src="../DeepSett-Cartridge.png" alt="Deep Sett" width="346">

</div>

A short role-playing game that is seen from above, about 20 minutes long. Something is digging under the village toward the Heartroot, which holds up the ground of the whole world. A woman takes her grandmother's advice and her good shovel, goes through the forest and down into a burrow, and drives off a giant honey badger. The game can be played from start to end. It has sounds, and music that follows the places and the fights.

[The plan](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#the-honey-badger-rpg) says how the game came to be.

| CONTENTS | |
|---|---|
| Set out | [Start](#start-the-game) · [Controls](#controls) · [Talking](#talking) · [Saved games](#saved-games) |
| Explore | [The areas](#the-areas) · [Fighting](#fighting) · [Items and quests](#items-and-quests) |
| Spoilers | [The two quests](#the-two-quests) · [The giant honey badger](#the-giant-honey-badger) · [The end](#the-end) |
| Change the rules | [Test area](#the-test-area) · [Fighting](#change-how-fighting-feels) · [Walking](#change-how-she-walks) · [Items and quests](#change-items-and-quests) |
| Change the world | [An area](#change-an-area) · [Conversations](#change-what-somebody-says) · [Sounds and effects](#sounds-and-effects) · [Music](#music) |
| Make the pictures | [Movements](#look-at-her-movements) · [Heroine](#how-she-is-drawn) · [World](#how-the-world-is-drawn) · [How it is made](#how-it-is-made) |

## Start the game

**To play it on Windows,** download [`DeepSett.zip`](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/download/prototypes-1/DeepSett.zip), unpack it and start `Deep Sett.exe`. It needs nothing else. [What players see on Windows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/DeepSett/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Run in any direction | Arrow keys, or W, A, S and D | Left stick or direction buttons |
| Walk | Hold Shift as well | Push the stick only a little |
| Swing the shovel | X or J | Left button |
| Roll | Space or K | Bottom or right button |
| Talk to somebody, open a chest or a gate, rest at a campfire, or dig | E | Top button |
| Open or close the inventory and the quests | I (Escape closes too) | Back button |
| Change between the inventory and the quests | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Eat what is selected in the inventory | E or Enter | Top or bottom button |
| Read on, or give the selected answer | E, Enter or Space | Top button, bottom button |
| Select an answer | Up and down arrow keys, or W and S | Left stick or direction buttons |
| Pause | Escape or P | Start button |
| Choose a line of a menu | Up and down arrow keys, W and S, or the mouse | Left stick or direction buttons |
| Do what the line says | Enter, Space or a click | Bottom button or Start button |
| Read the data files again | F5 | |
| Show the boxes and the ground that a swing hits, and hide them again | F6 | |
| Show all movements of the hero, and go back | F7 | |
| Start the area again, with all hits and all enemies | F8 | |
| Go to the start of the next area: village, forest path, old grove, hollow, burrow, badger's den, test area | F9 | |
| Go to the giant honey badger, with all of its strength | F10 | |

The game also pauses when you switch to another window. F5 to F10 are for making the game and do nothing in an exported one.

## Fighting

The hearts in the lower left corner say how many hits she can still take. After the last one she lies on the ground for a moment. Then the game goes back to [the last save](#saved-games), and she has all hits again.

- **Swing** at what is in front of her or beside her. She hits the ground around her up to one and a half tiles away, but nothing behind her and nothing behind a wall. She can walk slowly meanwhile.
- **Roll** to where you steer, or to where she looks. Nothing hurts her during most of a roll, so she can also roll through an attack. A roll starts at once, even in the middle of a swing.
- **A press that comes a little too early still counts.** So you can press the next swing before the last one is over.
- **After a hit she blinks,** and nothing hurts her until she stops.

No enemy hurts her just by touching her. Each one shows a yellow sign first, and no longer turns shortly before it attacks. So step aside late, not early.

| Enemy | What it does | What helps |
|---|---|---|
| Rat, gray | Comes close, crouches and leaps at her. Two swings beat it | Hit it while it crouches. That stops the leap |
| Boar, brown | Paws the ground and runs straight ahead from far away. Hits do not stop it. Four swings beat it | Step aside or roll. When it runs into a wall, water or a tree, it is dazed for a while |
| Toad, blue | Keeps away, swells up and spits, also over water. Two swings beat it | Sweep the spit away with the shovel, or roll through it. Then run at the toad |

At most two of them attack at the same time. They find their way around walls, and give up when she is far away. When all are beaten, the game says so. Whoever is beaten stays beaten, also when she comes back later.

## The giant honey badger

It waits at the bottom of the burrow, and the fight begins when she walks into its chamber. The passage behind her is too narrow for it, so she can catch her breath there, or walk back to rest at a campfire. The fight then begins anew. For making the game, F10 goes straight to the chamber, with all of the badger's strength.

**Its skin is too thick for the shovel.** Every blow bounces off while it is on its feet. It can only be hurt while it is stuck, and three white dots above it show that:

1. **Dig a hole** in one of the five patches of soft ground, with E or the top button of a gamepad. She can dig during the whole fight.
2. **Stand behind the hole,** so that it is between her and the badger.
3. **Wait for the yellow sign.** The badger aims at her, and stops aiming shortly before it runs. Step aside or roll when it comes.
4. **Hit it** while it is stuck.
5. **Run away from it** when the yellow sign shows again. It bursts out and hurts everybody close to it.

The hole is gone then, but she can dig there again. Soft ground without a hole holds the badger too, but less than half as long, which is enough for one or two blows. A charge must be at least one and a half tiles long before anything catches it.

| What it does | What warns of it | What helps |
|---|---|---|
| Charges in a straight line | It bares its teeth and paws the ground, with a yellow sign | Step aside late, or roll |
| Digs in, follows her below the ground and bursts up | A moving mound. It stops and shakes, with a yellow sign | Run away from the mound. It is slower than she is |
| Bursts out of the hole | It heaves itself up, with a yellow sign | Stop hitting and run |
| Leaves a stink cloud where it digs in, only in the last stage | The cloud is thin for a second and hurts only when it is dense | Stay out of it. It is gone after about seven seconds, and there are never more than three |

The bar at the lower edge has one part for each of the three stages. In each stage the badger is a little faster and warns a little shorter, and always attacks in the same order. After the last blow it gives up, digs in and is gone for good, and the game saves. When she is beaten, the fight begins again from the first stage.

**The fight can always be won.** No soft ground is ever used up, clouds go away, and every stage has a charge.

### Change the fight

Everything is in [`badger.json`](../source/src/data/badger.json). Save the file, press F5, and then F10. These values change how hard it is the most:

| Value | What it changes | Now |
|---|---|---|
| `secondsStuckInHole` in each stage | How many blows she can land each time. The most important one | 3, 2.8 and 2.6 |
| `hits` in each stage | How many blows end the stage, so how long the fight is | 8, 10 and 12 |
| `secondsOfChargeWarning` in each stage | How much time there is to get behind the hole | 1.1, 0.95 and 0.8 |
| `charge.secondsWithoutAiming` | How early it stops aiming. More makes stepping aside easier | 0.35 |
| `stuck.secondsToBreakFree` | How much time there is to run away from it | 1.1 |
| `stuck.holeCatchesWithinTiles` | How exactly it must run over the hole. More is easier | 1.1 |
| `secondsBetweenAttacks` in each stage | How much time there is to dig | 1.8, 1.5 and 1.3 |

How many hits she can take is `mostHits` in [`fight.json`](../source/src/data/fight.json). The signs, the bar and the words are in [`look.json`](../source/src/data/look.json), and the den is [`badger-den.json`](../source/src/data/areas/badger-den.json). The badger fights on the largest rectangle of free tiles around its mark `badger`, which must have at least 14 x 8 tiles and 6 tiles of soft ground. The game says before it starts when a value would make the fight impossible to win.

## Talking

Go close to a villager and press E, or the top button of a gamepad. She turns to them, and a box shows what they say.

- **The words appear one after the other.** Press the button to see all of them at once, and again to read on.
- **A yellow triangle** says that the button leads on. A long text then scrolls, and its last lines stay full.
- **Answers** show when the whole text is there. Select one and press the button. For a quarter of a second none can be given, so that nobody chooses one by accident.
- **Villagers remember** what was said and say something else the next time. Some also know whom she talked to, or where she has been.

Enemies stand still while she talks. She cannot talk while one is after her. Beside a villager and a campfire at once, she talks. What was said is saved the next time that the game saves, and not at once.

**The honeyguide,** a small brown bird with a yellow throat, sits in most areas. When she comes near, it flies up and circles. Stand by it and press E, and it shows what to do next, in words. It cannot speak, so the box tells what it does.

## Items and quests

She finds things in three ways. Press E, or the top button of a gamepad, when the game says that you can:

- **Talk.** Somebody can give her something, or take it from her.
- **Open** a chest. A gate only opens when she has its key.
- **Dig** where the ground is soft, orange-brown clods, or where a heap of earth is in the way. She digs in front of her, and otherwise below her feet. A roll or a hit stops her before the hole is there.

She cannot do any of this while an enemy is after her. Beside a villager, a chest and a campfire at once, she talks first, then opens, then rests.

| Item | What it does |
|---|---|
| Keys and quest things, such as a bucket | Open a gate, or are wanted by somebody |
| Honey cake | Eaten in the inventory, gives three hits back. It is not wasted when she has all of them |
| Golden comb and amber comb | While she carries one, she can take one more hit |

**The inventory** opens with I, or the back button of a gamepad, and everything stands still while it is open. A long list scrolls. Its second page shows the main quest and the side quest, each with the next thing to do. A quest does not mind in which order you do things.

**Whatever she found since the last save is lost** when you quit or she is beaten, and can be found again in the same place. So nothing is ever gone for good. Rest at a campfire to keep it.

### The two quests

The quest page in the inventory always says what comes next. Here is the whole way, so **stop reading** if you want to find it yourself.

**The Heartroot,** the main quest:

1. Talk to the grandmother, who stands left of the path, near the campfire.
2. Talk to the smith, who stands left of the house with the blue roof. You get the key to the forest gate.
3. Open the gate at the right end of the village, dig through the heap of earth behind it, and follow the path out.
4. In the forest, follow the path north to the old grove.
5. Dig between the roots of the oldest tree, in the upper left of the grove. There is an old key.
6. Open the gate in the ring of stones, in the upper right, and go down the hole.
7. In the burrow, find the side room in the lower right. A boar guards a chest with the bone key.
8. Open the root door with it, and go on to the badger's chamber. There is a campfire shortly before it.
9. Drive the badger off, and go home to tell the grandmother.

**Grandmother's comb,** the side quest, begins when she tells the story. South of the forest path, a heap of earth lies in a narrow way between the trees. Behind it is a hollow with rats. The comb is buried behind another heap at the bottom of the hollow. Bring it to the grandmother.

**Also to find:** honey cakes in the village (buried in the child's garden and at the bottom right, and in a chest), in chests and one more buried in the forest and the burrow, and a second comb in the burrow, behind a heap of earth that looks like part of the wall.

## The end

When she has told the grandmother that the badger is gone, a screen says that the story is over. "Go on playing" goes back to the village, and "Title screen" leaves. Nothing can be chosen for a moment, so that a press that was meant for the conversation does not skip it. The screen shows only once.

## Sounds and effects

She can be heard when she steps, swings, rolls, digs, gets hurt, opens something, gets an item, eats and rests, and so can the enemies, the badger, the menus and the voices of those who talk. Running and rolling raise dust, digging throws earth, and hits throw sparks. "Sounds" on the title screen and in the pause menu sets how loud they are.

- [`sounds/sounds.json`](../source/src/data/sounds/sounds.json) says which file plays when, how loud, and how high each villager's voice is.
- A sound is described in a file in [`src/sounds`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/DeepSett/src/sounds). After a change, make the WAV files again with `dotnet run --project tools/Shvlchck.Cli -- sounds games/prototypes/DeepSett`.
- [`effects.json`](../source/src/data/effects.json) says how the dust, earth and sparks fly.

F5 reads all of these again while the game runs.

## Music

The village, the forest and the burrow have a song each. When she goes from one to another, the old song fades into the new one within two seconds. A song goes on from its place when she comes back. The areas of one place share its song, so the forest path, the old grove and the hollow sound as one.

| When | State of the song |
|---|---|
| Nothing special, in conversations and on the title screen | `exploration` |
| An enemy is after her | `combat` |
| The giant honey badger fights | `boss` |

A new state begins with the next bar. When a fight is over, the music waits three more seconds before it gets calm. Short tunes play over the song when she is hurt, gets an item, rests, finishes a quest or is beaten, and when the badger appears and gives up. When several things happen at once, only the most important one has its tune.

"Music" on the title screen and in the pause menu sets how loud it is. It starts at 60, in [`settings.json`](../source/src/data/settings.json). The music never changes the game.

**To change what plays,** edit [`music.json`](../source/src/data/music.json) and press F5, which starts the song anew:

| Value | Now | What changes |
|---|---|---|
| `places` | | Which song each place has |
| `fadeSeconds` | 2 | How long one song fades into another. 0 is at once |
| `volume` | 0.8 | How loud the music is while she plays. If it covers the sounds, try 0.6 |
| `menuVolume` | 0.5 | How loud it is behind the title, the pause and the inventory |
| `lastsOnSeconds` | 3 | How long nobody must be after her before the music gets calm again |
| `moods` | | Which state of the songs means calm, a fight and the badger, with the most important first. Every song must have all three |
| `tunes` | | Which short tune plays for what, with the most important first |
| `stingers` | | Which short tune plays for what. Take a line out for no tune |

**To change a song,** use the [Soundtrack Editor](https://github.com/SHVLCHCK/SHVLCHCK_SNDTRKEDTR). Open a copy of a file in [`songs`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/DeepSett/src/data/songs) whose name ends in `.SHVLCHCK_SNDTRK_project`, save it, and copy it back over the old one. To only listen to a song, make a WAV file of it:

```sh
dotnet run --project tools/Shvlchck.Cli -- song games/prototypes/DeepSett/src/data/songs/forest.song
```

## Saved games

The game saves by itself, in one of three slots:

- when a new game begins,
- when she comes into another area,
- when she rests at a campfire,
- when the giant honey badger gives up,
- when the story ends.

**To rest,** go close to a campfire and press E, or the top button of a gamepad. She gets all hits back. She cannot rest while an enemy is after her.

**What is saved:** where she is and where she looks, how many hits she has left, whom she has beaten, what she carries, what she has dug and opened, what was said and in which areas she has been.

**When you quit or go to the title screen,** everything since the last save is lost. The same happens when she is beaten, but then she gets all hits back.

**On the title screen,** the first line continues the game that was saved last. "Saved games" shows all three slots. An empty one begins a new game at once. A used one asks first whether to continue it or to begin a new game in its place.

A damaged file never stops the game. Its slot says "Damaged", and the other slots still work. When you begin a new game there, the damaged file is kept beside the new one with `.unreadable` at the end of its name. When a game cannot be saved, for example because the disk is full, the game says so and goes on.

The files are `slot-1.json` to `slot-3.json` in `%APPDATA%\Shovelchick\deep-sett\saves` on Windows and in `~/Library/Application Support/Shovelchick/deep-sett/saves` on a Mac.

## The areas

The game begins in the village. Each area leads to the next, and the same ways lead back. The picture gets dark for a moment, and then she is in the next area. Each area but the hollow has a campfire. F9 also goes to the next area.

| Area | What to see there | How to get there |
|---|---|---|
| Village | Houses, a well, beehives, fences, a pond and two gardens. The grandmother, the smith, the baker, a beekeeper and a child turn to her when she comes near, and she can [talk](#talking) to them. No enemies | The game begins here |
| Forest path | A long path through the trees, with a few rats and a boar in open glades | Through the gate at the right end of the village |
| Hollow | A small place among the trees, with rats. Only the side quest leads there | South of the forest path |
| Old grove | A pond with a toad, the oldest tree and a ring of old stones | North of the forest path |
| Burrow | Dark earth, pillars, roots, bones and glowing mushrooms, with enemies in every cave | Down the hole in the ring of stones |
| Badger's den | One large chamber with five patches of soft ground, where [the giant honey badger](#the-giant-honey-badger) waits | At the far end of the burrow |
| Test area | The first area, for trying out how she walks and fights | Only F9 |

| Thing | What it does |
|---|---|
| Walls, houses, trees and all other tall things | They stop her. She can walk behind them, and they cover her |
| Paths, flowers, mushrooms, ferns and bones | Nothing. She walks over them |
| Water | Stops her |
| Soft ground, orange-brown clods that look the same everywhere | She can dig there. A hole stays |
| Heaps of earth | Stop her until she digs them away |
| Chests and gates | Stop her. An opened gate can be walked through |

## The test area

Press F9 six times to get there. She starts below a ruin, away from all enemies. Two rats live in the ruin, one at the lower left and one between the posts. The boars are at the trees, right of the start and at the bottom right, and the toads at the pond. These places are worth a try:

- **The door of the ruin,** exactly one tile wide. Walk at it a little to the left or right of its middle, and she slips in.
- **The stairs of walls** on the right. Hold two arrow keys and slide along them.
- **The narrow way** at the bottom, with a bend.
- **The posts** at the bottom left. Walk between them in zigzag.
- **The trees** on the left. Walk behind one and in front of it.

## Change how fighting feels

The numbers are in two files, in tiles and seconds. Change one while the game runs, save the file and press F5. The fight then begins anew, with all enemies, where she stands. F6 shows the ground that a swing hits, and the boxes of everybody: hers is yellow, or light blue while nothing can hurt her, and an enemy's is red while it hurts.

These change the most, all in [`fight.json`](../source/src/data/fight.json):

| Value | What it changes | Now | Try |
|---|---|---|---|
| `swing.secondsBeforeHit` | How long after the press the blade hits. More feels heavier | 0.05 | 0 to 0.12 |
| `swing.secondsAfterHit` | How long until she can do something else. Less makes swings follow each other faster | 0.1 | 0 to 0.25 |
| `swing.tilesOfReach` | How far the shovel hits. The picture of the blade stays the same | 1.5 | 1.2 to 2 |
| `swing.speedShare` | How much of her speed is left during a swing. 0 makes her stand | 0.35 | 0 to 1 |
| `roll.tiles` and `roll.seconds` | How far and how fast she rolls | 2.8 and 0.38 | 2 to 4, and 0.3 to 0.5 |
| `roll.secondsSafe` | For how long nothing hurts during a roll. Less needs better timing | 0.3 | 0.15 to 0.38 |
| `secondsOfImpact` | For how long everything stands still when a blow lands. More feels stronger | 0.05 | 0 to 0.1 |
| `secondsRemembered` | How much too early a press may come | 0.2 | 0.05 to 0.3 |
| `hurt.secondsSafe` | How long she blinks after a hit | 1.2 | 0.6 to 2 |
| `mostHits` | How many hits she can take | 5 | 3 to 8 |

And these are in [`enemies.json`](../source/src/data/enemies.json), for each kind of enemy:

| Value | What it changes |
|---|---|
| `attack.secondsOfWarning` | How much time you have to answer. The most important one for being fair |
| `attack.secondsWithoutAiming` | How long before the attack it no longer turns. More makes stepping aside easier |
| `attack.secondsUntilNext` | How long it waits between two attacks |
| `attack.startsWithinTiles` | From how far away it attacks |
| `hurt.stopsAttack` | Whether a hit stops its attack. Only boars ignore hits |
| `mostHits` | How many swings it takes |
| `mostAttackersAtOnce` | How many may attack at the same time. This one counts for all kinds together |
| `tilesOfLeap`, `tilesPerSecondOfCharge`, `tilesPerSecondOfSpit` | How far a rat leaps, how fast a boar runs and how fast spit flies |

Your editor explains the other values while you type. The signs, shadows and hearts are in [`look.json`](../source/src/data/look.json).

## Change how she walks

The numbers are in [`src/data/walk.json`](../source/src/data/walk.json). Change one while the game runs, save the file, and press F5 in the game. She stays where she is, and the enemies begin anew. When there is a mistake in a file, the game shows it and goes on with the old numbers.

| Value | What it changes | Try |
|---|---|---|
| `tilesPerSecond` | How fast she runs | 4 to 7 |
| `slowShare` | How much of that speed is left while you hold Shift | 0.3 to 0.5 |
| `secondsToFullSpeed` | How long she takes to get going. More feels heavier | 0.05 to 0.2 |
| `secondsToStop` | How long she takes to stop. More feels like sliding | 0.03 to 0.15 |
| `secondsToTurn` | How long she takes to stop when you steer the other way | 0.03 to 0.1 |
| `cornerHelp.tilesAside` | How far she goes aside by herself to get around a corner. 0 turns it off | 0 to 0.5 |
| `cornerHelp.mostLean` | How far a stick may lean to the side and still get this help | 0.1 to 0.5 |
| `leanToTurn` | How clearly a stick must point to another side before she looks there | 1 to 1.5 |
| `box` | The size of the box at her feet, in tiles | F6 shows it |

When there is no room for the new box where she stands, she goes back to the start.

The camera is in [`camera.json`](../source/src/data/camera.json). `secondsBehind` and `secondsBehindInHeight` say how long it takes to catch up with her. Shadows, signs, hearts and texts are in [`look.json`](../source/src/data/look.json).

[`hero.json`](../source/src/data/hero.json) says which movement shows. `runsFrom` and `walksBelow` are the speeds at which she changes between walking and running, and `secondsToTurnAround` is how long the picture takes to turn. None of it changes where she goes. Her steps follow the way over the ground, so her feet stay in place at every speed.

## Look at her movements

Press F7. The large picture shows one movement from one side, and the four small ones show the same moment from all four sides in the size of the game.

| Key | What it does |
|---|---|
| Left and right arrow | Another movement |
| Up and down arrow | Turn her. Walking, running, starting, stopping and turning are drawn from 16 sides, and the rest from 4 |
| Comma and period | Stop, and go picture by picture |
| Space | Stop, and go on |
| Tab | Another speed: usual, 4 times slower or 12 times slower |
| F5 | Read the pictures again |
| F7 | Back to the game |

The marks on the ground move back below her as she goes, so you can see that no foot slides.

## Change items and quests

- [`items.json`](../source/src/data/items.json) has every item. Its `kind` is `key`, `quest`, `food` (with `heals`) or `comb`. `gifts` says which fact of a conversation gives an item, and `taken` which one takes it away.
- [`quests.json`](../source/src/data/quests.json) has the main and the side quest. Each step is done when its facts are set. The page shows the first step that is not done.
- **An area says where things are.** Give a character of the legend a `mark` with a name of your own, put it on one tile, and name it in `chests`, `doors` or `buried` with the item. The legend's `shape` is `solid` for a chest or a gate, and `empty` for buried things. A heap of earth has the mark `earth-heap`.
- [`finding.json`](../source/src/data/finding.json) says how near she must be to open something and how long digging takes, and [`inventory.json`](../source/src/data/inventory.json) how the screen looks and what it says.

The game checks all of this before it starts, and says the file, line and column of a mistake: an item that nobody can get, a fact that nothing sets, or words that do not fit.

## Change an area

How long the picture takes to get dark and light again is in [`travel.json`](../source/src/data/travel.json), and so is how close to a campfire she must be.

Each file in [`areas`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/DeepSett/src/data/areas) is a drawing made of text, with one character for each tile. Its legend says what each character means. F5 reads it again too.

- **`place`** is `village`, `forest` or `burrow`, and decides how the ground, paths, water and walls look. Their edges fit by themselves.
- **Enemies** are `r` for a rat, `b` for a boar and `t` for a toad in the forest. You can put them on any free tile.
- **A house covers several tiles.** Its character, such as `H`, is at the lower left, and an `x` is on all the others. When they do not fit, the game says what is wrong.
- **An exit** has a name and says where it leads. Give the same name as `mark` to a character of the legend, and put that character on one or more tiles. In the village:

  ```json
  "exits": { "to-forest": { "leadsTo": "areas/forest-path.json", "place": "from-village" } }
  ```

- **A place** is where she arrives, on exactly one tile, with the side to which she looks: `"places": { "from-village": { "facing": "left" } }`. It cannot be an exit. The tile with the mark `start` is a place too.
- **When an exit leads nowhere,** the game does not start and says in which file, line and column. F5 says it too.
- **A campfire** is `F`.
- **The honeyguide** is a tile with the mark `honeyguide`. `honeyguideSays` names the conversation file with what it tells there.
- **A new area** is a new file, listed in [`areas.json`](../source/src/data/areas.json). The game begins in the first one of that list.

## Change what somebody says

Each villager has a file in [`conversations`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/DeepSett/src/data/conversations), and the honeyguide has one for each area where it can be asked. This is the one of the smith:

```json
{
  "$schema": "../../../../../schemas/conversation.schema.json",
  "formatVersion": 1,
  "beginnings": [
    { "needs": ["badger-driven-off"], "goTo": "after" },
    { "needs": ["smith-gave-the-key"], "goTo": "again" },
    { "needs": ["heard-the-story"], "goTo": "key" },
    { "needs": ["met-the-smith"], "goTo": "still" },
    { "goTo": "hello" }
  ],
  "parts": {
    "hello": {
      "sets": ["met-the-smith"],
      "lines": [
        { "who": "Smith", "says": "Morning. Busy, I'm afraid. If grandmother sends you, that's another matter." }
      ],
      "goTo": "end"
    },
    "still": {
      "lines": [
        { "who": "Smith", "says": "Go and see grandmother first. She is by the fire." }
      ],
      "goTo": "end"
    },
    "key": {
      "sets": ["met-the-smith", "smith-gave-the-key"],
      "lines": [
        { "who": "Smith", "says": "Grandmother sent you, didn't she? Take the key to the forest gate." },
        { "who": "Smith", "says": "Swing the shovel with X. When something rushes you, roll with Space." },
        { "who": "Smith", "says": "When you see the yellow sign, step aside. Now open that gate." }
      ],
      "goTo": "end"
    },
    "again": {
      "lines": [
        { "who": "Smith", "says": "Hold the shovel firm. And dig where the ground is soft and orange." }
      ],
      "goTo": "end"
    },
    "after": {
      "lines": [
        { "who": "Smith", "says": "The iron held. I told you it was good iron." }
      ],
      "goTo": "end"
    }
  }
}
```

**To change a line,** change the words after `says`, save the file and press F5 in the game. F5 also begins the area again where she stands, and what was said stays remembered. Begin a new game to hear the first words again.

- **`beginnings`** says where the conversation begins. The first one whose facts are right counts. The last one asks for nothing.
- **`parts`** have names of your own, with lowercase letters, digits and hyphens. After the last line, `goTo` names the next part, or `end` to stop talking.
- **For answers,** write `choices` in place of `goTo`: one to three, such as `{ "text": "I have to go.", "goTo": "end" }`. At least one must always be possible.
- **A fact** is a name that the game remembers. `sets` in a part sets it. `needs` in a beginning or an answer asks for it, and `unless` closes the way once it is set. The game itself sets `visited-village`, `visited-forest-path` and so on, for each area where she has been, `found-` with the name of an item when she first gets it, and `badger-driven-off`.
- **When something is wrong,** the game says in which file, line and column: an answer that leads nowhere, a part that nobody ever hears, a conversation that never ends, a fact that nothing sets, or a letter that the font cannot draw. It only has the letters, digits and signs of an English keyboard.

Who says what, how close she must be, how the box looks and how fast the words appear is in [`talk.json`](../source/src/data/talk.json). `lettersPerSecond` is 45 now. Try 25 to 80.

## How she is drawn

Nobody drew her pictures one by one. She is a puppet with round parts, described in text files in [`games/prototypes/DeepSett/art/hero`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/DeepSett/art/hero), and a program draws every picture from every side:

| File | What is in it |
|---|---|
| `colors.json` | The colors of her hair, skin, shirt and so on |
| `puppet.json` | The sizes and shapes of her parts, how her ponytail and the shovel swing, and the sizes of the pictures |
| `motions/*.json` | One movement each, as a few key poses. The program works out everything between them |

After a change, run this in the folder of the repository. It takes about 25 seconds. Then press F5 in the game:

```sh
dotnet run --project games/prototypes/DeepSett/art -- games/prototypes/DeepSett
```

**Change a color.** In [`colors.json`](../source/art/hero/colors.json), every material has three colors for light and shadow, and one for the line between two parts. For a green shirt, change the four colors of `shirt`.

**Change a pose.** In [`motions/run.json`](../source/art/hero/motions/run.json), `lean` is 13 degrees. With 22 she leans much farther forward while she runs. Each key pose names only what changes: `hips`, `rightFoot`, `leftArm`, `shovel` and so on. `x` is forward, `y` is up and `side` is to her right, in pixels, and angles are in degrees. Your editor explains every value while you type, because the files name their schemas.

**A step toward the viewer** looks longer than one to the side. `keysFromFront` has other key poses for the legs, which count when she is seen from the front or from behind.

The pictures in `src/data/art` and the files in `src/data/animations` are made by the program, so a change in them is lost the next time. A test fails when they do not match the text files.

## How the world is drawn

The same program draws everything else from these text files:

| File | What is in it |
|---|---|
| [`art/world/colors.json`](../source/art/world/colors.json) | The colors of the ground, walls, water, houses and plants |
| [`art/world/grounds.json`](../source/art/world/grounds.json) | The patterns of the ground, how uneven their edges are, and which ones belong to which place |
| [`art/world/things.json`](../source/art/world/things.json) | Houses, trees and all other things, each made of layers |
| [`art/figures/colors.json`](../source/art/Figures/colors.json) | The colors of the animals and the villagers |
| `art/figures/rat.json` and the others | One animal or villager each: its parts and all its movements. The badger, its mound and its cloud are there too |

Run the program after a change, as above, and press F5.

**Change a color.** `looseEarth` in the colors of the world is the soft ground, and `meadow` the grass of the village. A test fails when soft ground gets too similar to other ground, or when the hero or an enemy does not stand out anymore.

**Change a thing.** In `things.json`, 0, 0 is the middle of its lower edge, `x` goes to the right and `y` up, in pixels. `tilesWide` and `tilesDeep` say how many tiles it covers.

**Not perfect yet:** an enemy that steps back shows its usual walk, slanted paths and ponds have steps, and all trees of a kind look the same.

## How it is made

| Folder | What is in it |
|---|---|
| `src/Items` | What she carries, the inventory, the quest page and their checks |
| `src/Playback` | What is heard, and where dust flies. It only watches what happens |
| `src/Playthrough.cs` | One game from beginning to end: what of this game is saved and how it goes on |
| `src/Fighting` | The rules of a fight. They know nothing about keys and pictures, and list what happened in each step |
| `src/Animating` | Which picture of her, the enemies, the villagers and the bird shows. It only watches what they do |
| `src/Drawing` | The order in which things are drawn, and how the ground is put together |
| `src/Files` | What the data files may contain |
| `art` | The program that draws everything, also the icon, and its text files |

Walking, going between areas, saved games, conversations and the scrolling list are in libraries of the engine, so any game can use them. [Games seen from above](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#games-seen-from-above) in the guide shows how.

Things are drawn from the top of the screen to the bottom, sorted by the lower edge of their box on the ground. So whoever stands lower covers what is behind.

The design document has the reasons for [how she walks](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-35-settled), [how she is drawn](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-36-settled), [how she fights](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-37-settled), [how the world is drawn](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-38-settled), [how the game is saved](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-39-settled), [how conversations work](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-40-settled), [how items and quests work](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-41-settled), [how the badger fights](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-42-settled), [how the adventure is put together](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-43-settled), [how it sounds](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-44-settled), [how the music follows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-45-settled) and [what moved into the engine](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#what-step-46-settled).
