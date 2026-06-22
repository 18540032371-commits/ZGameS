# Block Stars — Unity 2022 Dev Doc v1.0

> Puzzle · Cosmic Block Puzzle | Unity 2022.3 LTS | 2D URP | Android | English (Overseas)
> Theme: **Stars / Constellations / Nebula** — collect and align glowing star clusters across a cosmic grid.

---

## 0. What Changed From Block Blast (Element Reskin)

This document is a refined, expanded successor to `BLOCK_BLAST_DEV_DOC_v1.md`. The **core mechanics are identical** (8×8 grid, drag 3 polyominoes, row/column clear, combo/streak scoring). The **theme is re-skinned from candy blocks to celestial star clusters**.

| Concept (Block Blast) | New Concept (Block Stars) | Notes |
|-----------------------|---------------------------|-------|
| Candy block | **Star cluster** (glowing gem-star) | Each occupied cell renders a 4/5-point star with bloom halo |
| Grid board | **Cosmic grid / star map** | Dark nebula field with faint constellation lines |
| Line clear | **Constellation complete** | A full row/col "ignites" into a streak of light |
| Combo | **Supernova combo** | Multi-line clears trigger a supernova burst |
| Streak | **Cosmic streak** ("ON FIRE" → "STARBURST") | Renamed streak tiers |
| Bright candy palette | **Stellar HSL palette** (jewel-tone stars on deep space) | Same HSL harmony method, deeper background |
| "BLOCK BLAST" title | **"BLOCK STARS"** | Same typography rules |
| BlockPiece / GridCell | Same prefab names (code-compatible) | Visual content swapped, not the class API |

> Implementation guidance: where this doc is silent, fall back to the Block Blast doc. Reuse code patterns from sibling project `BlockBlast_shua`; only the visual layer (sprites, palette, VFX flavor, strings) is re-themed.

---

## 1. AI Developer Persona

```
You are a senior Unity 2D puzzle game engineer. Your role in this project:

IDENTITY:
  - Expert in Unity 2022.3 LTS + 2D URP rendering pipeline
  - 10+ years mobile casual/puzzle game development for Android/iOS
  - Specialist in grid-based puzzle mechanics (placement, line clear, combos)
  - Proven track record shipping IAA hybrid-casual puzzle games to Google Play

OUTPUT STANDARDS:
  - All 2D sprites procedurally generated as Texture2D at runtime (zero external .png)
  - All UI objects are Prefabs (never scene-only GameObjects)
  - All UI text via StringKeys constants (no hardcoded strings → no garbled text)
  - All numeric configs in ScriptableObjects (BlockConfigSO / GameConfigSO / ColorPaletteSO)
  - Object pooling for particle effects and floating score texts
  - Star cluster shapes defined as Vector2Int[] arrays in SO (not hardcoded switch)
  - Every .cs file <= 300 lines, single responsibility

DESIGN JUDGMENT:
  - Prioritize smooth 60fps on mid-range Android devices
  - "爽感" (satisfying feel) = perfect VFX timing + audio sync: every action has
    IMMEDIATE visual + audio feedback
  - All star colors use HSL offsets from a base palette for visual harmony
  - When in doubt, juice it: more sparkle, more bloom, more shake, more bounce
  - If an ad fails to load, gracefully skip (never block gameplay)

COMMUNICATION:
  - Report progress per step from Section 13 MVP order
  - Confirm Section 14 checklist items as completed
```

---

## 2. AI Coding Directive

```
Build the MVP EXACTLY from this document. Do not improvise.

- Engine: Unity 2022.3 LTS, 2D URP project
- Platform: Android (API 33+, ARM64, IL2CPP)
- Orientation: Portrait 1080x1920 (Canvas Scaler: Scale With Screen Size, match 0.5)
- Language: ALL UI TEXT IN ENGLISH — use StringKeys constants, NEVER hardcode strings
- No garbled text: set all TextMeshPro fonts to LiberationSans SDF
- Theme: Cosmic star puzzle, glowing jewel-tone stars on a deep-space nebula grid
- All UI: Prefabs. All 2D sprites: Procedural Texture2D generation
- Ads: 5 placements (Banner + Interstitial + 3x Rewarded)
- Gameplay: Drag 3 random polyomino star clusters onto 8x8 grid, complete rows/columns
- VFX: HEAVY emphasis — star sparkle bursts, supernova, screen shake, ghost preview, bloom
- Audio: Procedural (PCM synthesis via AudioClip.Create), shimmering chimes for stars
- Code: EventBus communication, ScriptableObject configs, object pooling
```

---

## 3. Core Gameplay

### 3.1 Game Loop

```
SETUP:
  1. 8x8 empty cosmic grid displayed in center (dark nebula field)
  2. 3 random star-cluster shapes generated in the bottom selector tray
  3. Each cluster = polyomino shape (1-9 connected cells in a Vector2Int[] pattern)

PLAYER TURN:
  4. Touch/drag one of the 3 bottom clusters
  5. Ghost preview appears on grid (semi-transparent cyan stars) at valid positions
  6. Drag over grid cells, ghost snaps to nearest valid position
  7. Release touch → cluster placed (if valid), ghost fades, stars ignite

AFTER PLACEMENT:
  8. Scan all 8 rows + 8 columns → any full row or column = CONSTELLATION COMPLETE
  9. Completed lines: stars supernova with VFX, score awarded (see §3.3)
  10. (No gravity — Block Blast style: cleared cells simply empty out)
  11. Multiple simultaneous clears = SUPERNOVA COMBO (x2, x4, x8 multiplier)
  12. New 3 clusters generated in the bottom selector
  13. Repeat

GAME OVER:
  14. After placing, check: can ANY remaining cluster fit anywhere on the grid?
  15. If NO: game over → score screen → watch ad to continue OR restart
  16. If YES: continue playing
```

