![Ultrawide Fix for Diablo II: Resurrected: a ruined cathedral against a burning sky](assets/cover.jpg)

# Diablo II: Resurrected Ultrawide Fix

**English** | [Português](README.pt-BR.md)

An unofficial mod that makes Diablo II: Resurrected fill **21:9** and **32:9** screens, with no black bars at the sides, and makes enemies react to you across the wider picture. **For offline play only.**

## ⬇️ [Download D2R-Ultrawide.zip](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/raw/main/download/D2R-Ultrawide.zip)

You need the **Steam version** of the game on Windows. [How to install](#install)

> [!CAUTION]
> **Use it offline only. Never play online with this mod.**
> Blizzard's terms do not allow modified game files on Battle.net. Playing online with any mod, this one included, can get your account **suspended or permanently banned**, and you could lose access to the game. See [Risks of playing online](#risks-of-playing-online).

## What it does

| | Original game | With the mod |
| --- | --- | --- |
| **Picture** | Stops at 19:9, with black bars on wider screens | Fills the whole screen |
| **Inventory, character and skill panels** | Placed for 19:9 | Repositioned for 21:9 or 32:9 |
| **Enemies** | Made to notice you on a 16:9 screen | Notice you from farther away, in [three levels](#enemy-levels) |
| **Menus** | Show online and offline | Online choices are hidden, so you don't enter by mistake |

- **It detects your monitor** and picks 21:9 or 32:9 by itself. You can also choose by hand.
- **It detects your language.** The window opens in Portuguese if Windows is in Portuguese, and in English for any other language. The mod has no game text of its own, so the game stays in the language you chose.
- **Your characters are kept apart.** The mod uses its own save folder.

## Install

1. **Close the game.**
2. **[Download the zip](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/raw/main/download/D2R-Ultrawide.zip)** and extract it into any folder.
3. **Open `D2R-Ultrawide.exe`.** It finds the game by itself. If it doesn't, click **Choose folder...** and pick the folder that has `D2R.exe`.
4. **Choose the enemies.** It opens with **Brutal**, the hardest level. For the original behaviour, choose **Normal**.
5. **Click Play.** The first time, it prepares the mod from your own game files, then starts the game through Steam.
6. **In the game, use an offline character.** If the online list appears, click **Offline**.

Always start the game with `D2R-Ultrawide.exe` when you want the mod. Starting it from Steam as usual runs the original game, without the mod.

**Windows may show a blue "Windows protected your PC" screen**, because the program has no paid digital signature. If you downloaded it from this page and want to go on, click **More info > Run anyway**. The [source code](src) is here, and you can [build it yourself](#build-it-yourself).

### Your characters

The mod starts with an empty character list, so nothing happens to your existing offline characters. They are still there when you start the game without the mod.

### Remove

Click **Remove mod** in the program. It deletes only the `uwfix...` folders it created inside `mods`. Your characters stay.

## Enemy levels

This is separate from the game's own Normal, Nightmare and Hell difficulties, and works together with them.

- **Normal:** enemies behave as in the original game. The only change is that they notice you from farther away, to match the wide screen. So it is slightly harder than the unmodified game.
- **More aggressive:** enemies decide faster, hesitate less, and approach and attack more often. They answer sooner when you hit them.
- **Brutal** (selected when the program opens): almost instant decisions, very little hesitation, and they come at you from beyond the edge of the screen in 21:9. Archers and casters shoot sooner and more often, and many of their projectiles fly farther, at the same speed.

| | Original game | Normal | More aggressive | Brutal |
| --- | --- | --- | --- | --- |
| Distance at which they notice you, 21:9 | 35 * | 44 | 44 | **54** |
| Distance at which they notice you, 32:9 | 35 * | 60 ** | 60 ** | 60 ** |
| Pause between decisions | 0.6 s | 0.6 s | 0.24 s | **0.12 s** |
| Pause between decisions, bosses | 0.6 s | 0.6 s | 0.24 s | **0.2 s** |
| Zombie: chance to approach | 30% | 30% | 55% | **76%** |
| Skeleton: chance to attack | 75% | 75% | 84% | **91%** |
| Skeleton archer: chance to shoot | 75% | 75% | 84% | **94%** |
| Skeleton archer: wait between shots | 0.6 s | 0.6 s | 0.36 s | **0.16 s** |
| Longer enemy arrows and bolts | No | No | No | **36 types** |

<sub>Typical values from the game's tables, on the Normal difficulty. \* Estimated: the game leaves this value blank and uses its own default. \*\* The game appears to ignore players at a distance of 55 or more, so enemies in the far corners of a 32:9 screen may not react.</sub>

**The same in every level:** life, damage per hit, defence, movement speed, experience, item drops and number of enemies. Except for Radament, who shares his behaviour with the larger mummies, bosses only decide faster.

To change the level, close the game, open the program again and choose another one. All levels share the same characters.

## Risks of playing online

- **Your account can be punished.** Blizzard can suspend or permanently ban accounts that use modified game files on Battle.net. The [Blizzard End User License Agreement](https://www.blizzard.com/en-us/legal/fba4d00f-c7e4-4883-b8b9-1b4500a402ea/blizzard-end-user-license-agreement) has the rules.
- **A wider view and changed enemies are not fair to other players.**
- **The mod does not hide itself.** It does not touch the anti-cheat, the account sign-in or the licence check. The game may still connect to Battle.net when it opens, and may ask you to sign in.
- **Hiding the online buttons is a reminder, not a block.** It is up to you to choose an offline character.
- **Offline is not a guarantee either.** Blizzard does not officially support mods. You use this one at your own risk.

## What has been tested

| | Status |
| --- | --- |
| 21:9 picture (3440x1440, Steam, game version 3.4.95041) | **Confirmed in the game**, on one PC |
| More aggressive level | Played in the game, on the same PC |
| Brutal level, 21:9 | **Confirmed in the game**, on the same PC |
| 32:9 | **Not tested in the game** |
| This download | New. The mod files it makes were compared with the ones used on the test PC |

Playing with several people over a local network, playing with a controller, and Linux/Steam Deck have not been tested.

## Known limits

- **Steam version only.** The Battle.net version stores its files in another way, and the program doesn't read it.
- **Cutscenes** were recorded in 16:9, so they are shown whole, without filling the sides.
- **The character screen in 21:9** has a dark strip at each side, because the menu scenery ends there.
- **Loading screens** may briefly show the scene before it is ready, because some of the game's plain black covers are skipped along with the bars. A fix is being tested.
- **The mouse** may not reach the very edge of the screen. That limit is inside the game program, which this mod does not change.
- **With a controller**, the picture and enemies change, but the panels keep their original position.
- **One mod at a time.** The game loads a single mod, so this one does not combine with others.
- **After a game update**, the program prepares the mod again from the new files. If it no longer recognises them, it installs nothing and tells you.

## Problems?

- **The black bars are still there:** start the game with `D2R-Ultrawide.exe`, not from Steam, and choose your monitor's own resolution in the game options.
- **My characters disappeared:** the mod has its own list. Start the game from Steam to see the others.
- **Enemies are too hard:** close the game and choose **Normal**.
- **"This version of the game is not supported":** the game was probably updated. [Open an issue](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/issues) with the text of the message.

## How it works

The download has **no Blizzard files**. The program reads the originals from your installed copy, changes them in memory and saves the result as a normal mod in `mods\uwfix...`, which the game loads with its own `-mod` option. `D2R.exe`, the game's DLLs and its data files are never changed, and nothing is injected into the running game.

- **Black bars:** two small shader edits. One removes the dark fade at the sides, the other skips the solid black rectangles.
- **Panels:** new positions in the interface layout files.
- **Enemies:** new values in `monstats.txt` and, in Brutal, `missiles.txt`.

### Build it yourself

Download the code and run [`src/build.bat`](src/build.bat). It uses the compiler that already comes with Windows.

## Credits

- [Juan-Pablo-Barrientos/d2r-ultrawide](https://github.com/Juan-Pablo-Barrientos/d2r-ultrawide) (MIT): found the shader behind the side fade. That edit and the file reading follow this project.
- [rokayas/d2rl-ultrawide](https://github.com/rokayas/d2rl-ultrawide) (MIT): its notes explain the black rectangles and the enemy distance limit. No code from it is used.

The licence notices are in [THIRD-PARTY.md](THIRD-PARTY.md). This project's own code is under the [MIT licence](LICENSE).

**This is an unofficial fan project. It is not made, endorsed by or affiliated with Blizzard Entertainment.** Diablo and Diablo II: Resurrected are trademarks of Blizzard Entertainment, Inc. You need your own copy of the game. The cover is original art made for this project, not art from the game.
