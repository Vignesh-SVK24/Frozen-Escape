# Frozen Escape : Mission Santa (Season 1)

A 3D stylized winter action-survival adventure built in **Unity 6 (`6000.6.7f1`)** using the **Universal Render Pipeline (URP)** and **Unity Input System**.

---

## Game Overview

Two players sneak into Santa's sparkling Christmas garden for a playful battle—accidentally smashing trees, ornaments, and gift boxes. Furious, Santa transforms into **Evil Santa** and unleashes his winter army across a **5-level story campaign**:

1. **Level 1 — Santa's Garden: The Frozen Battle** (`Level1_SantasGarden.unity`):
   - Playful PvP duel between Player 1 and Player 2 inside Santa's decorated Christmas garden.
   - Tracks P1 vs P2 knockouts and HP to determine the **Garden Battle Winner** (`DetermineLevel1WinnerSummary`).
   - Destroying 6 Christmas decorations (`DestructibleProp`) triggers the **Angry Santa** discovery cutscene and unlocks the Escape Sleigh to begin the co-op survival mission.
2. **Level 2 — Penguin Invasion** (`Level2_SnowPenguins.unity`):
   - Co-op survival in a snow-covered pine forest with a frozen ice lake.
   - Fight **Snow Penguins** (belly-slide dashes & icy snowball spits), collect Gifts & Key, warm up at campfires, and reach the Escape Sleigh.
3. **Level 3 — The Snowman Attack** (`Level3_SnowmenFortress.unity`):
   - Snowy village with frozen houses, winter bridge, blizzard wind zone, and falling icicles.
   - Evade or battle patrolling **Evil Snowmen** (vision cones + ranged snowballs + melee slaps).
4. **Level 4 — Rise of the Snow Golem** (`Level4_SnowGolemCavern.unity`):
   - Frozen mountain arena ringed by jagged ice pillars.
   - Mini-boss battle against the towering **Snow Golem** (Frost Slam AOE + Ice Boulder throws + Boss Health Bar).
5. **Level 5 — Final Boss: Evil Santa** (`Level5_EvilSantaBoss.unity`):
   - Dark frozen castle arena with corrupted decorations and frozen throne.
   - 3-phase final boss battle against **Evil Santa** (Cursed Candy-Cane melee, exploding Gift Bombs, Sleigh Charge, Minion Summons).
   - Defeating Evil Santa triggers victory fireworks, a cinematic celebration, and festive Christmas rewards (Gifts, Candies, Sweets, Stars).

---

## Project Structure

```text
Assets/
├── Art/
│   ├── Materials/         # URP winter, ice, crimson, fur, gold, and emissive materials
│   ├── Models/            # Drop custom .fbx / .glb 3D models here
│   ├── StorySlides/       # Story cutscene PNG sprites (temporary placeholders included)
│   └── Textures/
├── Audio/
│   ├── BGM/               # Custom music tracks
│   └── SFX/               # Custom combat & winter sound effects
├── Editor/
│   ├── FrozenEscapeSetupWizard.cs   # One-click asset & 6-scene builder
│   └── StylizedAssetFactory.cs      # URP material, story slide & prefab factory
├── Prefabs/
│   ├── Characters/        # Player1_FrostHero, Player2_HollyScout
│   ├── Collectibles/      # Gift, Key, Candy, HotCocoa pickups
│   ├── Enemies/           # SnowPenguin, Snowman, SnowGolem, Boss_EvilSanta
│   ├── Environment/       # ChristmasTree, GiftBox, CandyCanePillar, Campfire, EscapeSleigh
│   ├── Projectiles/       # SnowballProjectile (pooled)
│   ├── UI/
│   └── VFX/
├── Scenes/                # MainMenu + Level1..Level5
├── ScriptableObjects/     # Modular Characters, Weapons, Enemies, Story, Levels
└── Scripts/
    ├── Camera/            # ThirdPersonFollowCamera
    ├── Collectibles/      # CollectibleItem
    ├── Core/              # GameManager, LevelManager, GameEvents, AudioManager, SaveSystem, SnowballPool, ProceduralAudioBank, ProceduralCharacterAnimator, IDamageable
    ├── Data/              # ScriptableObject schemas for future seasons
    ├── Enemies/           # EnemyBase, EnemyVision, SnowPenguinAI, SnowmanAI, SnowGolemAI, EvilSantaBossAI, BossProjectile
    ├── Environment/       # CampfireZone, SlipperyIceZone, BlizzardWindZone, FallingIcicle, DestructibleProp, EscapeSleighGate, WinterAtmosphereController, WinterVFXHelper
    ├── Player/            # PlayerController, PlayerInputHandler, PlayerCombat, PlayerWarmth, PlayerPartnerAI, SnowballProjectile
    └── UI/                # HUDController, StoryCutsceneUI, MainMenuUI, PauseMenuUI, MobileControlsUI, VirtualJoystick, WorldHealthBar, UIButtonJuice
```

