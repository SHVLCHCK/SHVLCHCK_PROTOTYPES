<div align="center">

  <img src="../Roadworks-Cartridge.png" alt="Roadworks" width="346">

</div>

A 3D racing game. You race against three computer drivers on three tracks, or drive alone against the clock.

[The plan](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/Engine-Design.md#the-racing-game) says how the game came to be.

| CONTENTS | |
|---|---|
| Get in the car | [Start](#start-the-game) · [Controls](#controls) · [Menus](#the-menus) · [On the screen](#on-the-screen) |
| Pick a drive | [Races](#races) · [Time trial](#time-trial) · [Tracks](#the-tracks) · [Test area](#the-test-area) |
| Improve a lap | [How laps count](#laps) · [Driving](#driving) |
| Change a race | [Track](#change-a-track) · [Scenery](#change-how-it-looks) · [Computer drivers](#make-the-drivers-easier-or-harder) · [Car](#change-how-the-car-drives) |
| Listen | [Sounds](#sounds) · [Music](#music) · [Change a sound](#change-a-sound) |

## Start the game

**To play it on Windows,** download [`Roadworks.zip`](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/download/prototypes-1/Roadworks.zip), unpack it and start `Roadworks.exe`. It needs nothing else. [What players see on Windows](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/blob/10b9726c/docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/prototypes/Roadworks/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Throttle | Up arrow key or W | Right trigger |
| Brake, and drive backward when the car stands still | Down arrow key or S | Left trigger |
| Steer | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Put the car back on the road | R | Top button |
| Change between the far and the close view | C | Left button |
| Pause | Escape or P | Start button |
| Choose a line of the menu | Up and down arrow keys, W and S, or the mouse | Left stick or direction buttons |
| Do what the line says | Enter, Space or a click | Bottom button or Start button |
| Change a volume | Left and right arrow keys, A and D, or the mouse | Left stick or direction buttons |
| Go back | Escape | Right button |
| Read the data files again | F5 | |

The triggers and the stick have a strength: the further you press, the more the car does. The game also pauses when you switch to another window. F5 is for making the game and does nothing in an exported one.

## The menus

| Line of the title | What it does |
|---|---|
| Race | Choose a track, and [race](#races) on it |
| Time trial | Choose a track, and [drive alone](#time-trial) |
| Car color | Six colors. The car shows each one while you look at it. When you take the color of a driver, that driver gets another one |
| Settings | How loud the music and the sounds are, and full screen |
| Licenses | Shows the licenses of what the game uses |
| Quit | Ends the game |

The lists of tracks show your best race and your best lap on each one. The pause menu can put the car back, start again, and lead to another track, the settings and the title. The game keeps your color, your settings and your best times.

## On the screen

- **Top right:** your place, the lap, the clock, and your last and best lap.
- **Bottom right:** the speed and the gear. The orange marks are for high speed.
- **Bottom left:** a map of the track with every car as a dot in its color. Yours is larger, with a white edge. The short orange line is the start. The map never turns.
- **Top left:** the keys, for the first seconds.

## Races

- A race has three laps against Odette in green, Bram in blue and Hazel in red. Your car starts at the back.
- The cars wait until the countdown is over. You can already steer.
- Your place and your lap are at the top right. The place follows how far each car has come on the road, so a shortcut does not help.
- All cars are the same. The drivers only steer and use the pedals, as you do. They see you, and go around you when you are slower.
- Cars push each other when they touch. They cannot break.
- After the finish, a list shows the places and times, and the others go on driving until they arrive. Your car drives on by itself. Then you can race again, choose another track or go to the title. The menu waits for one second, so that a key you still hold does nothing.
- "Start again" in the pause menu begins the race again. Your best lap also counts when you drive it in a race.
- The game keeps your best time for a whole race on each track. Races with another number of laps have their own best time.

## Time trial

"Time trial" on the title starts a drive alone against your best lap. There is no countdown and no end. It also has [the test area](#the-test-area).

## Laps

- The clock starts when you drive over the checkered line. The lap, the clock, your last lap and your best lap are at the top right.
- A lap counts only when you go through all checkpoints in order. You cannot see them. They are spread along the road and reach a little beside it, so sliding over the edge is fine and a shortcut is not. When you miss one, the game says so until you go back to it.
- R puts the car back to where it left the road, and to the start before the first lap. The clock goes on. When another car stands there, yours goes a little farther back.
- "Start again" in the pause menu begins at the start with a new clock.
- The game keeps your best lap on each track.

## The tracks

| Track | Length | What it is like |
|---|---|---|
| Meadow Loop | 1.6 kilometers | Easy. A wide road with fast corners and low hills, on a fresh morning between poplars, hay and a windmill |
| Ridge Road | 1.4 kilometers | Hilly, on an afternoon in autumn. It climbs 35 meters and comes down again, with a stretch of gravel near the end |
| Old Town | 1 kilometer | Tight corners between houses, with cobbles behind the church and market stalls on the squares |

A lap takes about a minute. Signs with red arrows stand on the outer side of sharp corners.

Trees, haystacks, large rocks, barriers, stalls, the fountain, the windmill and the arch over the start stop a car. Posts, signs, cones, lamps, benches, bushes and flowers do not. Nothing solid stands close to the road, and nothing hides the road ahead.

## Driving

- The car changes its four gears by itself. Its top speed is about 94 miles per hour.
- The faster you drive, the less the front wheels turn. Brake before a tight corner.
- In a fast corner, a short press on the brake lets the rear slide out. Steer less and give throttle to catch it.
- The car cannot roll over. In the air it turns level, so that it lands on its wheels.
- Grass slows the car down and has less grip. So does the brown ground of the test area. Gravel only has less grip.

## The test area

It is the last line of "Time trial", to try the car in. There are no laps. It is 300 meters wide and long, with a fence around it. The car starts at the near side.

| Where | What there is |
|---|---|
| Straight ahead | About 170 meters of flat ground, for speed and the brakes. It leads into the banked curve |
| Far right | The banked curve, a half circle whose outer side is 6 meters high |
| Right | A ramp to jump from, four walls at different angles, and two long walls with a lane between them |
| Far left | Five hills, up to 9 meters high |
| Near left | Rough ground |

## Change a track

Each track is a file in `src/data/tracks`. This is a part of `meadow-loop.json`:

```json
"points": [
  { "name": "gate", "x": -260, "z": 120, "height": 0, "width": 14, "radius": 70 },
  { "name": "poplars", "x": -290, "z": -90, "height": 2, "width": 13, "radius": 75 },
  { "name": "barn", "x": -90, "z": -200, "height": 5, "width": 13, "radius": 90 },
```

The road goes straight from point to point, and back from the last one to the first. Each point is a corner. All sizes are in meters.

| Value | What it does |
|---|---|
| `x` and `z` | Where the corner is. More `x` is farther to the right. More `z` is nearer, so the road goes away from you toward smaller numbers |
| `height` | How high the road is there. Between two points it rises or falls smoothly |
| `width` | How wide the road is there |
| `radius` | How round the corner is. 15 is a tight corner in a town, and 70 is a fast one |
| `name` | Your own name for the point. The start and the stretches refer to it, and mistakes are reported with it. It can be left out |

**To move a corner,** start the game on this track, change `x` and `z` of its point, save the file and press F5 in the game. The road, the ground, the walls and the checkpoints are built again, and the car goes on at the closest place on the new road.

When something does not fit, the game says what and goes on with the old track. For example, a corner can be too tight for the width of the road, two corners can need more room than there is between them, or the road can cross itself. The message names the points and says what to change.

The rest of the file:

| Part | What it does |
|---|---|
| `start` | The start line, some meters after a point |
| `checkpoints` | How many checkpoints there are. Use more where a shortcut is possible |
| `stretches` | From one point to another: a wall on the left or right, or another `surface` |
| `hills` | Round hills beside the road |
| `buildings` | Houses, each with a height and its corners in order |
| `surface`, `edgeSurface` and `groundSurface` | What the road, its edges and the ground are made of. `roads.json` has the names |
| `scenery` | [What stands beside the road](#what-stands-beside-a-road), and which sky is above it |

**To add a track,** copy a file in `tracks`, change its `name` and its points, and add the file to the list in `tracks.json`. Your best laps belong to the name of the file.

## Change how it looks

All colors and sizes are in files. A color is written as `"#e8b93c"`: two digits each for red, green and blue, from `00` to `ff`.

**To change a color,** open the file in `src/data`, change the color, save the file and press F5 in the game. You see it at once.

| What | File | Where in it |
|---|---|---|
| The colors that cars can have | `car-colors.json` | `colors`. There must be one for each car, and the first one is yours until you choose |
| Which of them a computer driver has | `drivers.json` | `color`, the `id` of a color. The helmet has it too |
| Bars, seat, engine, stripe, lights and wheels of all cars | `buggy.json` | `colors` and `wheels` |
| The hero's shirt, hair, ponytail band and shovel | `buggy.json` | `hero` |
| The clothes of the computer drivers | `buggy.json` | `others` |
| Trees, rocks, signs, stalls and all other things | `scenery.json` | `kinds`. With several `colors`, each thing gets one of them |
| Walls, roofs, doors, windows and awnings | `scenery.json` | `houses`, by what the walls are made of |
| The arch over the start | `scenery.json` | `arch` |
| Asphalt, grass, gravel, curbs and their dust | `roads.json` | `surfaces` |
| Sky, sunlight, clouds and haze | `look.json` | `skies` |
| Fields, hills and mountains in the distance | `look.json` | `backdrop` |
| Lines on the road and the start line | `look.json` | `markings` |
| The speed display and the map | `hud.json` | `dial` and `map` |
| The menus | `menus.json` | `style`, and `lightShade` for how dark the picture behind the title is |

These values change more than a color:

| Value | What it does |
|---|---|
| `haze.half` of a sky in `look.json` | At how many meters half of every color is gone. Less makes the air thicker |
| `dust.perSecond` and `dust.strength` in `look.json` | How much dust there is, and how well you see it |
| `moves.leanDegrees` in `buggy.json` | How far the drivers lean into corners |
| `sizes` in `buggy.json` | The shape of the car. What it touches with is in `car.json`, so keep the two about the same |

The shapes themselves are code in `art`. For example, `PlantShapes.cs` makes the trees and `DriverShape.cs` the drivers.

### What stands beside a road

The `scenery` part of a track says it in a few lines:

| Part | What it does |
|---|---|
| `sky` and `fence` | One of the `skies` and one of the `fences` of `look.json` |
| `seed` | Another number puts everything in other places. The same one always gives the same track |
| `cornerSigns` | Which sign stands in corners, and up to which radius a corner gets some |
| `rows` | Things one after the other along the road, such as posts and poplars, on one side or both, from one point to another |
| `groups` | Things spread over the land, such as trees and grass. `count` is how many the game tries to place, and `from` and `to` are how far from the road |
| `things` | Single things with their own place, such as the windmill |

The game leaves out what would stand on the road, in a house or in something else, or would hide the road ahead. So fewer things can appear than `count` says. A single thing in a wrong place is reported instead.

## Make the drivers easier or harder

How good the computer drivers are is in `src/data/drivers.json`. Change a number, save the file and press F5 in the game. The race goes on with it.

| Value of a driver | More of it |
|---|---|
| `cornering` | Faster through corners. **This changes a lap the most.** The three have 6.4, 7.4 and 8.6. In a trial, a driver with 13.6 still stayed on the road |
| `braking` | Brakes later before a corner |
| `topSpeed` | Faster on long straight parts, in meters per second. The car can do 42 |
| `side` | Drives farther to the right of the middle of the road. Below 0, it is on the left |
| `variation` | Its laps differ more from each other |
| `startDelay` | Starts later |

- To make a race easier, lower `cornering` of all three by 1. That makes a lap 2 to 4 seconds longer. To make it harder, raise it by 1.
- With `isOn` in `catchUp` set to `true`, drivers far ahead of you slow down a little, and those far behind try a little harder. It is off.
- `habits` has what all of them do in the same way, such as how much room they leave beside another car.
- You can add drivers to the list or take some away. Then the race starts over.

`race.json` has the number of laps, the length of the countdown, your place at the start and your name.

## Sounds

| Sound | When |
|---|---|
| Your engine | Always while you drive. It rises with the speed in each gear, and drops with a new gear. On the throttle a rougher sound joins it. During the countdown, the throttle already lets it turn faster |
| The other engines | Up to 90 meters away, louder when they are close, and on the side where they are. They are a little higher when they come closer and lower when they drive away |
| Tires | Squeal when they slide on a hard road. On grass and gravel they rumble, louder with more speed |
| Hits | One sound each for a car, a wall and the ground, louder and deeper for a hard hit, and on the side of the hit |
| Countdown | A tone for each number, and a higher one for the start |
| Lap | A short sound for each lap, and a brighter one for a new best lap |
| Finish | One tune when you arrive, and another one when you win |
| Menus | One sound for moving, and one for choosing |

Behind the results, the engines are quieter. Other menus stop them.

## Music

One song plays all the time, and changes at the start of a bar:

| Where | What is heard |
|---|---|
| Title and the menus that lead from it | Bass, chords and a soft running line, without drums or tune |
| A drive | The song begins again with its intro. It builds up to the tune, with drums |
| The last lap of a race | Fast hi-hats and the running line join |
| Paused | The same, but quieter |
| A new best lap | A short tune, in place of the sound for it |
| The finish | A short tune for winning or arriving, in place of its sound. Then the song ends |

With the music volume at 0, the sounds are heard in place of the short tunes. `data/music.json` says how loud the song is, which of its states belongs to what and which short tunes play, with the most important first, and F5 reads it again. To change the song itself, open a copy of `data/songs/roadworks.song` in the Soundtrack Editor.

## Change a sound

**When only the loudness or the moment is wrong,** change `data/sounds/sounds.json` and press F5:

| Value | What it does |
|---|---|
| `volume` of a sound | How loud it is |
| `lowestPitch` and `highestPitch` in `engine` | How deep and how high the engine gets |
| `farthestDistance` in `otherCars` | From how far away the others can be heard |
| `smallestSlip` in `tires` | How much a tire has to slide before it squeals |
| `weakestHit` in `hits` | How hard a hit has to be to make a sound |

**When the sound itself is wrong,** change its description in `src/sounds`, such as `engine.json`. It says which tones it is made of, how high they are, how long they last and how they fade. Then make the sounds again:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/prototypes/Roadworks
```

Keep the tones of the engines low. High ones get false tones when the engine turns fast, and a test reports them.

## Change how the car drives

All numbers are in `src/data`. Change one in a text editor, save the file, and press F5 in the game. The car goes on where it is, with the new number. When a file has a mistake, the game says which one and goes on with the old numbers.

| File | What is in it |
|---|---|
| `car.json` | The car: weight, wheels, springs, tires, gears, brakes, steering and balance |
| `drivers.json` | [How good the computer drivers are](#make-the-drivers-easier-or-harder) |
| `race.json` | The rules of a race |
| `world.json` | How strongly everything falls, how cars rub and bounce off each other, and how exact the physics is |
| `tracks.json` and `tracks` | [The tracks](#change-a-track) and their order |
| `roads.json` | How all roads are built, and the grip, colors and dust of asphalt, grass, walls and the rest |
| `rules.json` | Where the car starts, how far checkpoints reach, and when the wrong way is noticed |
| `area.json` | The test area: the ground, the hills, the walls and what they are made of |
| `camera.json` | The two views, and the one behind the title. You can add more views |
| `look.json` | [Skies, haze, light, distance, road lines and dust](#change-how-it-looks) |
| `scenery.json` | [Trees, signs, houses and the arch](#change-how-it-looks) |
| `buggy.json` | [The shape and colors of the cars and drivers](#change-how-it-looks) |
| `hud.json` | The text, the speed display and the map on the screen. `speedPerMeter` and `speedUnit` change the speed to kilometers per hour |
| `menus.json` | The texts and the order of all menus |
| `car-colors.json` | [The colors of the cars](#change-how-it-looks) |
| `music.json` and `songs` | [The song and how it follows the race](#music) |
| `sounds/sounds.json` | [When and how loud each sound is](#change-a-sound) |

These values of `car.json` change the feel the most:

| Value | Now | More of it |
|---|---|---|
| `tires.rearGrip` | 1 | The rear holds better. Below `frontGrip`, which is 1.12, it slides first |
| `tires.slidingGrip` | 0.85 | A slide is shorter and easier to catch |
| `steering.fastDegrees` | 9 | The car turns more sharply at high speed, and slides sooner |
| `steering.secondsToSide` | 0.22 | Steering with keys is softer and slower |
| `springs.swingsPerSecond` | 1.9 | The car is harder and leans less. With less, it sways |

The files name every value and its limits when your editor knows JSON schemas, such as Visual Studio Code. This command checks the values and their limits. The game itself finds the rest when it starts, such as a road that crosses itself:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/prototypes/Roadworks
```
