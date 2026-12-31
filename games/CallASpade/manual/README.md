# Call a Spade

A small card game for one player and about half an hour. You and the computer dig for treasures in four holes on a wooden table. An evening of five games leads from the baker to the badger. It has a story, sounds and music. [The plan](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#the-card-game) says how the game came to be.

| CONTENTS | |
|---|---|
| First game | [Start](#start-the-game) · [Controls](#controls) · [A turn](#a-turn) · [The rules](#the-rules) |
| The evening | [Opponents](#the-evening) · [The story](#the-story) · [The computer](#the-computer) · [Cards that are still out](#cards-that-are-still-out) |
| Around it | [Movement](#movement) · [Menus](#menus) · [Sounds and music](#sounds-and-music) · [What is kept](#what-is-kept) |
| Make it your own | [Change the game](#change-the-game) |

## Start the game

**To play it on Windows,** download [`CallASpade.zip`](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/download/prototypes-1/CallASpade.zip), unpack it and start `Call a Spade.exe`. It needs nothing else. [What players see on Windows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/CallASpade/src
```

## Controls

The game is made for dragging with the mouse. Clicking, the keyboard and a gamepad can do everything too.

| | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Play a card | Drag it into a hole. Or click it, and then click a hole | | |
| Choose a card, a hole or a number | Point at it | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Pick up a card, or put it down | Left button | Enter or Space | Bottom button |
| Put a card back into the hand | Right button, or let go beside the holes | Escape or Backspace | Right face button |
| See which cards are still out | **Cards left** | C | Left face button |
| Pause | **Menu** | P, or Escape when no card is picked up | Start button |

A card also goes back when the mouse leaves the window, when the game pauses, and when you switch to another window.

The pause menu can continue, begin again, give up this game, show the cards that are still out and [the rules](#the-rules), change [the level of the computer](#the-computer), open the settings, lead to the main menu and quit. You begin each new opponent. When you play the same game again, the other one begins.

Try picking up a card after somebody has won a treasure. With the keys or a gamepad you go straight past the closed hole. With the mouse you can still point at it, but it will refuse the card. Even a card that digs everywhere needs an open hole.

## Movement

Cards are dealt, follow your hand, tilt, turn over and fall into their holes. Earth flies when somebody digs, a hole that caves in shakes the table, and a treasure goes to whoever gets it.

- **You never have to wait.** As soon as you pick up a card or press a key, everything that still moves is in its place.
- **A hole changes when the card hits it.** The rules know the result before, so the text at the lower right can be a moment earlier.
- **Calm movements,** in the settings, makes everything shorter. Then nothing hops, tilts, shakes or flies apart, the fire and its light stand still, and the opponents only change their faces. The game remembers the choice.
- The card of the computer always comes from the middle of its hand. So you cannot see how long it has had it.

## The evening

You play against five opponents, one after the other. Each brings three special cards into the deck, **and both of you can draw them.** Each also cares about something else:

| Opponent | Brings | How they play |
|---|---|---|
| The baker | Honey cake | Takes what can be had now, and does not mind much what is left for you |
| The beekeeper | Bees | Very careful not to leave a treasure that one card can reach |
| The smith | Hammer | Likes to dig and to fill holes |
| Grandmother | Spectacles | Careful, and keeps the spectacles for later |
| The badger | Claw | Wants the deep treasures |

The level says how well an opponent thinks, not what they care about. On easy, none of them looks at what they leave you.

- **The first game against the baker** teaches the rules, one sentence at a time, when you need it for the first time. Its first cards are chosen for that, and the game says so. Every other game is shuffled.
- **Before the badger** you choose a neighbor, who lends three more cards. They go into the deck too.
- **When you lose,** you can try again at once.
- **When all five are beaten,** there are free games against anybody, with anybody's cards. **Begin the evening again** starts over.

The opponent sits behind the table and holds the hidden cards. **The face shows only what everybody can see:** that somebody thinks, that a treasure was found or a hole caved in, and who has won. It changes when the card hits the ground, and it never says anything about the hidden cards.

**The honey jars** on the shelf are yours. For each game of the evening that you lose against the badger, one is gone. A new evening fills the shelf again. Losing all of them has no other effect.

## The story

The first time you sit down in an evening, somebody knocks. Before and after each game of the evening your opponent says a few words, and after the last one there is a closing scene. **The story** in the main menu tells the beginning again, and the end too once the evening is over. Free games and **Try again** begin without talk.

Press Enter or click to go on. **Skip**, Escape or the right button ends a conversation at once.

During a game an opponent says a short line now and then about what everybody can see, never about hidden cards. **Lines during a game** in the settings switches this off. The first game has none, because it teaches the rules with its own sentences.

## Menus

The main menu has the evening or a free game, **Continue** when a game is not over, **The story**, **Rules**, **Settings**, **Licenses** and **Quit**. The settings have the volume of the music and of the sounds, full screen, calm movements and the lines during a game.

**Give up this game** in the pause menu counts it as lost. Against the badger that costs a jar. The first game can be learned again.

## Sounds and music

Cards, earth, treasures and cave-ins are heard when you see them, and the hearth crackles very softly. The music is calm against the neighbors and sly against the badger, gets tense when the last card is drawn, and plays a short tune for a treasure, a cave-in, a won and a lost game, and when the badger knocks. With the music off, a sound says who has won.

## What is kept

The game saves by itself: who you have beaten, the games you won and lost, the jars that are gone, a game that is not over, and whether movements are calm, whether the lines during a game are on and whether you heard the story. You can quit at any time, and **Continue** in the main menu goes on where you were. The saved game holds the numbers from which the cards were shuffled and what was played, so it shows nobody's hand by accident. If the game's files were changed in between, the same opponent deals anew.

## Cards that are still out

**Cards left** lists what is still in the deck or in a hand that you cannot see. After a game, **Look at the cards** shows both hands and the cards that were not drawn.

## A turn

1. **The blue field** says who plays. The cards of whoever waits are darker.
2. **Drag a card over a hole.** The game shows what it will do: how deep the hole will be, "Yours!", "Caves in!" or "One more card".
3. **Let go.** The card is played, and cannot be taken back.
4. Your hand is filled up to four cards when your turn is over. Then the computer plays. It shows each of its cards above a hole for a moment, with what it will do, and the text at the lower right says what happened.

Behind each hole lies its treasure, with its depth and its honey. In front of it stand the tool that dug there last, and how deep the hole is.

## The rules

- There are 36 digging cards: the numbers 1 to 6 for the shovel, the pick and the hoe, two of each. There are also 3 heaps and 3 special cards. Both sides draw from the same deck.
- **Exactly right:** when a hole reaches the depth of its treasure, you get the honey.
- **Too deep:** the hole caves in, and the other side gets the honey.
- In both cases the next treasure comes to that place, and its hole begins at 0.
- **The same tool again:** if your card has the same tool as the last one in that hole, you must play one more card, into any hole. This also counts when the card finishes the hole.
- **A heap** throws earth back: the treasure lies 4 deeper than before.
- Heaps and special cards have no tool. They do not change which tool was last.
- If a side can play nothing, its turn is skipped.
- **The end:** when all cards are played, or no treasure is left. Whoever has more honey wins. If both have the same, whoever began wins.

**The special cards.** Those of your opponent are in the deck, and against the badger also those of the neighbor who lends them:

| Card | What it does |
|---|---|
| Honey cake | One treasure is worth 3 more honey |
| Bees | The other side cannot use one hole in their next turn |
| Hammer | Digs 2 deep in all holes at once. Put it into any hole. Holes with bees are left out |
| Spectacles | Show the other hand for this turn, and then you play one more card. Put them into any hole |
| Claw | Digs 1 to 6 deep. After you let go, choose the number |

## The computer

It plays on three levels. The pause menu shows the level, and **Change how the computer plays** goes to the next one. In the menus, your opponent goes by their name. It counts from the computer's next turn on.

| Level | How it plays |
|---|---|
| Easy | Takes what it can get now, and does not think about you |
| Normal | Also avoids leaving a treasure that one card can reach |
| Hard | Also guesses ten hands that you could have, and thinks about your best answer to each |

- **It does not cheat.** It knows its own cards, the table, and every card that was played, and nothing else. It sees your hand only with its spectacles, until its turn is over.
- No level gets better cards or other rules.
- It always waits equally long before its first card, so the wait tells you nothing.
- You see its hand only when you play the spectacles.

## Change the game

If a click turns into a drag too easily, try increasing `drag.clickDistance` a little in [dragging.json](../source/src/data/dragging.json). The starting value of 0.012 lets the mouse travel 12 pixels in a picture 1,000 pixels high. [DuelDesk](../source/src/DuelDesk.cs) reads the buttons and [CardDragTable](../source/src/CardDragTable.cs) decides what a hole accepts. [Drag and drop](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Dragging.md) shows how to use both ways of picking up a card in another game.

All numbers, texts and colors are in `games/prototypes/CallASpade/src/data`. Change a file, save it and press F5 in the game. The game goes on, unless its cards or treasures have changed. When a file has a mistake, the game says so at the top and keeps the old numbers.

| File | What it changes |
|---|---|
| `deck.json` | How many cards there are, the size of a hand, and the numbers of the heap and the special cards |
| `treasures.json` | The name, depth and honey of each treasure |
| `guests.json` | The opponents in the order of the evening, their cards and what each cares about |
| `lesson.json` | The prepared cards of the first game and the sentences that teach the rules |
| `dragging.json` | How far the mouse can move in a click, and how high and how tilted a card is carried |
| `motion.json` | How fast and how strongly everything moves, the earth that flies, the shaking, and how short calm movements are |
| `table.json` | Where everything lies on the table, and the camera |
| `look.json` | Colors, light, and where each card and each part of the table is in its picture |
| `room.json` | The room behind the table: the fire and how much its light changes, the snow, the jars, the colors of the evening, and how long a face shows a feeling |
| `animations/` | Which pictures belong to which movement of an opponent, the fire, the candle and the snow |
| `hud.json` | Texts, panels and buttons |
| `planning.json` | How the computer thinks on each level, and how long it shows its cards |
| `menus.json`, `input.json` | The menus, and the keys and buttons |
| `story.json`, `conversations/` | Who speaks when, the box, and the words of each conversation |
| `lines.json` | The short lines during a game, where they stand, and how often they come |
| `sounds/sounds.json` | Which sound plays for what, and how loud. The sounds themselves are described in `src/sounds` and made with the `sounds` command |
| `music.json`, `songs/` | The song, and which of its states and stingers belong to what |

In `guests.json`, `reachPercent` says how much an opponent minds leaving a treasure that one card can reach, `digPercent` how much they like digging, `keepPercent` how much they keep special cards, and `deepPercent` how much they like deep treasures. 100 counts a lot. The level can switch the first of these off.

**Keys for making the game.** They do nothing in an exported game:

| Key | What it does |
|---|---|
| F5 | Reads the data files again |
| F6 | One person plays both sides. H or a button then hides the hand that waits. F6 again brings the computer back |
| F7 | Shows the best three turns that the computer thought about last, with reasons. This also shows which cards it held |

In the reasons, 100 is worth one honey. "Reach" is for treasures that one card can reach: good for whoever plays next, bad for whoever left them. "End" is for winning or losing. On the hard level there is also the answer that it expects most often from you.

This command checks the files without starting the game:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/prototypes/CallASpade
```

All pictures and the files in `animations` are drawn by a program. Change it in `games/prototypes/CallASpade/art`, and then run this in the folder of the repository:

```sh
dotnet run --project games/prototypes/CallASpade/art -- games/prototypes/CallASpade/src/data
```

A card is 56 by 77 pixels of art, so that each of them is about 2, 3 or 4 pixels wide in windows of 1280 by 720, 1920 by 1080 and 2560 by 1440. All cards must have the same color at their edges and no clear pixels.