---

## Controls (PC & Mobile)

### Player 1 (PC)
- **Move**: `W A S D` (or Gamepad 1 Left Stick)
- **Jump / Dash**: `Space` / `Left Shift`
- **Melee Combo / Snowball**: `J` or Left Mouse / `K` or Right Mouse
- **Pause & Settings**: `Esc`

### Player 2 (Local 2-Player or AI Partner)
- **Move**: `Arrow Keys` (or Gamepad 2 Left Stick)
- **Jump / Dash**: `Right Shift` / `Right Ctrl` or `/`
- **Melee Combo / Snowball**: `Enter` or `Numpad 1` / `.` or `Numpad 2`
- *Solo Mode*: Enable **Player 2 AI Partner (Solo Mode)** on the Main Menu; Player 2 fights alongside you (or spars in Level 1) and yields automatically if human P2 keys are pressed.

### Mobile (Android / Touch)
- Virtual Joystick + **Attack**, **Snowball**, **Jump**, and **Dash** buttons appear automatically on mobile devices or when **Show Mobile Touch Controls** is enabled in the Menu or Pause screen.

---

## Development & Scene Rebuild Instructions

1. Open the project in **Unity 6 (`6000.6.7f1`)**.
2. If TextMeshPro asks to import resources, select **`Window -> TextMeshPro -> Import TMP Essential Resources`**.
3. Run the Editor wizard from the top menu bar:
   - **`Frozen Escape -> 1. Configure Tags & Create Default Assets`**
   - **`Frozen Escape -> 2. Build All 6 Playable Scenes (Menu + Levels 1-5)`**
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

---

## Asset Installation Instructions (Upgrading Models, Art & Audio)

- **3D Character & Enemy Models (`.fbx` / `.glb`)**:
  1. Place models into `Assets/Art/Models/`.
  2. Open the target prefab in `Assets/Prefabs/Characters/` or `Assets/Prefabs/Enemies/`.
  3. Replace the child **`VisualModel`** hierarchy with your rigged model while keeping the root colliders and gameplay scripts intact.
  4. Animator parameter names expected by scripts: `Speed` (float), `IsGrounded` (bool), `IsDashing` (bool), `ComboIndex` (int), `Phase` (int), `Attack`, `Throw`, `Hit`, `Die` (triggers).
- **Story Cutscene Artwork**:
  - Replace the placeholder PNGs in `Assets/Art/StorySlides/` (imported as `Sprite (2D and UI)`) or assign new sprites in `Assets/ScriptableObjects/Story/*.asset`.
- **Audio Clips**:
  - Place `.wav`/`.ogg`/`.mp3` files in `Assets/Audio/BGM/` or `Assets/Audio/SFX/` and assign them in `Assets/ScriptableObjects/` (`LevelConfigSO`, `WeaponDataSO`, `EnemyDataSO`, `CollectibleDataSO`).

---

## Known Limitations

- Characters, Evil Santa, enemies, and level props currently use **modular stylized multi-part 3D placeholder assemblies** built from Unity primitives + URP materials until custom rigged `.fbx`/`.glb` character art is imported.
- Story slide images and combat/wind audio currently use **procedural placeholder sprites and synthesized fallback `AudioClip`s** (`ProceduralAudioBank`) when custom art/audio assets are not assigned.
- Enemy navigation uses `NavMeshAgent` automatically when a `NavMesh` is baked, falling back to direct ground steering on unbaked prototype scenes.
- Runtime playtesting of all 5 scenes end-to-end inside Unity Editor Play Mode should be verified interactively by the user after importing TMP Essential Resources and regenerating scenes.