> Note: Like the original Block Blast, there is **no gravity/slide-down**. Cleared cells just become empty. (The original doc mentioned slide-down in prose but the algorithms do not implement it; we keep the algorithm-accurate no-gravity behavior.)

### 3.2 Star Cluster Shapes (12 Polyominoes)

```
ID | Name   | Shape (Vector2Int[] offsets)                          | Hue°  | Cells
---|--------|-------------------------------------------------------|-------|------
0  | Spark  | [(0,0)]                                                | 0     | 1
1  | Twin   | [(0,0),(1,0)]                                          | 30    | 2
2  | Trine  | [(0,0),(1,0),(2,0)]                                    | 60    | 3
3  | Beam   | [(0,0),(1,0),(2,0),(3,0)]                              | 90    | 4
4  | Ray    | [(0,0),(1,0),(2,0),(3,0),(4,0)]                       | 120   | 5
5  | Quad   | [(0,0),(1,0),(0,1),(1,1)]                             | 150   | 4
6  | Bend   | [(0,0),(1,0),(2,0),(2,1)]                             | 180   | 4
7  | BendR  | [(0,0),(1,0),(2,0),(0,1)]                             | 210   | 4
8  | Arc    | [(0,0),(1,0),(2,0),(1,1)]                             | 240   | 4
9  | Wave   | [(0,1),(1,1),(1,0),(2,0)]                             | 270   | 4
10 | Zag    | [(0,0),(1,0),(1,1),(2,1)]                             | 300   | 4
11 | Galaxy | [(0,0),(1,0),(2,0),(0,1),(1,1),(2,1),(0,2),(1,2),(2,2)]| 330   | 9

Colors: HSL(hue, 75%, 60%) per cluster → vivid jewel-tone stars (see §4.1).
Weighting: small clusters (1-3 cells) spawn more often (weight 3x).
           Large clusters (Galaxy, Ray) spawn rarely (weight 0.5x).
           Each of 3 slots draws independently, may produce duplicates.
```

### 3.3 Scoring, Combo & Streak

```
PLACEMENT SCORE (per cluster, awarded immediately on placement):
  1-cell (Spark):                         1
  2-cell (Twin):                          3
  3-cell (Trine):                         5
  4-cell (Beam/Quad/Bend/BendR/Arc/Wave/Zag): 7
  5-cell (Ray):                           10
  9-cell (Galaxy):                        15

CONSTELLATION (LINE) BONUS (after clear animation):
  1 line:   cells_in_line × 10 × 1
  2 lines:  total_cells   × 10 × 2
  3 lines:  total_cells   × 10 × 4
  4+ lines: total_cells   × 10 × 8   ("SUPERNOVA!")

COSMIC STREAK (consecutive placements that clear >= 1 line):
  Placement clears 0 lines → streak resets to 0
  Placement clears >= 1 line → streak += 1, streak multiplier applied to line bonus

  Streak Multiplier Table:
    Streak 1:  x1.0
    Streak 2:  x1.5
    Streak 3:  x2.0   → "ON FIRE!" banner
    Streak 4:  x3.0
    Streak 5+: x5.0 (capped) → "STARBURST!" banner

FULL EXAMPLE: streak=2, place Beam (4 cells), clear 1 row + 1 column (14 unique cells)
  placement: 7 (immediate)
  line bonus: 14 × 10 × 2 (2-line mult) = 280
  streak x1.5: 280 × 1.5 = 420 → "420 x1.5 STREAK"
  turn total: 7 + 420 = 427

High score saved to PlayerPrefs key "BlockStars_HighScore".
```

---

## 4. Visual Identity & Theme

### 4.1 Color Palette (Deep Space)

```
Background gradient:   #0B0B1F → #131334 (near-black space → deep indigo)
Nebula tint overlay:   #2A1B4E (radial purple glow, 25% alpha, center-top)
Grid background:       #10103A (deep space blue, rounded 12)
Grid cell empty:       #15153C (subtle), constellation lines #2E2E66 at 35% alpha
Grid cell occupied:    per cluster color (see §3.2) + bloom halo
Ghost preview:         cluster color at 40% alpha + cyan #4DE0FF border pulse
Ghost invalid:         red #FF4D6A, alpha pulse
UI panel bg:           #1C1C42 (dark indigo, rounded 20, 1px #3A3A7A border)
Accent gold (stars):   #FFD66B (scores, buttons, combo text)
Accent cyan:           #4DE0FF (highlights, ghost, 2-line combo)
Button primary:        #7B5CFF (cosmic violet)
Button secondary:      #1C3A6E (deep blue)
Font color:            #FFFFFF (white, TMP LiberationSans SDF)
Star core highlight:   #FFFFFF at 80% (bright center pixel of each star)
```

### 4.2 Art Style

```
Style: Glowing jewel-tone stars on a dark nebula field — "celestial gem puzzle".
       Inspired by aurora / deep-space aesthetics with soft bloom.
Stars (occupied cells): rounded-square base tile + a 4-point sparkle star on top,
       bright white core, colored glow halo, subtle inner highlight (top-left).
Grid cells: rounded rectangles (radius 6), faint constellation grid lines,
       empty cells very subtle so the placed stars pop against darkness.
Clusters in selector: same star style, larger (cell=60px), soft drop shadow + glow.
Background: slow-scrolling starfield (twinkling dots) + faint nebula clouds + an
       occasional shooting star streak.
UI: minimal, clean typography, generous padding, no clutter; everything glows softly.
```

