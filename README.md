# Bee Game

Guide a bee around a sunny meadow with your mouse, collecting pollen from the daisies while you dodge
the seagulls flying overhead, and whatever they drop.

## How to play

- **Move the mouse.** The bee follows the pointer.
- **Hover over a daisy's head** to collect its pollen. A drained daisy turns grey and regrows when left alone for a few seconds.
- **Avoid seagulls and their droppings.** A seagull hit costs 25 life and a dropping costs 15. After a hit you're safe for a moment.
- The game gets harder over time. Seagulls get faster and drop more often, a second one joins at 0:40 and a third at 1:30.
- Your best pollen score is saved between sessions.

| Key            | Action                              |
| -------------- | ----------------------------------- |
| Click / Space  | Start, or play again                |
| P / Esc        | Pause (Q on the pause screen exits to the title) |
| M              | Toggle sound                        |
| Esc on title   | Quit                                |

## How to run

The game uses [MonoGame](https://monogame.net) (DesktopGL) on .NET 8 and runs on Windows, Linux and macOS.
The only thing you need to install is the .NET 8 SDK. MonoGame is downloaded automatically the first time you build.

### 1. Install the .NET 8 SDK

- **Windows / macOS:** download the installer from https://dotnet.microsoft.com/download/dotnet/8.0.
- **Linux / WSL** (no admin rights needed):

  ```sh
  curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
  bash dotnet-install.sh --channel 8.0 --install-dir ~/.dotnet
  echo 'export PATH="$HOME/.dotnet:$PATH"' >> ~/.bashrc
  source ~/.bashrc
  ```

Check that it worked with `dotnet --version`, which should print a number starting with `8.`.

### 2. Get the code

```sh
git clone https://github.com/Monette5/Bee-Game.git
cd Bee-Game
```

### 3. Run the game

From the `Bee-Game` folder:

```sh
dotnet run --project BeeGame
```

The first run takes a little longer while it downloads MonoGame and builds the game.

To run without sound, add `--mute` after a `--`:

```sh
dotnet run --project BeeGame -- --mute
```

### Running on WSL (Windows Subsystem for Linux)

WSL can show the game window through WSLg, but its graphics driver and sound often don't work with MonoGame.
If the game crashes or hangs at startup, use:

```sh
DISPLAY=:0 LIBGL_ALWAYS_SOFTWARE=1 dotnet run --project BeeGame -- --mute
```

- `DISPLAY=:0` points the game at the WSLg display.
- `LIBGL_ALWAYS_SOFTWARE=1` uses software rendering, which avoids a crash in `SwapBuffers`.
- `--mute` skips audio, which avoids a crash when WSL's sound server isn't responding.
  Running `wsl --shutdown` from Windows and reopening WSL often fixes sound.

### Making a standalone build

To make a folder you can copy to another computer and run without installing .NET:

```sh
dotnet publish BeeGame -c Release -r win-x64 --self-contained   # or linux-x64, osx-x64, osx-arm64
```

The game ends up in `BeeGame/bin/Release/net8.0/<platform>/publish/`.

Art and sound are loaded straight from the PNG/WAV files in `BeeGame/Content`, so you don't need
the MonoGame content pipeline tools.

### Troubleshooting

- **`dotnet: command not found`:** the SDK isn't on your `PATH`. Open a new terminal, or re-run the `export PATH=...` line above.
- **No sound, or a crash at startup on a machine without audio:** run with `--mute`.
- **Crash in `SwapBuffers`:** run with `LIBGL_ALWAYS_SOFTWARE=1` in front of the command, as shown above.
- **Where is my best score saved?** In `%LOCALAPPDATA%\BeeGame\highscore.txt` on Windows and
  `~/.local/share/BeeGame/highscore.txt` on Linux. Delete the file to reset it.

## History

This game was originally written for Microsoft XNA 4.0. It was ported to MonoGame because XNA is
no longer supported. The original XNA project is still in the git history.
