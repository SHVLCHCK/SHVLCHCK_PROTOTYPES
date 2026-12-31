❰ [All programs](../README.md)

# How to open an old program again

Every program here builds with one copy of the engine, so you need that copy and not today's engine. Both files are on [the release **prototypes-1**](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/tag/prototypes-1):

| File | What it is |
|---|---|
| `engine-27.1.0.0.zip` | The engine with every program in it, as it was in version 27.1.0.0 |
| `engine-tools.zip` | The libraries that are downloaded while building, kept for the day their makers no longer offer them |

The engine copy is commit `10b9726c` of [SHVLCHCK_ENGN](https://github.com/SHVLCHCK/SHVLCHCK_ENGN/tree/10b9726c). The tag `27.1.0.0`, where it exists, has the same source. The copy differs from the commit in three ways:

- The old downloads (the zips in the `release/` folders) are not in it. They are here.
- The manuals of the old programs link to their downloads here.
- The private development notes are not in it.

It is for building the programs. Some tests of the whole engine fail in it, because they look for the old downloads.

| CONTENTS |
|---|
| [On Windows](#on-windows) |
| [On a Mac](#on-a-mac) |
| [When a download no longer works](#when-a-download-no-longer-works) |

## On Windows

You need:

- 64-bit Windows 10 or newer.
- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). The programs here were built with version 11.0.101. `global.json` asks for 11.0.100 or a later one of the same major and minor version.
- Visual Studio with **Desktop development with C++**, only to make a download. The programs here were built with Visual Studio 2026.
- An internet connection for the first build.

Unpack `engine-27.1.0.0.zip`, open the Command Prompt in the folder `engine-27.1.0.0`, and fetch SDL3, which opens the window and reads input. This is needed once:

```
dotnet run --project tools/Shvlchck.Cli -- setup
```

Start a program from its source:

```
dotnet run --project games/prototypes/Breakout/src
```

Make its download. The first time, this also downloads and builds SDL3, which takes a few minutes:

```
dotnet run --project tools/Shvlchck.Cli -- export games/prototypes/Breakout
```

The zip is then `games/prototypes/Breakout/release/Breakout.zip`. Take another program by changing the folder. Common Ground is in `games/CommonGround`.

## On a Mac

**Nothing in this chapter has been tried.** No program here has ever been started on a real Mac.

You need a Mac with Apple Silicon and macOS 14 or newer, and:

- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) for Arm64.
- Apple's command line tools. Type `xcode-select --install`.
- [CMake](https://cmake.org/download).

Unpack `engine-27.1.0.0.zip`, open Terminal in the folder `engine-27.1.0.0`, and type the same commands as on Windows:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
dotnet run --project tools/Shvlchck.Cli -- export games/prototypes/Breakout
```

The zip is then `games/prototypes/Breakout/release/Breakout-macOS.zip`. Unpack it and start the app to try it.

**To add it to the release:** open [the release **prototypes-1**](https://github.com/SHVLCHCK/SHVLCHCK_PROTOTYPES/releases/tag/prototypes-1), click the pencil, drag `Breakout-macOS.zip` into the box for files, wait until it is there, and click **Update release**. Change nothing else there.

None of these programs shows the engine's intro video, so none needs the video decoders. Their package for the Mac did not exist when this copy was made.

## When a download no longer works

`engine-tools.zip` has the same files that the commands fetch, with their checksums in its `README.txt`:

| Folder | Files |
|---|---|
| `SDL3/` | SDL 3.4.22: the source, and the libraries for Windows and the Mac |
| `video-decoders/` | The package for Windows, and the source of dav1d and Opus. Only the engine's intro video needs them |

The commands look for their files at the addresses in these two places. Put the file on a web server that you control, which can be one on your own computer, and change the address there. The checksum stays the same.

| File | Where its address is |
|---|---|
| SDL3 for `setup` | `tools/Shvlchck.Cli/Setup/Sdl3Package.cs` |
| The source of SDL3 for `export` | `tools/Shvlchck.Cli/Export/Sdl3Source.cs` |

This way has not been tried.

Making a download also fetches the .NET compiler for single programs from [nuget.org](https://www.nuget.org/packages/Microsoft.DotNet.ILCompiler), in the version that belongs to your .NET SDK. It is not in `engine-tools.zip`.
