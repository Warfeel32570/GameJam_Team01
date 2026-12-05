# GameJam Team 01

24-hour game jam project. Theme: *Everyone pretend that nothing happened.*

- Engine: Unity **6000.3.24f1** (Universal 2D, URP)
- Build: Windows
- Tasks: [Jira board GJT1](https://roadtohokage.atlassian.net/jira/software/projects/GJT1/boards/69)

## Team

| Role | People |
|---|---|
| Developers | Eugenia, Anhelina, Marcin, Daniil |
| Artists | Aleksandra, Anatol |

## Open the project

1. Install [Git LFS](https://git-lfs.com) once and run `git lfs install`. Art, audio and fonts are stored in LFS.
2. Clone the repo and switch to your branch.
3. Unity Hub → **Add** → **Add project from disk** → pick the `GameJam_Team01` folder → open it with **6000.3.24f1**. The first import takes a few minutes.

## Art

| What | Put it in | Import settings (automatic) |
|---|---|---|
| Pixel art: characters, NPCs, tiles, props, items, UI, effects | `Assets/Art/Characters`, `Tiles`, `Props`, `Items`, `UI`, `FX` | 32 px per unit, Point filter, no compression |
| Cutscene illustrations | `Assets/Cutscenes` | smooth (Bilinear), high-quality compression |

- One tile is **32×32 px**. The camera shows **640×360** art pixels (20 × 11¼ tiles) and scales them ×2 for 720p and ×3 for 1080p.
- Export PNG. Each image comes in as one sprite covering the whole picture. For a sprite sheet, open the **Sprite Editor** and slice it (Grid By Cell Size, 32×32 for tiles).
- The folder settings apply when a file is first added. A file added elsewhere and moved in later keeps its old settings: select it, click the preset icon at the top of the Inspector and pick **PixelArt** or **Illustration**.

## Scenes

- `Assets/Scenes/Sandbox/Sandbox_<Name>.unity` is your own test scene. Open only your own.
- New scene: **File → New Scene → Lit 2D (URP)**. It already has the pixel-perfect camera (32 PPU, 640×360) and a Global Light 2D.
- Location scenes are added once the design is final. Only one person edits a scene at a time.

## Sorting layers (back to front)

| Layer | Use |
|---|---|
| Ground | floor and ground tiles |
| Decor | rugs, shadows, details lying on the ground |
| Default | characters, NPCs and props, sorted by Y (lower on screen is drawn in front) |
| Above | tree tops, roofs, anything the player walks behind |
| FX | effects on top of everything |

Characters and tall props: put the root object at the feet and add a **Sorting Group**, so they sort by their feet.

## Branches

| Branch | Use |
|---|---|
| `Eugenia`, `Anhelina`, `Marcin`, `Daniil` | your own work |
| `dev` | shared build, everyone merges here through a pull request |
| `main` | final build only, one merge at the end |

1. Work on your own branch and commit often.
2. Before a pull request, merge `dev` into your branch and check that the project opens and plays.
3. Open a pull request from your branch into `dev`.
4. `dev` goes into `main` once, for the final build.