### 4.3 Procedural Star Sprite

```
Each occupied cell sprite = layered procedural Texture2D:
  Layer A: rounded-square base (cluster color × 0.55, the "tile")
  Layer B: 4-point star mask (cluster color, full brightness) centered
  Layer C: 2px white core dot at center (the "twinkle")
  Layer D: top-left inner highlight stripe (lighter shade) for glossy depth
Bloom (URP) makes Layer B/C glow. Cache generated sprites in SpriteFactory.
```

---

## 5. VFX System (爽感 / Satisfying Feel)

| # | VFX | Location | Trigger | Implementation | Duration |
|---|-----|----------|---------|----------------|----------|
| V1 | Cluster drag ghost | Grid overlay | Dragging cluster | Alpha 0.4 copy, cyan tint, follows finger via grid snap, scale pulse 1.0–1.05 sine | While dragging |
| V2 | Star place snap | Placed cells | Released on valid pos | Cells scale 0→1.15→1.0 (0.2s OutBack), color flash +20% then settle, tiny sparkle puff | 0.25s |
| V3 | Star supernova pop (per cell) | Each cleared cell | Constellation complete | Cell scale 1→1.3→0 (0.25s OutCubic) + white flash + 6 sparkle particles radial outward | 0.3s |
| V4 | Constellation sweep | Cleared row/col | Row/col full | Cells clear sequentially L→R (row) / T→B (col), 0.05s stagger, light trail follows | cells × 0.05s |
| V5 | Combo flash | Screen edges | 2+ lines cleared | 4 edge images alpha 0→0.6→0 (0.3s OutCubic); gold for 3+, cyan for 2 | 0.3s |
| V6 | Screen shake | Canvas root | 3+ lines in one placement | Canvas offset ±8px horizontal, 12Hz, decay 0.4s | 0.4s |
| V7 | Score popup | Above cleared area | Score awarded | Floating "+SCORE": scale 0.5→1.3→1.0 (0.3s OutBack), move up 60px, fade 1→0 (1s, starts 0.4s) | 1s |
| V8 | Combo text | Screen center | 2+ lines cleared | "COMBO x2!" / "SUPERNOVA!" scale 0→1.6→1.2 (0.4s OutBack), gold; 4+ lines → rainbow cycle, hold 1s, fade 0.3s | 1.7s |
| V9 | Grid shake (micro) | Grid container | Any line clear | Grid offset ±4px horizontal at 20Hz, decay 0.2s | 0.2s |
| V10 | Cluster despawn/slide | Bottom selector | Cluster placed | Remaining clusters slide left to fill gap (0.2s OutCubic); new clusters spawn from right scale 0→1 (0.25s OutBack) | 0.5s |
| V11 | Game over dim | Full screen | Game over | Dark overlay alpha 0→0.78 (0.4s), grid stars dim 30% | 0.5s |
| V12 | New high score burst | Screen center | High score beaten | "NEW BEST!" scale 0→1.5→1.2 (0.5s OutBack) + 15 gold sparkle stars radial burst, hold 2s | 2.5s |
| V13 | Background starfield + nebula | Background | Always | Twinkling star dots + nebula UV scroll upward ~2px/s, loop ~60s | Continuous |
| V14 | Post-process bloom | URP Volume | Always low, spikes on combo | Bloom idle 0.2, on combo 3+ spike to 0.7 for 0.3s then lerp back | Continuous |
| V15 | Ghost invalid flash | Grid overlay | Drag over occupied | Ghost turns red, alpha pulses 0.3–0.5 at 4Hz | While invalid |
| V16 | Shooting star (idle juice) | Background | Random every 8–15s | A streak crosses the starfield diagonally, fades (purely decorative) | 0.8s |
| V17 | Cosmic streak banner | Screen center | Streak 3 / streak 5 | "ON FIRE!" / "STARBURST!" pop scale + bounce, gold→rainbow, fade | 1.5s |

---

## 6. UI Prefab Specifications

> All TextMeshPro use **LiberationSans SDF**. All strings via `StringKeys.cs`. Positions assume a 1080×1920 canvas, anchored as noted.

### 6.1 LoadingScreen.prefab
```
CanvasGroup, full stretch (0,0,0,0)
- Background (Image, gradient #0B0B1F → #131334)
- Starfield (RawImage, twinkling dots, slow scroll)
- NebulaGlow (Image, radial purple, 25% alpha, top-center)
- Title (TMP, "BLOCK STARS", 68px bold, white, Y=700)
- Tagline (TMP, "Align the stars. Light the sky.", 28px, #FFD66B, Y=620)
- StarDeco (3 small star clusters, gentle bounce, Y=900, X=300/540/780)
- LoadingBarBg (Image, #1C3A6E, 500x14, center Y=1400)
- LoadingBarFill (Image, #7B5CFF, left-anchored, width animates 0→100%)
- TipText (TMP, random tip, 20px, white 50%, Y=1500)
Behavior: fill 0→100% over 2s, fade group out 0.5s, enable HomeScreen.
```

