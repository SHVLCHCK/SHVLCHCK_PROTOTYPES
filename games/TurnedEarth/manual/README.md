<div align="center">

  <img src="../TurnedEarth-Cartridge.png" alt="Turned Earth" width="346">

</div>

A small turn-based strategy game. It has a story in [three battles](#the-three-battles), in which you lead the villagers against the raiders of the computer. The last one is against [the giant honey badger](#the-giant-honey-badger). [The music](#the-music) follows the battle. [The plan](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#the-strategy-game) says how the game came to be.

| CONTENTS | |
|---|---|
| First game | [Start](#start-the-game) · [Controls](#controls) · [Your first move in the orchard](#your-first-move-in-the-orchard) |
| Story | [Menus and saving](#the-story-the-menus-and-saving) · [The music](#the-music) · [The three battles](#the-three-battles) |
| A round | [A turn](#a-turn) · [The raiders' turn](#the-raiders-turn) · [The rules](#the-rules) |
| On the map | [Who can do what](#who-can-do-what) · [Marks and signs](#what-the-marks-and-signs-mean) · [Digging](#digging) · [What each side sees](#what-each-side-sees) · [Holes](#holes) · [The giant honey badger](#the-giant-honey-badger) |
| Change the picture | [How it looks](#change-how-it-looks) · [Light](#change-the-light) · [What flies](#change-what-flies) |
| Change the game | [Words and sounds](#change-what-is-said-and-heard) · [Music](#change-the-music) · [Rules and battles](#change-the-game) |

## Start the game

**To play it on Windows,** download [`TurnedEarth.zip`](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/download/prototypes-1/TurnedEarth.zip), unpack it and start `Turned Earth.exe`. It needs nothing else. [What players see on Windows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/TurnedEarth/src
```

## Controls

The game is made for the mouse, and the keyboard and a gamepad can do everything too.

| | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Point at a tile | Move | Arrow keys | Left stick or direction buttons |
| Choose somebody or a tile, and confirm | Left button | Enter or Space | Bottom button |
| Undo the last thing | Right button, or **Take back** for a way | Escape or Backspace | Right face button |
| Use the special of the chosen one | **Special** | R | Left trigger |
| Show what the others can strike, or hide it again | **Show danger** | C | Right trigger |
| Choose the next or the previous one who can still do something | | Tab or Q | Shoulder buttons |
| Let the chosen one do nothing more | **Finish** | F | Left face button |
| End the turn of the whole side | **End turn** | E | Top button |
| Make the raiders' turn faster | Hold the left button | Hold Enter or Space | Hold the bottom button |
| Skip to the end of the raiders' turn | **Skip** | E | Top button |
| Show what happened in the raiders' turn, or hide it again | **What happened** | H | Back button |
| Move the view | Go to the edge of the window | W, A, S and D | Right stick |
| Go on in a conversation | Left button | Enter or Space | Bottom button |
| Skip a whole conversation | Right button, or **Skip** | Escape or Backspace | Right face button |
| Pause | | P, or Escape when nothing is left to undo | Start button |
| Read the data files again | | F5 | |
| Lead the raiders too, or give them back to the computer | | F6 | |
| Show the best three plans of the computer | | F7 | |
| Begin the battle against the badger, or leave it again | | F8 | |

The game also pauses when you switch to another window. The pause menu can begin the battle again, change how well the computer plays, choose a battle that you have won, open the settings, go back to the title and show the licenses. F5, F6, F7 and F8 are for making the game and do nothing in an exported one. F7 also tells what is hidden.

## Your first move in the orchard

If you already have a battle in progress, [read about saving](#the-story-the-menus-and-saving) before you start over. For a first game, choose **New game** and a level. After the conversation, find the heroine on the road between the smith and the beekeeper. A rat stands five tiles to her right. Try this before moving anyone else.

1. Choose the heroine. Point at the road tile just to the left of the rat. The arrow runs four tiles along the road. Each costs one step, so she can reach it in one turn.
2. Choose that tile. She is now beside the rat. Try **Take back** while she is still chosen. She returns to her starting tile. The orchard is in full view, so the move revealed nothing.
3. Choose the heroine again if needed. This time choose the rat itself. The game offers to walk up to it and strike. Check the broken heart before you decide. Her shovel takes one of the rat's two hearts.
4. Choose the rat again to strike, or press Backspace to cancel the offer. Once the blow lands, you cannot take it back.

Press C to see where the raiders can strike before you move the smith and beekeeper. **Finish** ends one person's turn. **End turn** hands play to the raiders. If the game asks you to confirm, press E again to go ahead or Backspace to keep playing.

## The story, the menus and saving

The game begins at its title. **New game** asks how well the computer plays and begins with the orchard. Before and after each battle the villagers talk. Every conversation can be skipped, and the story ends after the burrow.

**Continue** goes on where you left off. The game saves by itself: which battles you have won, and the whole battle at the start of each round. So when you quit in the middle of a round, you begin that round again. It saves the level too, and a battle keeps the people that it began with. **Choose a battle** plays a battle that you have won once more. It does not take away what you have won.

**Want to finish your current battle?** Use **Continue** first. The game keeps only one battle in progress. Starting a replay through **Choose a battle** replaces that save. Your list of victories stays with you.

What is saved lies in your own folder: `progress.json` and `saved-battle.json`. A damaged file never stops the game. It only forgets what it held.

**Settings** has the volume of the sounds and of the music, full screen and **Calm effects**. Calm effects stop flames from flickering and the view from flashing and shaking, and they thin out what drifts.

In the first battle, the game says one sentence about each rule when you first use it.

### The music

One song follows the battle. The menus and the talk before a battle have soft chords, planning adds a slow tune, and the raiders' turn brings drums and a bass. Against the badger it is darker. A short tune tells that a battle is won or lost, that the badger is there or stuck, and that a hole is closed. After a battle the song ends, and it begins again with the next one. With the music switched off, a battle that is won or lost makes a sound.

## The three battles

The story begins with the orchard. After a victory, **Next battle** goes on. The panel at the upper left says what the goal is and which round it is. **A battle is lost when the heroine is out**, when it is not done after its last round, or when all villagers are out.

| Battle | What it is like | How you win | Rounds |
|---|---|---|---|
| The orchard | Late in the afternoon, everything visible. The heroine, the smith and the beekeeper | Drive off all raiders | 15 |
| The mill | By night. The baker joins. Raiders climb out of three holes and want the grain | Fill all three holes with earth, or keep some grain until the end | 10 |
| The burrow | Narrow, dark ways into the large den. The grandmother joins | Drive off the badger. Its raiders then run too | 18 |

**Grain.** A raider that ends its turn beside the sacks takes one, unless it is dazed, stuck or came unseen. There are eight sacks, and both sides know where they are.

## A turn

1. **Click one of the villagers.** The panel at the upper left says whose turn it is. Blue tiles show where they can go, and red ones whom they can strike.
2. **Point at a tile.** A white arrow shows the way, and the text at the bottom says exactly what a click will do: how many steps it takes, how many hearts a strike costs, and whether it pushes. White, broken hearts are the ones that would be lost.
3. **Click.** Going happens at once, because it can be taken back. A strike waits for a second click on the same tile, and so does a way that shows something hidden, because neither can be taken back. A movement never makes you wait: the next click ends it.
4. When everybody has struck or finished, the raiders begin. **End turn** ends it earlier, and asks once more while somebody could still do something.

You can click an enemy who is farther away but on a red tile. Then the chosen one goes to the nearest place first. To choose the side from which they strike, go there yourself.

**To dig,** choose the heroine and then **Special**. Yellow tiles can be dug up. Click one, and then a yellow tile for the earth.

**To see the danger,** press C. Every tile with pink stripes can be struck by the others in sight in their next turn. A click on one of the others who is not on a red tile shows only theirs. Sometimes a pink tile is safe after all, because you do not know what they can see.

## The raiders' turn

The computer thinks for a moment and then plays its whole turn. The view goes to every raider that you see going or striking, and the text at the bottom says what they do. You can look around, but command nobody.

- **Hold the left button or Enter** to make it faster. **Skip** shows at once how the turn ends.
- **A list of what happened** opens afterwards. It goes away as soon as you choose something, and H brings it back.
- **You see only what your villagers see.** Whoever comes out of the dark appears on the first tile that you see. Nothing tells you what happens in the dark, and the computer thinks for the same time in every turn of a battle with hidden areas.

The pause menu has three levels. They change who comes and how much the computer compares, never the rules:

| Level | What it does |
|---|---|
| Easy | Does what helps most right now, and does not think about your answer |
| Normal | Imagines your best answer to its 8 best plans |
| Hard | Imagines your best answer to its 30 best plans, and finds better answers |

The raiders follow the same rules as you, on every level. They have no extra hearts or steps, know only what they see and remember, and have no luck. After round 12, everybody that the computer leads dares a little more in every round. So nobody can wait forever.

## The rules

- Everybody goes up, down, left or right, once in a turn, and then does one thing: strike, something special, or nothing. Whoever has done something is finished.
- A road, a floor and grass take one step. A field and rough ground take two. Nobody can enter water, walls and trees.
- One can go through friends, but not stop on them, and not go through the others.
- A strike always does what the text says. There is no chance. Most reach only somebody right beside, not across a corner.
- The hammer of the smith and the tusks of the boar push by one tile. Whoever is pushed against a wall, water, a tree, a heap, the edge of the map or somebody else stays there and loses one more heart.
- Whoever has no hearts left is out. The side with nobody left has lost, also counting whoever is still in a hole.
- A way can be taken back until that person has done something, as long as nobody stands on the old tile, nobody has dug there and the way showed nothing hidden.

### Who can do what

| Who | Hearts | Steps | Strikes with | Special |
|---|---|---|---|---|
| Heroine | 5 | 4 | Shovel, 1 heart | Digs |
| Smith | 6 | 3 | Hammer, 2 hearts, and pushes | |
| Beekeeper | 4 | 4 | Bees, up to 3 tiles far, 1 heart. Whoever was stung has 2 steps fewer in the next turn | |
| Baker | 5 | 4 | Rolling pin, 1 heart | A honey cake gives a friend beside 2 hearts back. There are three |
| Grandmother | 3 | 3 | Walking stick, 1 heart | Sees 7 tiles far. Her whistle lets a friend who is finished go again, every second round |
| Rat | 2 | 5 | Bite, 1 heart, or 2 when another rat is beside the same person | |
| Boar | 4 | 3 | Charges straight ahead up to 5 tiles, 2 hearts, and pushes | |
| Toad | 3 | 3 | Spits up to 3 tiles far, 1 heart | |

A blue ring means a villager, and a red one a raider. The badger has red corners around its four tiles.

### What the marks and signs mean

Every mark has its own shape, so that they can be told apart without seeing red and green.

| On the ground | What it means |
|---|---|
| Blue tile with a thin line | Somebody can go there |
| Red tile with a strong frame and arrows | Somebody can be struck there |
| Yellow diamond | The special can be used there |
| Dashed yellow frame with a plus | Where the earth goes |
| Round, broken line | Where somebody would be pushed |
| Pink stripes | The others can strike there next |
| Striped orange frame with claw marks | What the badger has announced |

| Above somebody | What it means |
|---|---|
| Stars | Dazed: misses the next turn, and each blow takes one heart more |
| Padlock | Held in a ditch: can only strike |
| Arrow down to a line | The badger is stuck and can be hurt |
| Clock | Has fewer steps in this turn |
| Eye | Came unseen and cannot strike |
| A picture in a bubble over a hole | Whoever comes out next |

Whoever is finished is darker.

### Digging

The heroine digs up one tile beside her and puts the earth on another one beside her. Only grass, fields and rough ground can be dug up, and nobody may stand there.

- **A ditch** ends every way that enters it. In the next turn one can leave it as usual. Whoever is **pushed** into it is stuck and can only strike in their next turn.
- **A heap** takes three steps, and nobody sees or throws over it.
- **Earth on a ditch** fills it, and a heap can be dug away again.
- **Whoever stands in a ditch or on a heap** cannot be pushed.
- **A heap on a hole** closes it for good.

A ditch, a heap or a wall in front of a boar stops its charge. Then it hurts nobody and is dazed: it misses its next turn, and each blow takes one heart more. A heap is flattened by that.

### What each side sees

- Everybody sees 5 tiles far, counted like steps. Walls, trees and heaps hide what is behind them.
- Gray tiles with slanted lines and nothing on them were never seen. Tiles without colors were seen before: they look as they did then, and you do not know who is there now.
- Nobody can go, push or charge into what their side does not see at that moment.
- A raider who was out of sight when the raiders' turn began can come closer in that turn, but not strike. They have an eye over them.

### Holes

New raiders come out of holes at the beginning of a round. One round before, a bubble over the hole shows whoever comes. Somebody who stands on the hole keeps them in.

### The giant honey badger

It is two tiles wide and two tiles high, and has 12 hearts. **Digging wins, not hitting.**

1. **It shows what it will do.** One round before, orange tiles mark where it will be, also in the dark. It then does exactly that, whatever has changed.
2. **Dig a ditch in its way, and go out of it.** It only announces what a ditch can stop. A ditch under one half of it is enough. It sees ditches that are there already and keeps away from them, so dig after it has announced something.
3. **Strike it while it is stuck.** Until then its thick skin shrugs off every blow, and the text at the bottom says so. Nobody can push it.
4. **After one turn of yours it climbs out.** The ditch falls in, and the ground can be dug again.

| What it does | What happens |
|---|---|
| **Charges** | It runs straight ahead, two tiles wide and up to 6 tiles far. The first one in its way loses 3 hearts and is pushed aside, or two who stand side by side. Heaps do not stop it |
| **Digs itself in** | A mound marks four tiles, and it bursts up there one round later. Whoever stands there loses 2 hearts and is thrown aside. A ditch on one of the four tiles holds it |

It gets angrier. With 8 hearts left it goes farther and calls two rats out of the holes. With 4 left it leaves a stink cloud each time it climbs out: whoever ends a turn in it loses a heart, raiders too. The cloud is gone after two rounds.

Its charges and bursts hurt its own raiders too. When it has no hearts left it is driven off, and all others run after it.

With F6 you can lead it yourself: choose it and point at a tile. An announced deed then happens by itself in the next round.

## Change how it looks

A program draws every picture from text files in [`games/prototypes/TurnedEarth/art`](../source/art): `hero` has the heroine, `figures` everybody else, and `world` the ground, walls, trees, marks and signs. They began as copies of those of Deep Sett, and [its manual](../../DeepSett/manual/README.md#how-she-is-drawn) explains them. A change here does not change Deep Sett. After a change, run this in the folder of the repository. It takes about half a minute. Then start the game again:

```sh
dotnet run -c Release --project games/prototypes/TurnedEarth/art -- games/prototypes/TurnedEarth
```

**Change a color.** In [`figures/colors.json`](../source/art/figures/colors.json) and [`world/colors.json`](../source/art/world/colors.json), every material has a few colors from dark to light.

**Move a lantern.** `decorations` of a battle in [`look.json`](../source/src/data/look.json) have the line and the character of the map, like the letters in its `rows`.

## Change the light

The orchard lies in the afternoon sun, the mill in a blue night, and the burrow is dark. Lanterns and windows give light. **Light is only a picture.** Everybody sees as far by night as by day, and standing near a lantern changes nothing. After a victory the light changes slowly, and at the mill the morning comes.

Marks on the ground shine by themselves, so they are as clear by night as by day. A lantern in an area that was never seen is not drawn.

Everything is in [`lighting.json`](../source/src/data/lighting.json). Change it, save it and press F5:

| To do this | Change this |
|---|---|
| **Make the night darker or brighter** | `light` of `mill`, under `battle`. It is a color: `#000000` is black, and `#ffffff` is full daylight. `burrow` has its own |
| Keep people easy to see in a darker night | `peopleShine`, from 0 to 1. More makes them brighter |
| **Change a mood** | `tint` colors everything a little, `colorfulness` below 1 makes it paler, and `contrast` above 1 makes it harder. `darkCorners` goes from 0 to 1 |
| Change the light after a victory | The same values under `won`, and `secondsToWonLight` |
| Change all lanterns or windows | `lantern-light` or `window-light` under `lamps`: color, `strength`, `reach` in tiles and `flicker` |
| Make areas that nobody has seen brighter or darker | `unknown` of the place |
| Change the flash when the badger bursts up | `burstFlash`. A `strength` of 0 turns it off |

**Move a lamp.** A lamp belongs to a lantern or a window, and moves with it. `decorations` of the battle in [`look.json`](../source/src/data/look.json) say in which line and at which character of the map each one stands.

The game never flashes more than three times in one second.

## Change what flies

Earth flies onto the heap when she digs, feet raise dust, and a charge raises more. Sparks fly when a shovel or a hammer hits a boar or the badger. Fireflies drift over the grass at the mill until the morning comes, and dust drifts through the burrow. The view shakes when the badger bursts up or gets stuck. **All of this is only a picture.** Nobody waits for it, and it never shows what happens in a hidden area.

Everything is in [`effects.json`](../source/src/data/effects.json). Change it, save it and press F5:

| To do this | Change this |
|---|---|
| **Make the shaking weaker** | `strength` of `burstUpShake` and `stuckShake`, in tiles. 0 turns it off |
| **More or less of something** | `count` of `throw`, `dig`, `land`, `step`, `charge`, `sparks`, `burstUp`, `digIn` or `stuck` |
| Change how it looks | `color` and `otherColor`, `size` in tiles, and `seconds` |
| Change how it flies | `speed` to the sides, `upwardSpeed` and `gravity`. The heap is there when `throw` lands |
| More or fewer fireflies | `perSecond` under `mill` in `drifts`, for 100 tiles |
| Turn off everything that flies | `mostAtOnce` of 0 |

## Change what is said and heard

What the villagers say is in [`data/conversations`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/TurnedEarth/src/data/conversations), two files for each battle. [`story.json`](../source/src/data/story.json) says which belong to which battle, what the box looks like, where the **Skip** button is, and the sentence for each rule.

The sounds are described as notes and noise in [`src/sounds`](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/games/prototypes/TurnedEarth/src/sounds), and a command makes the files of them. [`sounds.json`](../source/src/data/sounds/sounds.json) says which sound is heard when, how loud it is, and how deep or high each villager talks. After changing a description, run this in the folder of the repository:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/prototypes/TurnedEarth
```

## Change the music

The song is [`data/songs/turned-earth.song`](../source/src/data/songs/turned-earth.song), which the Soundtrack Editor opens when a copy of it ends in `.SHVLCHCK_SNDTRK_project`. [`music.json`](../source/src/data/music.json) says which state of the song belongs to what, which short tune plays for what, how loud it is, and for how long the raiders must have their turn before the music changes and how long their music stays.

## Change the game

All numbers and texts are in `games/prototypes/TurnedEarth/src/data`. Change a file, save it and press F5 in the game. The battle goes on, unless its map or its people have changed. When a file has a mistake, the game says so at the top and keeps the old numbers.

| File | What it changes |
|---|---|
| `pieces.json` | Hearts, steps, sight, strikes and specials of everybody, what a push against something costs, and how long somebody is dazed or stuck |
| `ground.json` | How many steps each kind of ground and a heap take, what hides, and what can be dug up |
| `battles/orchard.json`, `battles/mill.json`, `battles/burrow.json` | The three battles. `rows` is the map as a drawing made of text, and `legend` says what each letter is. **To move a raider, move its letter in `rows`.** `goal` has the goal, the last round and the sacks, `arrivals` says who comes out of which hole in which round, `levels` leaves somebody or something out on a level, and `hidesAreas` turns hidden areas on and off |
| `battles/test-night.json`, `battles/test-map.json`, `battles/test-den.json` | Small maps for tests |
| `badger.json` | Everything about the badger: its hearts, how far it goes, what it takes, when it gets angrier, whom it calls, its cloud, and how the computer chooses for it |
| `battles/test-mirror.json`, `battles/test-orchard.json` | The two battles by day on which [the balance](../source/docs/balance.md) is measured |
| `battles.json` | The battles in their order, and which one F8 begins |
| `pointing.json` | What needs a second click, and how fast the chosen tile moves with the keys |
| `camera.json` | How much of the map is visible, and how fast the view moves |
| `lighting.json` | [The light](#change-the-light) of each place, lanterns, windows and the flash |
| `effects.json` | [What flies](#change-what-flies), and how the view shakes |
| `look.json` | Which pictures belong to each ground, person and battle, where lanterns and other decorations stand, and how fast everybody goes in the picture |
| `hud.json` | Texts, panels and buttons |
| `planning.json` | The level at the start, how much each level compares, what is important to each kind of raider, such as a rat that dares more than a toad, and after how many rounds everybody becomes bolder |
| `watching.json` | How fast the raiders' turn is shown, and whether the list of what happened opens by itself |
| `menus.json`, `input.json` | The menus, and the keys and buttons |

[How fair are the battles?](../source/docs/balance.md) says how to measure what a change does.

This command checks the files without starting the game:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/prototypes/TurnedEarth
```
