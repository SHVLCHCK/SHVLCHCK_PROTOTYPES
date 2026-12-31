# Voices

This is a test program and not a game. Twelve voices speak in it, and none of them was recorded: the engine makes them while the program runs. They are the people of [Well, Spoken](../../WellSpoken/README.md), a game made with the engine.

The six villagers only murmur, with a short sound for each letter. The badger and the five jars say real words. They sound like a talking computer of the 1980s, so the words also appear on the screen.

## Start the program

There is no download. To start it from the source, run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/Voices/src
```

## What you can do

| Column | What it does |
|---|---|
| Who | Chooses somebody, who says the first line in the place where the voice belongs |
| What they say | Says that line. The last button says all of them, one after another |
| Feeling | Changes the voice a little, such as for sad or proud |
| Pitch and Speed | Make every voice higher, lower, faster or slower. 100 percent is as in the voice editor |
| Echo | Puts the voice into a jar, a well or a den |
| What you hear | Words from those who have them, only murmuring from everybody, or no voices at all |
| Music | Turns a song on and off. It gets quieter while somebody says real words |

Every change says the line again. The text appears word by word with the voice, and the mouth of the face moves with it.

Try **Badger** under **Who**. Switch from **Words** to **Only murmurs** and then **No voices**. Watch the mouth and the words on the last pass. They still move together. Switch back to **Words** and choose **Heroine**. She still murmurs because that is how her voice was made.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Choose a button | Arrow keys, or W, A, S and D | Left stick or directional pad |
| Press it | Enter | Bottom button, such as A |
| Say the line again | Space | Left button, such as X |
| Stop | Escape | Right button, such as B |
| Read the files again | F5 | |
| Read the licenses | F1 | Back button |

With the mouse, click a button. Close the window to end the program.

## Change the voices

To try a name that gives a voice trouble, put it into one of Badger's lines in [cast.json](../source/src/data/cast.json). Press F5, choose that line and listen. Add the pronunciation in [words.json](../source/src/data/voices/words.json), press F5 again and compare the same line. Keep the feeling, pitch, speed and echo the same. [Give somebody a voice](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Voices.md) explains how to use the result in a game.

You can leave the program open while you change a file. Save the file, go back to the program and press F5. The line is said again with the new voice. When a file has a mistake, the program shows it and goes on with the old one.

| File | What is in it |
|---|---|
| [`voices/voices.json`](../source/src/data/voices/voices.json) | The voices. Open this file in the voice editor, change them, and export `voices.json` over it. The program looks for the names, so keep them |
| [`voices/words.json`](../source/src/data/voices/words.json) | How words are spoken, in the same form as in the voice editor. An export does not change this file |
| [`voices/feelings.json`](../source/src/data/voices/feelings.json) | How each feeling changes a voice |
| [`cast.json`](../source/src/data/cast.json) | Who there is, with their voice, echo and lines |
| [`listening.json`](../source/src/data/listening.json) | The echoes, how far pitch and speed can go, and the music |
| [`look.json`](../source/src/data/look.json) | Places, sizes, colors and texts |

After a change, run this to find mistakes. It also lists words that no list knows, which the voice may say wrongly:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/prototypes/Voices
```