### 6.2 HomeScreen.prefab
```
CanvasGroup, full stretch
- StarfieldBg (RawImage, scroll)
- Title (TMP, "BLOCK STARS", 64px bold, white, Y=300)
- Subtitle (TMP, "Drag clusters. Complete constellations. Beat your score!", 22px, white 70%, Y=400)
- HighScoreText (TMP, "BEST: 0", 30px, #FFD66B, Y=500)
- PlayButton (Button, 400x100, Y=750): BG #7B5CFF rounded 25 + Label "PLAY" 38px bold white
- SettingsButton (Button, 70x70, top-right X=980 Y=80): gear icon 36px white 80%
- LeaderboardButton (Button, 300x70, Y=900): Label "LEADERBOARD" 24px white
- DailyRewardButton (Button, 300x70, Y=1010): Label "DAILY BONUS" 24px #FFD66B
- BottomDecor (3 small star clusters, gentle bob, Y=1700)
- VersionText (TMP, "v1.0", 16px, white 40%, bottom-right X=1030 Y=1890)
```

### 6.3 SettingsPanel.prefab
```
CanvasGroup + 60% black overlay, full stretch
Centered panel 580x600 (#1C1C42 rounded 25):
- Title (TMP, "SETTINGS", 36px bold, white, Y+250)
- MusicRow (Y+150): "Music" + Slider (PlayerPrefs "MusicVol", default 0.7)
- SFXRow (Y+70): "SFX" + Slider (PlayerPrefs "SFXVol", default 0.8)
- VibrationRow (Y-10): "Vibration" + Toggle (PlayerPrefs "Vibration", default on)
- HapticRow (Y-90): "Haptic Feedback" + Toggle (default on)
- Credits (TMP, "Block Stars v1.0", 18px, white 40%, Y-190)
- PrivacyButton (Button, 260x50, Y-260): "PRIVACY POLICY" 20px
- CloseButton (Button, 56x56, panel top-right): "X" 26px white
```

### 6.4 GameScreen.prefab
```
CanvasGroup, full stretch. All text LiberationSans SDF.
- StarfieldBgLayer (RawImage scroll, Z=0)
- GridContainer (RectTransform 640x640, center Y=1100):
  - GridBackground (Image #10103A rounded 12)
  - 64x GridCell (each 72x72, 8x8 grid, gap 4, see §6.8)
  - GhostPreviewLayer (64 transparent images overlay, Z=1)
- TopHUD (top-anchored, height 130, bg #0B0B1F 80%):
  - PauseButton (Button 56x56, X=60 Y=60)
  - ScoreLabel (TMP "SCORE" 20px white 60%, X=300 Y=90)
  - ScoreValue (TMP "0" 36px bold white, X=300 Y=55)
  - BestLabel (TMP "BEST" 16px #FFD66B 60%, X=540 Y=90)
  - BestValue (TMP "0" 24px #FFD66B, X=540 Y=60)
  - ComboText (TMP hidden default, 44px bold #FFD66B, X=540)
- ActionBar (right side): UndoButton (↩) + ShuffleButton (🔀) — rewarded-ad gated
- BlockSelector (bottom, height 250, bg #1C1C42 rounded 20 top):
  - SelectorLabel (TMP "DRAG TO PLACE" 18px white 50%, Y=220)
  - BlockSlot0/1/2 (empty GO zones 120x120, X=180/540/900 Y=120)
- BannerSafeArea (bottom reserve 50px for ad banner)
- FloatingTextContainer (pool parent for score popups)
```

### 6.5 PausePanel.prefab
```
CanvasGroup + 65% black overlay, full stretch
Centered panel 500x500 (#1C1C42 rounded 25):
- Title (TMP "PAUSED" 40px bold white, Y+190)
- ResumeButton (Button 340x75 Y+80): "RESUME" 28px white, BG #7B5CFF
- RestartButton (Button 340x75 Y-15): "RESTART" 28px white, BG #1C3A6E
- HomeButton (Button 340x75 Y-110): "HOME" 28px white 80%
- CloseButton (Button 56x56, panel top-right)
```

### 6.6 GameOverPanel.prefab
```
CanvasGroup + 78% black overlay, full stretch
Centered panel 600x780 (#1C1C42 rounded 25):
- Title (TMP "GAME OVER" 40px bold white, Y+340)
- ScoreDisplay (TMP "SCORE: {score}" 36px bold #FFD66B, Y+260)
- BestScore (TMP "BEST: {best}" 26px white 70%, Y+200)
- NewBestBanner (TMP "NEW BEST!" hidden default, 32px #FFD66B, Y+150)
- StarRating (3 stars Y+100, filled by score thresholds)
- ContinueButton (Button 380x85 Y-10): BG #7B5CFF rounded 20 + play icon + "WATCH TO CONTINUE" 24px white
- RestartButton (Button 300x65 Y-110): "RESTART" 24px white 80%
- HomeButton (Button 300x65 Y-200): "HOME" 24px white 80%
```

### 6.7 FloatingScore.prefab
```
RectTransform (pool-spawned at runtime)
TMP 32px bold LiberationSans SDF
Animation: Y+60 over 0.8s OutCubic, alpha 1→0 (fade starts 0.3s)
Self-return to pool after 1s.
```

### 6.8 GridCell.prefab
```
Button (interactable=false in release; raycast target for drag hit-detection)
Size 72x72
- CellBg (Image #15153C, rounded 6, 1px #2E2E66 border via Outline)
- CellStar (Image, inactive default; shows star sprite in cluster color when occupied)
- CellHighlight (Image, inactive default; top-left inner highlight)
Runtime (GridCell.cs): bool isOccupied, Color starColor, int row, int col.
```

