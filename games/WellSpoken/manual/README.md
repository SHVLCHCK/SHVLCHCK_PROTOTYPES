# Well, Spoken

A visual novel: you read a story, hear its people, and decide what the heroine says and does. Winter is over, the well of the village gives only mud, and there is something in its wall.

One time through takes about half an hour. The game has people and places in large pixel art, voices, a song of its own and sounds. [The plan](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#the-visual-novel) says how it came to be.

| CONTENTS | |
|---|---|
| Play it | [Start](#start-the-game) · [The story](#the-story) · [Controls](#controls) · [Reading](#reading) · [Opening a jar](#opening-a-jar) |
| Around it | [Settings](#settings) · [Saving](#saving) · [Music and sounds](#music-and-sounds) |
| Make it your own | [Write a scene](#write-a-scene) · [Change a place](#change-a-place) · [Look at the people and places](#look-at-the-people-and-places) · [Draw the pictures](#draw-the-pictures) |

## Start the game

**To play it on Windows,** download [`WellSpoken.zip`](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/download/prototypes-1/WellSpoken.zip), unpack it and start `Well, Spoken.exe`. It needs nothing else. [What players see on Windows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/WellSpoken/src
```

## The story

Old clay jars are stuck in the wall of the well. Somebody spoke into each of them long ago, and **a jar speaks only once.** So you decide who stands beside the heroine when one is opened. Whoever was there knows what it said, and talks differently from then on. Everybody else has only her word.

There are three endings, and none of them is a punishment. No single answer decides which one you get. At the end you choose what she says into a jar of her own. The next new story begins with that jar.

## Controls

| | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Finish the line, and then go on | Enter or Space | Click | Bottom button |
| Choose an answer | Up and down arrow keys, or W and S, and then Enter or Space | Click it | Left stick or direction buttons, and then the bottom button |
| Go back to the last choice | B | **Last choice** | Left shoulder button |
| Open a jar | Hold Enter or Space, or press it twice | Pull off the wax, or click it and then a place beside the jar | Hold the bottom button, or press it twice |
| See everything that was said so far | H | **Said so far** | Left button |
| Skip what you have read before | K | **Skip read** | Right shoulder button |
| Let the story go on by itself | R | **Read on** | Top button |
| Pause | Escape or P | | Start button |
| Move in a menu or a list | Up and down arrow keys, or W and S | Point at it | Left stick or direction buttons |
| Do what the line of the menu says | Enter or Space | Click | Bottom button |
| Change a volume | Left and right arrow keys, or A and D | Drag the bar | Left stick or direction buttons |
| Leave a menu | Escape or Backspace | **Back** | Right button |

The game also pauses when you switch to another window.

## Reading

- **Words follow the voice.** Each word appears when it is spoken. The villagers murmur, and the voices in the jars say real words. With the volume of the voices at 0, or with the kind of voices set to none, the words appear at an even speed.
- **One button is enough.** The first press shows the whole line and lets the voice fade. The next one goes on. While you only watch, it ends the waiting.
- **Skipping stops by itself** at the first line you have not read yet, at a choice, and when you press the button. The game remembers what you have read, also when you begin a new story.
- **Reading by itself** waits until the voice is silent, and stops at choices.
- **Said so far** lists every line and every answer. Choose a line to hear it again. The arrow keys to the left and right move by a whole page. Escape, Backspace, the right mouse button or H leads back.

To read at your own speed, turn the voices down to zero and change **Words without a voice**. [The game](../source/src/Playback/LineSpeaker.cs) then leaves the timing to the text box. The [Voices test program](../../Voices/manual/README.md) lets you try the other possibility, where a silent voice still sets the pace.

## Opening a jar

Most jars are opened by hand. The story waits for you, and nobody can do it wrong: wax that is let go on the jar sits there again. While the story goes on by itself, the jar opens by itself after a moment, and skipping does not stop at it. A jar speaks only once. Then it breaks, and its light is gone.

## Settings

At the first start, the game asks once for the settings of voices and words, and plays an example when you ask for it. All settings are also in **Settings** on the title screen and in the pause:

| Setting | What it changes |
|---|---|
| Kinds of voices | Words and murmurs, only murmurs, or none |
| Voices, Music, Sounds | How loud each of them is |
| Words without a voice | How fast words appear when nobody speaks: slow, normal, fast or at once |
| Size of the words | Normal or large |
| Calm movements | The view does not sway, travel or shake, lamps do not flicker, and less flies through the air |
| Full screen | The window fills the screen |

## Saving

The game saves at every line. **Go on reading** on the title screen continues the story that you read last, at exactly the line where you stopped. There are three saved stories, and **Saved stories** lists them. A new story takes an empty place. When none is empty, you choose which one it replaces. The jar that you closed at the end of a story is kept for the next one, until you finish another.

**Chapters** begins a chapter again that you have reached, with everything that you had decided on the way to it. **Endings** shows the endings that you have found, and nothing about the others.

After an ending, you can go back to the last choice, begin again, or return to the title screen.

When a newer version of the game has changed a scene, the story goes on at the last part of your way that still exists.

## Music and sounds

The song follows where the story is: the menus, the village, the well, the badger. While a jar speaks, it almost stops, and it stays low for a moment afterwards. It also gets quieter for every voice. A short tune is heard at a new chapter, at a broken seal, at the badger and at the water. Rain, fire, wind and dripping water go on quietly at the places that have them.

## Write a scene

For a short example of a choice that matters later, open [first-jar.json](../source/src/data/story/first-jar.json). Follow `found-jar-boots` from `beginnings` to `later` and then to `later-boots`. The first decision changes where the story starts and the second picks the words in the jar. Without any of the three facts the story starts at `at-the-well`. [Tell a story with choices](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Scenes.md) shows how to keep facts between visits.

The story is in `src/data`, and changing it needs no code:

| File | What is in it |
|---|---|
| `story.json` | The scenes. The first one is the beginning |
| `story/` | One file for each scene: its parts, lines, stage directions and choices |
| `cast.json` | Who can be on the stage, how much room they need, and who stands in front of whom. The name of each person is also that of their voice |
| `faces.json` | How people look with each feeling, and what one of them does differently |
| `movement.json` | How much and how fast people breathe, blink, turn, walk and speak |
| `figures/`, `art/`, `scenery.json` | The pictures of the people, places, things and jars, and where they are. A program [draws them](#draw-the-pictures), so do not change these files by hand |
| `places.json` | [The places](#change-a-place): their light, their things, their weather and their echoes |
| `jars.json` | How a jar is opened, how it glows with its voice, and how it breaks |
| `stage.json` | Where people stand, how dark those are who listen, and how the view moves |
| `sounds.json` | The sounds, the echoes, and how much quieter the song gets for a voice |
| `music.json` | The song, which state of it is for what, and its short tunes |
| `songs/`, `sounds/` | The song, made with the Soundtrack Editor, and the sounds. The `sounds` command makes them from the descriptions in `src/sounds` |
| `reading.json` | How the text looks, and how fast the story goes on |
| `menus.json` | The menus, an end screen for each ending, the names of the chapters and the example of the first start |
| `voices/` | The voices from the voice editor, the sounds of words, and the feelings |

A line says who speaks, and what:

```json
{
  "before": [{ "enter": "smith", "at": "right" }, { "wait": 0.4 }],
  "who": "smith",
  "feeling": "afraid",
  "says": "Who said that?"
}
```

`before` lists what happens on the stage first. There are ten directions. `open`, `seal` and `playStinger` belong to this game, and [the engine](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#stories-with-scenes-and-large-figures) has the others:

| Direction | What it does |
|---|---|
| `{ "enter": "smith", "at": "right" }` | Somebody comes in. Without `at`, they stand where `cast.json` says |
| `{ "leave": "smith" }` | Somebody goes away |
| `{ "who": "smith", "lookAt": "heroine" }` | Somebody looks at another one until the next line. Without it, everybody looks at whoever speaks |
| `{ "who": "smith", "feels": "touched" }` | Somebody shows a feeling in their face and posture, during this line and a moment longer. Put it before `wait` to show it in a pause |
| `{ "changePlace": "shaft" }` | Another place is seen. Everybody who is there comes along |
| `{ "open": "well digger" }` | A jar is opened. The story waits until the player has done it, unless `cast.json` says `opensByItself` for this jar. A jar that leaves after it was open breaks |
| `{ "seal": "heroine in a jar" }` | An open jar is closed again, and does not break when it leaves |
| `{ "wait": 0.5 }` | Nothing happens for this many seconds, and the box with the words is away |
| `{ "playSound": "dig" }` | A sound is heard |
| `{ "playStinger": "discovery" }` | A short tune of the song is heard |

`feeling` changes the voice and the face, and `feels` only the face. Use `feels` for the badger and for everybody who listens. `voices/feelings.json` has the feelings of the voices: afraid, angry, happy, proud, sad, tired and whisper. `faces.json` has these and also amused, stern, surprised, thoughtful and touched. A line that is read with different people around can name feelings for all of them, and whoever is not there is left out.

A scene begins with an empty stage, so its first line needs `changePlace`. After the lines, a part has `choices`, `goTo` or `ways`, as in [a scene of the engine](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/AI-Guide.md#a-scene). A scene ends with `next`, which names the scenes that follow and the facts they need, or with `ending`, the name of an ending. Each ending needs a screen in `ended` of `menus.json`.

Two facts are not set by any scene: `the-village-knows` and `the-badger-knows`. The rules for them are in `src/Telling/StoryRules.cs`, because they depend on several things at once. A choice that sets a fact beginning with `my-jar-` is a sentence in the jar for the next story, which then starts with the same fact beginning with `found-jar-`.

Run these after every change. The first one finds wrong values, unknown voices and words whose sound is only guessed. The second one reads the story in every way that a player could. It reports lines, choices and endings that nobody can reach, ways that never end, people who speak or feel something without being there, and jars that are opened twice:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/prototypes/WellSpoken
dotnet test --project tests/Shvlchck.WellSpoken.Tests
```

## Change a place

There are four painted pictures: `village`, `well`, `room` and `den`. A place in `places.json` is one of them with a light, things and weather, so a new evening or a new thing on a shelf needs no new picture:

```json
"room at night": {
  "picture": "room",
  "light": "night inside",
  "things": [{ "thing": "fire", "shine": 1, "halo": 0.4, "lamp": { "color": "#ff9a4a", "reach": 430, "strength": 0.75, "flicker": 0.2 } }],
  "air": ["rain", "sparks"]
}
```

- `music`, `sound` and `steps` say what is heard there: the state of the song, a sound that goes on, and the steps of whoever comes in.
- `light` names one of the `lights` in the same file. Between two places with the same picture only the light and the things change. Another picture comes out of the dark.
- `up` says how high the view is in the tall picture of the well. With `upAtFirst`, it begins somewhere else and moves there.
- `air` names what flies through the air, such as snow. `isOutside` keeps it behind the window.
- `arrival` shakes the view and lets something fly up, for a stone that falls.
- `instead` shows another place when certain facts are set, so the well is as full as the story says.

The schema says what each value means.

## Look at the people and places

While the game runs from the source code, two more keys help whoever changes it. A game that was exported does not have them:

| Key | What it does |
|---|---|
| F6 | Opens a page with one person after the other, and leads back. The arrow keys choose the person and the feeling, also in the middle of a change. Space lets them speak, R lets them walk away and come back, B lets them look to the other side, H shows the next place, and K switches calm movements on |
| F5 | Reads the data again and goes on at the same line. The menus, the settings and the notes of the song need a new start. If a file has a mistake, the picture says where, and the game goes on with the old data |

So you can leave the game open, change a number in `faces.json`, `movement.json` or `places.json`, and press F5. The schemas say what each number means.

## Draw the pictures

To put one of your own people on a stage, see [Draw a large figure](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Figures.md). The [portrait painter](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c/tools/Shvlchck.PixelArt/Portraits) makes the artwork. [FigurePicture](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/src/Shvlchck.Figures/FigurePicture.cs) draws its parts while the game runs.

`art` draws everything with code, also the icon. `art/People` has a file for each person, `art/Places` one for each place, and `art/Jars` has the jars. Run this after a change, from the folder of the repository:

```sh
dotnet run --project games/prototypes/WellSpoken/art -- games/prototypes/WellSpoken/src/data
```

A person is made of parts, such as the head, the eyes and the mouth, and each part has pictures for the numbers that change it. The game moves the parts by whole pixels and never turns or scales them. A test compares the saved pictures with the code. The painter is in `tools/Shvlchck.PixelArt/Portraits`, and Call a Spade uses it too, so run its art program as well after a change there.
