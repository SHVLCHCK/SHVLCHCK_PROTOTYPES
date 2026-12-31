# Controls

This is a test program and not a game. It makes a gamepad vibrate, so that you can feel what the engine can do, and lets you choose your own keys and buttons.

## Start the program

There is no download. To start it from the source, run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/Controls/src
```

Connect a gamepad before or after you start it. The window must have the focus, or nothing is felt.

## What you can do

Choose a line to feel it. Each press ends what still goes on and starts anew.

| Line | What you should feel |
|---|---|
| Light tap | A short, fine buzz |
| Small hit | A short knock |
| Heavy blow | A hard thud that fades into a shudder |
| Slow motor only | A heavy shudder for one second |
| Quick motor only | A fine buzz for one second |
| Long shudder | Five seconds, long enough to pause |
| Several at once | A hard start, then weaker and weaker |
| Vibration | How strong all of it is. Left and right change it, and 0 switches it off |

Two more lines are about keys and buttons:

| Line | What it does |
|---|---|
| Keys and buttons | Shows what each action is on the keyboard, the mouse and the gamepad, and lets you change it |
| Try the keys | Lights up each action while you hold it, and names the key or button that does it now |

### Choose a key or button

1. Open **Keys and buttons** and choose an action, such as **Jump**.
2. Press the new key, mouse button, gamepad button or trigger, or push a stick. It takes the place of the old ones on the same device. The other devices stay as they are.
3. To change nothing, press Escape or wait 8 seconds.

A key that does two things is orange, and a line below the list names the other action. You can keep it.

**Reset** at the end of a line brings back the first keys of this action. Click it, or press right and then Enter. **Reset all** does it for every action. **Back**, Backspace or the right button, such as B, leaves the page.

The arrow keys, Enter, the left stick and the bottom button always work in the menus. So **Pause** cannot have one of them, and the page asks for another key.

Your choices are in `%APPDATA%\Shovelchick\controls-sample\controls.json` on Windows. Delete that file to start fresh.

## What to try

- Start **Long shudder** and press **P** or Start. It stops.
- Start it again and click into another window. It stops.
- Set **Vibration** to 0 and choose a line. Nothing is felt.
- Choose **J** for **Jump** and a trigger for **Shoot**, and look at them in **Try the keys**. Close the program and start it again. They are still there.
- In **Try the keys**, press something on the gamepad, and then on the keyboard. The names change with the device.
- Give **Jump** and **Shoot** the same key.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Choose a line | Arrow keys, or W and S | Left stick or directional pad |
| Press it | Enter or Space | Bottom button, such as A |
| Change a setting | Left and right arrow keys | Left stick or directional pad |
| Pause | P or Escape | Start button |
| Back from the pause | P, Escape or Backspace | Right button, such as B |

With the mouse, click a line. Close the window to end the program.

These are the keys at the start. Those of **Pause** can be changed, and the ones for the menus always stay.

The numbers of each line are in [vibrations.json](../source/src/data/vibrations.json).