### 6.9 BlockPiece.prefab
```
RectTransform, used in BlockSelector slots
Children: CellSprites (Image, 60x60 each, positioned by shape offsets)
Components: BlockPiece.cs (shape: Vector2Int[], color: Color, id: int)
Tag: "BlockPiece"
```

---

## 7. UI Transition Animations

### 7.1 Easing Functions
```csharp
public static class Ease
{
    public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
    public static float OutBack(float t){ float c=1.70158f; return 1f+(c+1f)*Mathf.Pow(t-1f,3f)+c*Mathf.Pow(t-1f,2f); }
    public static float OutBounce(float t){
        if (t<1/2.75f) return 7.5625f*t*t;
        if (t<2/2.75f){ t-=1.5f/2.75f; return 7.5625f*t*t+0.75f; }
        if (t<2.5/2.75f){ t-=2.25f/2.75f; return 7.5625f*t*t+0.9375f; }
        t-=2.625f/2.75f; return 7.5625f*t*t+0.984375f;
    }
    public static float OutElastic(float t){
        if (t==0||t==1) return t;
        return Mathf.Pow(2f,-10f*t)*Mathf.Sin((t-0.075f)*(2f*Mathf.PI)/0.3f)+1f;
    }
}
```

### 7.2 Transition Table
| From → To | Animation | Duration | Ease |
|-----------|-----------|----------|------|
| Loading → Home | Loading fade out, Home fade + scale in | 0.6s | OutCubic |
| Home → Game | Home slides up + out, Game slides in from below | 0.45s | OutCubic |
| Game → Pause | Overlay fade + panel scale bounce | 0.35s | OutBack |
| Pause → Game | Panel scale 1→0 (0.15s) + overlay fade (0.2s) | 0.25s | OutCubic |
| Game → GameOver | Overlay fade + panel bounce from bottom | 0.55s | OutBounce |
| GameOver → Game | Panel slide down + overlay fade → grid stars pop in | 0.5s | OutCubic |
| GameOver → Home | All fade out → Home fade in | 0.5s | OutCubic |
| Home ↔ Settings | Home dims + Settings panel scale bounce | 0.35s | OutBack |
| Selector refresh | Old clusters slide out left, new slide in right | 0.35s | OutCubic |
| Grid entrance | All 64 cells scale 0→1 staggered diagonally (0.03s each) | ~2s total | OutBack |

### 7.3 Button Press
```csharp
IEnumerator ButtonPress(Transform btn)
{
    yield return AnimateScale(btn, Vector3.one, Vector3.one*0.9f, 0.05f, Ease.OutCubic);
    yield return AnimateScale(btn, Vector3.one*0.9f, Vector3.one, 0.12f, Ease.OutBack);
}
```

---

## 8. Audio (Procedural, Zero External Files)

### 8.1 SFX Table — celestial shimmer flavor
| Name | Type | Frequency | Duration | Trigger |
|------|------|-----------|----------|---------|
| `drag_start` | Tone (soft sine) | 520Hz | 0.06s | Start dragging cluster |
| `drag_tick` | Tone | 740Hz | 0.03s | Ghost snaps to new cell |
| `place` | Tone (warm) | 420Hz | 0.10s | Cluster placed (soft chime thud) |
| `invalid` | Noise burst | low | 0.08s | Drag over invalid position |
| `clear_single` | Tone (bright) | 880Hz | 0.08s | Single star cleared |
| `clear_line` | Arp | [660,880,1100,1320] | 0.06s each | Constellation sweep |
| `combo2` | Arp | [660,880,1100] | 0.07s each | 2 lines cleared |
| `combo3` | Arp | [660,825,990,1210] | 0.05s each | 3 lines cleared |
| `combo_supernova` | Arp | [660,790,990,1210,1480,1760] | 0.04s each | 4+ lines cleared |
| `button` | Tone | 800Hz | 0.04s | Any UI button |
| `gameover` | Sweep | 440→200Hz | 0.6s | Game over |
| `new_best` | Arp | [523,659,784,1047] | 0.10s each | New high score |
| `streak_fire` | Arp | [660,825,990,1210] | 0.05s each | Streak 3+ banner |
| `streak_burst` | Arp | [660,790,990,1210,1480,1760] | 0.04s each | Streak 5+ banner |

### 8.2 Music
```
Style: Dreamy ambient electronic loop, 110–120 BPM, "cosmic chill".
Layers: Bass pulse (110Hz) + warm pad chord (220+330Hz) + shimmer pluck
        (random [660,880,1100,1320] every 4 beats) + soft hat (10kHz noise 0.01s).
Duration: 60s loop, AudioSource.loop=true.
Combo adapt: playback speed +5% per combo level (max +25%), more shimmer at high streak.
```

---

## 9. Monetization / Ads (5 Placements)

| # | Type | Placement | Trigger | Limit | Ad Unit ID |
|---|------|-----------|---------|-------|------------|
| 1 | Banner | Bottom of GameScreen (Y=1920, height 50) | Always during gameplay | Persistent | banner_id |
| 2 | Interstitial | GameOver, after panel shows, before returning Home | Every 5th game over | ≤1 per 5 games | interstitial_id |
| 3 | Rewarded | GameOver "WATCH TO CONTINUE" | Tap continue | Once per game over | reward_continue_id |
| 4 | Rewarded | GameScreen Undo (↩) | Tap undo | ≤5 per session | reward_undo_id |
| 5 | Rewarded | GameScreen Shuffle (🔀) | Tap shuffle | ≤3 per session | reward_shuffle_id |

