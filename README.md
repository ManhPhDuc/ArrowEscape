# Arrow Escape

A portrait puzzle game for phones, made with Unity 6. Every arrow on the board leaves in the direction it points. Tap an arrow to send it off. If another arrow is in its way, it bounces back and you lose a heart. Clear the board before the clock runs out.

Written from scratch. No code or assets from other projects. The third-party parts it does use are standard Unity packages and one open font, listed under [Third-party parts](#third-party-parts).

<p>
  <img src="docs/media/play.png" width="200" alt="A level in progress">
  <img src="docs/media/hint-and-freeze.png" width="200" alt="Hint and freeze in use">
  <img src="docs/media/win.png" width="200" alt="Level complete">
  <img src="docs/media/android-pinch.png" width="600" alt="Pinch zoom on the Android emulator">
</p>

[Gameplay video, 33 seconds, no sound](docs/media/gameplay.mp4) (macOS player, 720x1560).

## The game

- 12 campaign levels, from a 5x6 board with 7 arrows to a 14x20 board with 55.
- 3 hearts, 2 hints and 1 freeze per attempt. A hint shows a free arrow. Asking again for the same hint is free. Freeze stops the clock for 10 seconds.
- Each level has a countdown. You lose when the hearts or the time run out.
- An attempt in progress is saved. If the app is killed, the next launch continues it.
- Tap, drag to pan, pinch or scroll to zoom. The Android back button opens and closes Pause. Leaving the app pauses the game.
- Sounds are computed in code from sine waves and noise. There is no music. On Android, a blocked tap gives a short haptic tick.

## Open and run

| What | How |
|---|---|
| Unity project | Open the repository root with Unity **6000.3.24f1**. The scene is `Assets/ArrowEscape/Scenes/Main.unity`. |
| Level Lab | In the Editor: **Tools > Arrow Escape > Level Lab**. |
| macOS build | **Tools > Arrow Escape > Build macOS** writes `Builds/ArrowEscape.app`. |
| Android build | **Tools > Arrow Escape > Build Android APK** writes `Builds/ArrowEscape.apk` (IL2CPP, ARM64). |
| .NET tests and CLI | Need the .NET 9 SDK. `cd dotnet && dotnet test`, and `dotnet run --project dotnet/Cli -- --help`. |
| Smoke test, macOS | `tools/smoke.sh` builds a test player and plays it by virtual touch. |
| Smoke test, Android | Boot an emulator or plug in a device, then run `tools/smoke-android.sh`. |
| Pinch with real fingers | With the game open on the emulator, run `tools/pinch/run.sh`. |

Command-line builds use the same methods, for example:

```sh
Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod ArrowEscape.Editor.PlayerBuilds.Android
```

### Level Lab

<img src="docs/media/level-lab.png" width="420" alt="The Level Lab window">

1. Choose a seed and a target difficulty, then press **Generate**. **Random Seed** picks a seed for you.
2. The window draws the board, the structural score and label, the time pressure and every measurement behind them.
3. Drag **Solution Step** to watch the solution remove the arrows one by one.
4. **Export JSON** saves the level. **Open JSON** loads one, so a level from the CLI can be inspected too.
5. **Play This Level** starts it in Play Mode. The campaign save is not touched, and leaving Play Mode returns to the campaign.

## How it is built

```
Assets/ArrowEscape/
  Core/      pure C#, no UnityEngine: level model, rules, JSON, solver, difficulty, generator
  Game/      Unity view: board mesh and shaders, camera, input, HUD, popups, sound, saving
  Editor/    Level Lab and the player builds
  Tests/     EditMode, PlayMode and the smoke test that ships only in test builds
dotnet/
  Core/      compiles the same Core source files for .NET
  Cli/       arrow-escape command: generate, analyze, solve, campaign, benchmark
  Tests/     NUnit tests for Core and the CLI
```

**Core is shared.** `Assets/ArrowEscape/Core` has no reference to Unity. Unity compiles it as an assembly, and `dotnet/Core` compiles the same files for the CLI and the .NET tests. Everything that decides the game lives there. `GameSession` owns hearts, time, hints and freeze, and time only moves through `Tick(milliseconds)`. That keeps a session deterministic and testable without a clock. The view in `Game/` asks the session what happened and plays the result.

**Solver.** Removing an arrow never blocks another one, so a greedy solver is complete. It removes every free arrow, repeats, and records each round as a wave. If some arrows are left, they block each other and the level has no solution.

**Generator.** Levels are built in reverse. The generator places arrows one at a time, and the exit path of each new arrow must avoid every arrow placed before it. Playing the arrows in the opposite order then always works, so every generated level is solvable by construction. A PCG32 random generator and integer-only arithmetic make the same seed give the same level, byte for byte, on .NET, Unity Mono and IL2CPP. The tests compare 15 generated levels with stored SHA-256 hashes in .NET and in the Unity Editor. The smoke test checks one of them inside the built macOS and Android players.

**Difficulty.** The analyzer gives a structural score from 0 to 100:

| Part | Weight | Measure |
|---|---|---|
| Depth | 35% | Number of waves, up to 16 |
| Tightness | 35% | 1 minus the average share of free arrows in each wave |
| Count | 20% | Arrows, up to 60 |
| Bend | 10% | Corners in the arrow bodies |

Labels: Normal below 45, Hard from 45, Super Hard from 60. Time pressure is a separate number, from 0 at 6 seconds or more per arrow to 100 at 1 second. It is shown next to the label and never changes it.

**Campaign.** The 12 levels come from fixed seeds in `dotnet/Cli/Campaign.cs`, written with `arrow-escape campaign`. Their labels are N N N H N H SH N H H N SH, with structural scores from 24 to 70.

## Does the score predict difficulty?

The [benchmark](docs/benchmark/README.md) generates 200 levels without filtering them, and a simple simulated player plays each one 400 times through the real `GameSession`. The player taps an arrow when its path looks clear and sometimes overlooks an obstacle.

| Spearman correlation with the loss rate | |
|---|---|
| Structural score | +0.95 |
| Arrow count alone | +0.91 |
| Structural score, with arrow count held fixed | +0.83 |

Arrow count alone already predicts a lot. The score adds to it, but the simulated player is not a person. This shows that the score tracks how often a player has to look past blocked arrows. It does not show that people find the same levels hard. The player never ran out of time, so the benchmark says nothing about time pressure.

## What has been checked

| Where | Result |
|---|---|
| .NET | `dotnet test`: 122 of 122 pass. 11 deliberate breaks of the rules were all caught. |
| Unity Editor | EditMode 2 of 2, PlayMode 12 of 12. The 15 golden level hashes match .NET. |
| macOS player | Smoke test 34 of 34: taps, drags, pinch, hint, freeze, pause, a killed attempt restored, wins and both kinds of loss, all 12 levels played by touch. |
| Android 15 emulator, IL2CPP ARM64 | The same smoke test, 34 of 34, including the golden level hash. Real system input through adb: blocked and free taps, back button, home and return, restore after a force stop. A real two-finger pinch through UI Automator. Haptic feedback is recorded by the system. |

Not checked yet:

- A real phone. The emulator uses software graphics, so it says nothing about performance.
- The sounds played on a device. The emulator ran without audio.
- The Export JSON and Open JSON file dialogs of the Level Lab, which need a person to click them.

## Third-party parts

| Part | License |
|---|---|
| Unity packages: Input System 1.20.2, uGUI 2.0 with TextMesh Pro, Test Framework 1.6 | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |
| Poppins font, SemiBold and Bold, by the Poppins Project Authors (Indian Type Foundry) | SIL Open Font License 1.1, see `Assets/ArrowEscape/Game/Fonts/OFL.txt` |
| NUnit and the .NET test SDK, for the .NET tests only | MIT |

The UI images in `Assets/ArrowEscape/Art/UI/` (icons, popup illustrations and the app icon emblem) were **generated by AI** through Yonsepo with the model `gpt-image-2.6`. Buttons, panels and backgrounds were drawn by a script in `tools/art`. Every prompt and every edit is listed in [docs/ART_PROMPTS.md](docs/ART_PROMPTS.md). The arrows, board and effects are drawn by code and shaders.

## How AI was used

AI agents wrote most of the code, tests, tools and documents. The owner wrote the brief, with AI help to review it, and reviewed each milestone. [docs/AI_LOG.md](docs/AI_LOG.md) records every task: which model did it, what it changed, how it was checked, what went wrong, and which decisions were the owner's. [PROGRESS.md](PROGRESS.md) tracks the milestones and their GitHub issues.