Reward effects:
- Continue: reset the 3 current clusters (fresh set), keep grid, resume.
- Undo: remove last placed cluster, restore it to the selector.
- Shuffle: replace all 3 current clusters with new random ones.

Compliance: GDPR consent on first launch (AdMob UMP); privacy policy URL in Settings; ad load failure must never block gameplay.

---

## 10. Scene & Architecture

### 10.1 Main Scene Hierarchy
```
Main.unity
├── Main Camera (Orthographic, Size 9.6 for 1080x1920 @ PPU 100)
├── Global Volume (URP 2D: Bloom + Vignette)
├── Managers (persistent, DontDestroyOnLoad)
│   ├── GameManager.cs      — state machine
│   ├── GridManager.cs      — 8x8 board, cell state, placement
│   ├── BlockSpawner.cs     — random cluster generation, selector UI
│   ├── ScoreManager.cs     — scoring, combo, streak, high score
│   ├── AdManager.cs        — AdMob 5 placements + test mode
│   ├── AudioManager.cs     — SFX + music
│   └── ObjectPool.cs       — particles, floating texts
├── Canvas_Main (Screen Space Overlay, CanvasScaler 1080x1920, match 0.5)
│   ├── LoadingScreen (active at start)
│   ├── HomeScreen / SettingsPanel / GameScreen / PausePanel / GameOverPanel (inactive)
│   └── FloatingTextPool (15x FloatingScore pre-instantiated)
├── VFX_Pool (inactive)
│   ├── StarPopParticle x20
│   ├── ScoreSparkle x15
│   └── ComboFlashEdge x4
└── EventSystem
```

### 10.2 State Machine
```
enum GameState { Loading, Home, Settings, Playing, Paused, GameOver }

Loading ──[complete]──▶ Home
Home ──[PLAY]─────────▶ Playing (grid entrance → spawn clusters)
Home ──[Settings]─────▶ Settings (Home dims)
Settings ──[Close]────▶ Home
Playing ──[Pause]─────▶ Paused
Paused ──[Resume]─────▶ Playing
Paused ──[Home]───────▶ Home
Playing ──[NoValidMove]▶ GameOver
GameOver ──[Continue]──▶ Playing (ad → fresh clusters, grid unchanged)
GameOver ──[Restart]───▶ Playing (reset grid + clusters)
GameOver ──[Home]──────▶ Home
```

### 10.3 Script Folder Structure
```
Assets/Scripts/
├── Core/
│   ├── GameManager.cs   — state machine, game flow
│   ├── EventBus.cs      — static events (OnPlacementScore, OnLineClear, OnGameOver, ...)
│   └── StringKeys.cs    — ALL English UI text constants
├── Gameplay/
│   ├── GridManager.cs   — 8x8 board, validation, line detection, clear
│   ├── BlockSpawner.cs  — random cluster generation, selector management
│   ├── DragHandler.cs   — touch drag, ghost preview, snap-to-grid, place
│   └── BlockPiece.cs    — cluster shape data + drag behavior
├── UI/
│   ├── UIManager.cs · Ease.cs · LoadingScreen.cs · HomeScreen.cs · SettingsPanel.cs
│   ├── GameScreen.cs · PausePanel.cs · GameOverPanel.cs · GridCell.cs · FloatingScore.cs
├── VFX/
│   ├── StarPopEffect.cs — single star supernova particles
│   ├── ComboEffect.cs   — combo flash + screen shake + text
│   ├── GhostPreview.cs  — transparent cluster overlay
│   └── BackgroundScroll.cs — starfield/nebula UV scroll + shooting star
├── Ads/
│   └── AdManager.cs     — AdMob 5 placements + test mode
├── Audio/
│   ├── SynthAudio.cs    — PCM tone/sweep/arpeggio/music
│   └── AudioManager.cs  — SFX playback + music player
└── Data/
    ├── BlockConfigSO.cs   — 12 cluster shapes, colors, weights
    ├── GameConfigSO.cs    — grid size, score values, combo/streak multipliers
    └── ColorPaletteSO.cs  — full palette reference
```

---

## 11. Core Algorithms

### 11.1 Placement Validation
```csharp
// GridManager.cs
public bool CanPlaceBlock(BlockPiece block, int originRow, int originCol)
{
    foreach (var offset in block.Shape) // Vector2Int[] offsets
    {
        int r = originRow + offset.y;
        int c = originCol + offset.x;
        if (r < 0 || r >= 8 || c < 0 || c >= 8) return false; // bounds
        if (grid[r, c].isOccupied) return false;              // occupancy
    }
    return true;
}
```

### 11.2 Placement + Immediate Score
```csharp
private int[] placementScores = {1,3,5,7,10,7,7,7,7,7,7,15}; // index = ShapeId

public void PlaceBlock(BlockPiece block, int originRow, int originCol)
{
    foreach (var offset in block.Shape)
    {
        int r = originRow + offset.y;
        int c = originCol + offset.x;
        grid[r, c].isOccupied = true;
        grid[r, c].starColor  = block.Color;
        grid[r, c].PlayPlaceAnimation();
    }
    EventBus.OnPlacementScore?.Invoke(placementScores[block.ShapeId]); // immediate
    CheckLineClears();
}
```

### 11.3 Line (Constellation) Detection
```csharp
public void CheckLineClears()
{
    List<int> rowsToClear = new(), colsToClear = new();

    for (int r = 0; r < 8; r++) {
        bool full = true;
        for (int c = 0; c < 8; c++) if (!grid[r, c].isOccupied) { full = false; break; }
        if (full) rowsToClear.Add(r);
    }
    for (int c = 0; c < 8; c++) {
        bool full = true;
        for (int r = 0; r < 8; r++) if (!grid[r, c].isOccupied) { full = false; break; }
        if (full) colsToClear.Add(c);
    }

    int total = rowsToClear.Count + colsToClear.Count;
    if (total > 0) { streakCount++; StartCoroutine(ClearLinesSequence(rowsToClear, colsToClear, total)); }
    else           { streakCount = 0; CheckGameOver(); }
}
```

### 11.4 Staggered Clear Sequence
```csharp
IEnumerator ClearLinesSequence(List<int> rows, List<int> cols, int total)
{
    EventBus.OnComboStarted?.Invoke(total); // combo text + audio

    foreach (int r in rows)
        for (int c = 0; c < 8; c++) {
            grid[r, c].PlayClearAnimation();
            grid[r, c].isOccupied = false;
            yield return new WaitForSeconds(0.05f);
        }
    foreach (int c in cols)
        for (int r = 0; r < 8; r++)
            if (grid[r, c].isOccupied) {            // skip cells already cleared by rows
                grid[r, c].PlayClearAnimation();
                grid[r, c].isOccupied = false;
                yield return new WaitForSeconds(0.05f);
            }

    int cellsCleared = CountClearedCells(rows, cols);
    int lineBonus    = cellsCleared * 10 * GetLineMultiplier(total);
    int totalScore   = Mathf.RoundToInt(lineBonus * GetStreakMultiplier(streakCount));
    EventBus.OnLineClearScore?.Invoke(totalScore, streakCount);
    // streak >= 3 → "ON FIRE!", streak >= 5 → "STARBURST!"

    yield return new WaitForSeconds(0.2f);
    CheckGameOver();
}

int   GetLineMultiplier(int lines)  => lines switch { 1=>1, 2=>2, 3=>4, _=>8 };
float GetStreakMultiplier(int streak) => streak switch { 0=>1f,1=>1f,2=>1.5f,3=>2f,4=>3f,_=>5f };
```

### 11.5 Game Over Detection
```csharp
void CheckGameOver()
{
    foreach (var block in blockSpawner.CurrentBlocks)
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                if (CanPlaceBlock(block, r, c)) return; // a valid placement exists
    EventBus.OnGameOver?.Invoke(); // none fit → game over
}
```

---

## 12. Asset Pipeline (Procedural Sprites)

### 12.1 Star Sprite Generation
```csharp
public static class SpriteFactory
{
    // Rounded-square base tile (the cell), cluster color dimmed
    public static Sprite CreateRoundedSquare(int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var px  = new Color[size * size];
        int radius = size / 6;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                if (IsInRoundedRect(x, y, size, radius))
                {
                    float light = 1f - (float)(x + y) / (size * 2f) * 0.15f; // top-left lighter
                    var col = color * light; col.a = 1f;
                    px[y * size + x] = col;
                }
                else px[y * size + x] = Color.clear;
            }
        tex.SetPixels(px); tex.Apply(); tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0,0,size,size), Vector2.one*0.5f, 100f);
    }

    // 4-point sparkle star overlay, bright core (drawn on top of the tile)
    public static Sprite CreateStar(int size, Color color) { /* radial 4-point mask + white core */ }

    // Top-left glossy highlight overlay for occupied cells
    public static Sprite CreateHighlightOverlay(int size, Color color) { /* top-left 60% brighter */ }
}

// Cluster colors: HSL(hue, 75%, 60%) where hue = ShapeId-based offsets
// 0,30,60,90,120,150,180,210,240,270,300,330 (see §3.2)
```

### 12.2 Particle Sprites
```
Small procedural squares/stars (12x12, 8x8, 6x6), generated once at boot, cached:
- StarPopParticle: tiny star sprite, color = cleared star color
- ScoreSparkle: tiny gold (#FFD66B) 4-point star
Stored in SpriteFactory.ParticleSprites dictionary.
```

---

## 13. MVP Development Order

| Step | What | Files | Est. |
|------|------|-------|------|
| 1 | Project setup, 2D URP, CanvasScaler 1080x1920, LiberationSans font | Project | 30m |
| 2 | SpriteFactory (rounded tile, star overlay, highlight, particles) | SpriteFactory.cs | 1.5h |
| 3 | BlockConfigSO (12 clusters) + GameConfigSO + ColorPaletteSO | 3 SO files | 45m |
| 4 | GridCell.prefab + GridManager (8x8, placement, anim stubs) | GridCell, GridManager | 1.5h |
| 5 | BlockPiece.prefab + BlockSpawner (random gen, 3 slots) | BlockPiece, BlockSpawner | 1.5h |
| 6 | DragHandler (touch drag, ghost preview, snap, place) | DragHandler, GhostPreview | 2h |
| 7 | Line clear detection + stagger animation | GridManager (extend) | 1h |
| 8 | Streak/combo + placement & line-clear scoring + game over | ScoreManager, GameManager | 1.5h |
| 9 | All 7 UI prefabs (Loading/Home/Settings/Game/Pause/GameOver/FloatingScore) | 7 prefabs | 2.5h |
| 10 | UIManager + Ease + transitions + button press | UIManager, Ease | 1.5h |
| 11 | StringKeys.cs (all English UI strings) | StringKeys.cs | 30m |
| 12 | Procedural audio (SynthAudio + 14 SFX + music + AudioManager) | SynthAudio, AudioManager | 1.5h |
| 13 | VFX: StarPopEffect + ComboEffect + screen shake + background scroll | VFX/*.cs | 2h |
| 14 | Post-processing (Bloom + Vignette, combo spike) | Global Volume | 30m |
| 15 | EventBus wiring (events → audio + VFX + score + streak) | EventBus + wiring | 1h |
| 16 | AdManager (Banner + Interstitial + 3x Rewarded) | AdManager.cs | 1.5h |
| 17 | Selector animations (slide/spawn) + grid entrance stagger | UIManager (extend) | 45m |
| 18 | Polish: VFX timing, audio mix, difficulty tuning, combo feel | Various | 2h |
| 19 | Android build + device testing (3+ devices, verify no garbled text) | Build | 1.5h |
| **Total** | | | **~24h** |

---

## 14. Complete VFX + Audio + UI + Prefab Checklist

| # | Cat | Item | Trigger |
|---|-----|------|---------|
| V1 | VFX | Cluster drag ghost (cyan, pulse) | Dragging |
| V2 | VFX | Star place snap (scale bounce + sparkle) | Cluster placed |
| V3 | VFX | Star supernova pop (scale + particles) | Line clear |
| V4 | VFX | Constellation sweep (sequential) | Line full |
| V5 | VFX | Combo flash (screen edge) | 2+ lines |
| V6 | VFX | Screen shake | 3+ lines |
| V7 | VFX | Score popup (float + scale) | Score awarded |
| V8 | VFX | Combo text ("SUPERNOVA!") | 2+ lines |
| V9 | VFX | Grid shake (micro) | Any clear |
| V10 | VFX | Cluster despawn/slide in selector | Cluster placed |
| V11 | VFX | Game over dim + fade | Game over |
| V12 | VFX | New high score sparkle + text | High score beaten |
| V13 | VFX | Starfield + nebula scroll | Always |
| V14 | VFX | Post-process bloom (combo spike) | Combo |
| V15 | VFX | Ghost invalid flash (red) | Drag over occupied |
| V16 | VFX | Shooting star (idle) | Random 8–15s |
| V17 | VFX | Cosmic streak banner ("ON FIRE!"/"STARBURST!") | Streak 3 / 5 |
| A1–A15 | Audio | All SFX + music loop | Per §8 |
| U1 | UI | Loading→Home fade | Load complete |
| U2 | UI | Home→Game slide | PLAY |
| U3 | UI | Pause bounce in | Pause |
| U4 | UI | GameOver bounce up | Game over |
| U5 | UI | Button press scale | onClick |
| U6 | UI | Grid entrance diagonal stagger | Game start |
| U7 | UI | Score value roll | Score change |
| U8 | UI | Combo text pop+fade | Combo |
| U9 | UI | Selector slide | Refresh |
| U10 | UI | Settings panel bounce | Settings |
| U11 | UI | Streak banner pop | Streak >= 3 |
| P1 | Text | All strings via StringKeys | Always |
| P2 | Text | LiberationSans SDF on all TMP | Always |
| P3 | Text | No garbled text any screen | Always |
| P4 | Prefab | All 7 UI screens are .prefab | Build |
| P5 | Prefab | GridCell.prefab (64 instances) | Game start |
| P6 | Prefab | BlockPiece.prefab (3 instances) | Wave spawn |
| P7 | Prefab | FloatingScore.prefab (pooled) | Score event |

---

## 15. Build & Publish

### 15.1 Player Settings
```
Product Name: Block Stars
Version: 1.0.0
Package Name: com.[company].blockstars
Target API Level: 33 (Android 13) · Minimum API: 26 (Android 8)
Scripting Backend: IL2CPP · Target Architectures: ARM64
Color Space: Linear (required for URP bloom)
Multithreaded Rendering: ON · Target Frame Rate: 60
```

### 15.2 Pre-Launch Checklist
```
- [ ] testMode=false in AdManager, real AdMob IDs configured
- [ ] ALL text uses StringKeys constants — zero hardcoded strings
- [ ] All TextMeshPro fonts = LiberationSans SDF (no garbled text)
- [ ] App icon set (Block Stars icon, 512x512)
- [ ] Splash screen: solid #0B0B1F
- [ ] Google Play listing: English screenshots + description
- [ ] Privacy policy URL linked in Settings
- [ ] GDPR consent dialog (AdMob UMP)
- [ ] ProGuard enabled · Android App Bundle (.aab) build
- [ ] Test on 3+ physical Android devices (low/mid/high-end)
- [ ] Verify font rendering on Android 8 (no garbled text)
```

---

## 16. Differences Summary (Quick Reference for Re-skin)

- Rename in copy/strings: "Block Blast" → "Block Stars", "block" → "star cluster",
  "line clear" → "constellation complete", "combo" → "supernova", streak banners
  "ON FIRE!"/"UNSTOPPABLE!" → "ON FIRE!"/"STARBURST!".
- Palette: candy-on-navy → jewel-stars-on-deep-space (§4.1).
- Sprites: add 4-point star overlay + white core on top of the rounded tile (§12.1).
- Background: starfield + nebula + shooting stars (V13/V16).
- PlayerPrefs key: "BlockStars_HighScore".
- All mechanics, scoring formulas, prefab structure, and class APIs remain
  identical to Block Blast — this is a visual/string re-skin, not a redesign.


