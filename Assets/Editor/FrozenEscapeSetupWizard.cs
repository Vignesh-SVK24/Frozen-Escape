#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using FrozenEscape.CameraSystem;
using FrozenEscape.Core;
using FrozenEscape.Data;
using FrozenEscape.Enemies;
using FrozenEscape.Environment;
using FrozenEscape.Player;
using FrozenEscape.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FrozenEscape.EditorTools
{
    /// <summary>
    /// One-click Unity Editor Wizard to configure tags, generate all ScriptableObject assets,
    /// create stylized 3D prefabs & materials, and build all 6 playable scenes for Frozen Escape: Mission Santa.
    /// </summary>
    [InitializeOnLoad]
    public static class FrozenEscapeSetupWizard
    {
        private const string SO_ROOT = "Assets/ScriptableObjects";
        private const string SCENE_ROOT = "Assets/Scenes";
        private const string AUTO_UPGRADE_KEY = "FrozenEscape.StylizedSetupV2Done";

        // Winter Christmas UI Palette
        private static readonly Color UI_NavyBg = new Color(0.05f, 0.10f, 0.20f, 0.94f);
        private static readonly Color UI_FrostedBlue = new Color(0.10f, 0.21f, 0.36f, 0.88f);
        private static readonly Color UI_Crimson = new Color(0.76f, 0.14f, 0.20f, 1f);
        private static readonly Color UI_FestiveGreen = new Color(0.14f, 0.56f, 0.32f, 1f);
        private static readonly Color UI_IceBlueBtn = new Color(0.18f, 0.44f, 0.72f, 1f);
        private static readonly Color UI_SnowWhite = new Color(0.95f, 0.98f, 1f, 1f);
        private static readonly Color UI_Gold = new Color(0.96f, 0.80f, 0.28f, 1f);

        static FrozenEscapeSetupWizard()
        {
            EditorApplication.delayCall += TryAutoSetup;
        }

        private static void TryAutoSetup()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += TryAutoSetup;
                return;
            }

            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            string evilSantaPrefab = "Assets/Prefabs/Enemies/Boss_EvilSanta.prefab";
            string mainMenuPath = $"{SCENE_ROOT}/{GameConstants.Scenes.MainMenu}.unity";
            if ((File.Exists(mainMenuPath) && File.Exists(evilSantaPrefab)) || SessionState.GetBool(AUTO_UPGRADE_KEY, false))
                return;

            SessionState.SetBool(AUTO_UPGRADE_KEY, true);
            Debug.Log("[Frozen Escape] Running automatic stylized 3D project & scene upgrade...");
            BuildAllScenes();
        }

        [MenuItem("Frozen Escape/1. Configure Tags & Create Default Assets", priority = 1)]
        public static void ConfigureTagsAndAssets()
        {
            EnsureTagsExist(new[]
            {
                GameConstants.Tags.Enemy,
                GameConstants.Tags.Destructible,
                GameConstants.Tags.Ground,
                GameConstants.Tags.SafeZone
            });

            StylizedAssetFactory.EnsureAllMaterials();
            Dictionary<string, Sprite> slideSprites = StylizedAssetFactory.EnsureStorySlideSprites();
            CreateAllScriptableObjects(slideSprites);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Frozen Escape] Tags, materials, story slides, and ScriptableObjects created!");
        }

        [MenuItem("Frozen Escape/2. Build All 6 Playable Scenes (Menu + Levels 1-5)", priority = 2)]
        public static void BuildAllScenes()
        {
            ConfigureTagsAndAssets();

            List<LevelConfigSO> levels = LoadAllLevelConfigs();
            CharacterStatsSO p1Stats = AssetDatabase.LoadAssetAtPath<CharacterStatsSO>($"{SO_ROOT}/Characters/Player1_Stats.asset");
            CharacterStatsSO p2Stats = AssetDatabase.LoadAssetAtPath<CharacterStatsSO>($"{SO_ROOT}/Characters/Player2_Stats.asset");
            WeaponDataSO defaultWeapon = AssetDatabase.LoadAssetAtPath<WeaponDataSO>($"{SO_ROOT}/Weapons/CandyCaneStriker.asset");

            EnemyDataSO penguinData = AssetDatabase.LoadAssetAtPath<EnemyDataSO>($"{SO_ROOT}/Enemies/SnowPenguin_Data.asset");
            EnemyDataSO snowmanData = AssetDatabase.LoadAssetAtPath<EnemyDataSO>($"{SO_ROOT}/Enemies/Snowman_Data.asset");
            EnemyDataSO golemData = AssetDatabase.LoadAssetAtPath<EnemyDataSO>($"{SO_ROOT}/Enemies/SnowGolem_Data.asset");
            EnemyDataSO santaData = AssetDatabase.LoadAssetAtPath<EnemyDataSO>($"{SO_ROOT}/Enemies/EvilSanta_Data.asset");
            StorySequenceSO angrySantaStory = AssetDatabase.LoadAssetAtPath<StorySequenceSO>($"{SO_ROOT}/Story/Story_Level1_SantaAngry.asset");

            // Build & save reusable stylized prefabs
            GameObject snowballPrefab = StylizedAssetFactory.CreateSnowballProjectilePrefab();
            GameObject p1Prefab = StylizedAssetFactory.CreatePlayerPrefab("Player1_FrostHero", 0, p1Stats, defaultWeapon, snowballPrefab);
            GameObject p2Prefab = StylizedAssetFactory.CreatePlayerPrefab("Player2_HollyScout", 1, p2Stats, defaultWeapon, snowballPrefab);
            GameObject penguinPrefab = StylizedAssetFactory.CreateSnowPenguinPrefab(penguinData);
            GameObject snowmanPrefab = StylizedAssetFactory.CreateSnowmanPrefab(snowmanData, snowballPrefab);
            GameObject golemPrefab = StylizedAssetFactory.CreateSnowGolemPrefab(golemData);
            GameObject santaPrefab = StylizedAssetFactory.CreateEvilSantaPrefab(santaData, penguinPrefab, snowmanPrefab);
            Dictionary<string, GameObject> envPrefabs = StylizedAssetFactory.CreateEnvironmentAndCollectiblePrefabs();

            List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();

            string menuPath = $"{SCENE_ROOT}/{GameConstants.Scenes.MainMenu}.unity";
            CreateMainMenuScene(menuPath, levels);
            buildScenes.Add(new EditorBuildSettingsScene(menuPath, true));

            foreach (LevelConfigSO cfg in levels)
            {
                string scenePath = $"{SCENE_ROOT}/{cfg.SceneName}.unity";
                CreateGameplayScene(
                    scenePath, cfg, snowballPrefab, p1Prefab, p2Prefab,
                    penguinPrefab, snowmanPrefab, golemPrefab, santaPrefab,
                    envPrefabs, angrySantaStory);
                buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
            }

            EditorBuildSettings.scenes = buildScenes.ToArray();
            EditorSceneManager.OpenScene(menuPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[Frozen Escape] All 6 stylized scenes and prefabs created and added to Build Settings!");
        }

        private static void EnsureTagsExist(string[] requiredTags)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");

            foreach (string tag in requiredTags)
            {
                bool found = false;
                for (int i = 0; i < tagsProp.arraySize; i++)
                {
                    if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                    tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
                }
            }

            tagManager.ApplyModifiedProperties();
        }

        private static void CreateAllScriptableObjects(Dictionary<string, Sprite> slides)
        {
            CreateOrLoadAsset<CharacterStatsSO>($"{SO_ROOT}/Characters/Player1_Stats.asset", s =>
            {
                s.CharacterName = "Frost Hero (P1)";
                s.AccentColor = new Color(0.2f, 0.75f, 1f);
                s.MaxHealth = 100f;
                s.MaxWarmth = 100f;
                s.WalkSpeed = 6.8f;
            });

            CreateOrLoadAsset<CharacterStatsSO>($"{SO_ROOT}/Characters/Player2_Stats.asset", s =>
            {
                s.CharacterName = "Holly Scout (P2)";
                s.AccentColor = new Color(1f, 0.35f, 0.45f);
                s.MaxHealth = 100f;
                s.MaxWarmth = 100f;
                s.WalkSpeed = 6.8f;
            });

            CreateOrLoadAsset<WeaponDataSO>($"{SO_ROOT}/Weapons/CandyCaneStriker.asset", w =>
            {
                w.WeaponName = "Candy Cane Striker";
                w.MeleeDamage = 22f;
                w.MeleeRange = 2.3f;
                w.RangedDamage = 16f;
                w.ProjectileSpeed = 22f;
            });

            CreateOrLoadAsset<WeaponDataSO>($"{SO_ROOT}/Weapons/FrostBlade.asset", w =>
            {
                w.WeaponName = "Glacier Peppermint Blade";
                w.MeleeDamage = 30f;
                w.MeleeRange = 2.5f;
                w.RangedDamage = 20f;
                w.ProjectileSpeed = 25f;
            });

            CreateOrLoadAsset<EnemyDataSO>($"{SO_ROOT}/Enemies/SnowPenguin_Data.asset", e =>
            {
                e.EnemyName = "Snow Penguin";
                e.Type = EnemyType.SnowPenguin;
                e.MaxHealth = 45f;
                e.PatrolSpeed = 3.2f;
                e.ChaseSpeed = 6.0f;
                e.AttackDamage = 10f;
                e.VisionRange = 12f;
            });

            CreateOrLoadAsset<EnemyDataSO>($"{SO_ROOT}/Enemies/Snowman_Data.asset", e =>
            {
                e.EnemyName = "Evil Snowman";
                e.Type = EnemyType.Snowman;
                e.MaxHealth = 75f;
                e.PatrolSpeed = 2.5f;
                e.ChaseSpeed = 4.3f;
                e.AttackDamage = 14f;
                e.VisionRange = 14f;
                e.VisionAngle = 85f;
            });

            CreateOrLoadAsset<EnemyDataSO>($"{SO_ROOT}/Enemies/SnowGolem_Data.asset", e =>
            {
                e.EnemyName = "Snow Golem";
                e.Type = EnemyType.SnowGolem;
                e.MaxHealth = 300f;
                e.PatrolSpeed = 2.4f;
                e.ChaseSpeed = 4.2f;
                e.AttackDamage = 22f;
                e.AttackRange = 3.2f;
                e.KnockbackResistance = 0.85f;
                e.VisionRange = 20f;
            });

            CreateOrLoadAsset<EnemyDataSO>($"{SO_ROOT}/Enemies/EvilSanta_Data.asset", e =>
            {
                e.EnemyName = "Evil Santa";
                e.Type = EnemyType.EvilSanta;
                e.MaxHealth = 520f;
                e.PatrolSpeed = 3.2f;
                e.ChaseSpeed = 5.4f;
                e.AttackDamage = 24f;
                e.AttackRange = 3.2f;
                e.KnockbackResistance = 0.9f;
                e.VisionRange = 26f;
                e.VisionAngle = 180f;
            });

            slides.TryGetValue("Garden", out Sprite spGarden);
            slides.TryGetValue("SantaAngry", out Sprite spAngry);
            slides.TryGetValue("Penguins", out Sprite spPenguins);
            slides.TryGetValue("Snowmen", out Sprite spSnowmen);
            slides.TryGetValue("SnowGolem", out Sprite spGolem);
            slides.TryGetValue("EvilSanta", out Sprite spEvilSanta);
            slides.TryGetValue("Victory", out Sprite spVictory);

            StorySequenceSO s1Intro = CreateStoryAsset("Story_Level1_Intro", "Chapter 1: Santa's Christmas Garden",
                "Two players sneak into Santa's sparkling garden for a friendly winter duel...",
                "Battle each other, but watch out—your attacks can smash Santa's trees and ornaments!",
                spGarden);

            StorySequenceSO s1Angry = CreateStoryAsset("Story_Level1_SantaAngry", "CRASH! Santa Discovers the Chaos!",
                "Trees lie toppled and Christmas gifts are scattered across the snow! Heavy footsteps shake the ground...",
                "EVIL SANTA: 'WHO WRECKED MY CHRISTMAS GARDEN?! Prepare to freeze!'",
                spAngry);

            StorySequenceSO s2Intro = CreateStoryAsset("Story_Level2_Intro", "Chapter 2: Penguin Invasion",
                "Furious Evil Santa unleashes a pack of ferocious Snow Penguins into the frozen pine forest!",
                "Work together now! Collect the Gifts and Sleigh Key, stay warm by campfires, and escape!",
                spPenguins);

            StorySequenceSO s3Intro = CreateStoryAsset("Story_Level3_Intro", "Chapter 3: The Snowman Attack",
                "In the abandoned snowy village, Evil Santa awakens an army of snowball-slinging Snowmen!",
                "Watch their patrol cones, dodge falling icicles, and unlock the Sleigh!",
                spSnowmen);

            StorySequenceSO s4Intro = CreateStoryAsset("Story_Level4_Intro", "Chapter 4: Rise of the Snow Golem",
                "At the frozen mountain pass stands the towering Snow Golem—Santa's unstoppable guardian!",
                "Dodge its Frost Slam and Ice Boulders and shatter its crystal core!",
                spGolem);

            StorySequenceSO s5Intro = CreateStoryAsset("Story_Level5_Intro", "Final Chapter: Evil Santa's Frozen Kingdom",
                "Inside the dark frozen castle, Evil Santa awaits with his giant cursed candy cane and gift bombs!",
                "Defeat Evil Santa together to save Christmas and claim your festive rewards!",
                spEvilSanta);

            StorySequenceSO victoryOutro = CreateStoryAsset("Story_Victory_Outro", "Mission Santa Complete!",
                "Evil Santa is defeated! Warm golden lights sparkle across the snowy kingdom once again.",
                "Christmas Gifts, Candies, Sweets, and Winter Stars rain down in celebration!",
                spVictory);

            CreateLevelAsset(1, "Santa's Garden: The Frozen Battle", GameConstants.Scenes.Level1Garden, LevelMode.PvP_SantasGarden,
                "PvP Garden Duel! Fight your rival and watch out—breaking 6 decorations awakens Evil Santa!",
                6, 0, 0, false, 0.5f, 0.35f, new Color(0.65f, 0.80f, 0.94f), 0.008f, s1Intro, null, 2, 10, 5, 2);

            CreateLevelAsset(2, "Penguin Invasion", GameConstants.Scenes.Level2Penguins, LevelMode.Coop_SurvivalEscape,
                "Co-op Survival! Defeat Snow Penguins, collect 2 Gifts & 1 Key, stay warm, and reach the Sleigh!",
                0, 1, 2, false, 1.8f, 0.55f, new Color(0.58f, 0.74f, 0.90f), 0.011f, s2Intro, null, 3, 15, 8, 3);

            CreateLevelAsset(3, "The Snowman Attack", GameConstants.Scenes.Level3Snowmen, LevelMode.Coop_SurvivalEscape,
                "Snowy Village! Fight Evil Snowmen, collect 3 Gifts & 2 Keys, dodge icicles, and reach the Sleigh!",
                0, 2, 3, false, 2.2f, 0.72f, new Color(0.52f, 0.66f, 0.84f), 0.014f, s3Intro, null, 4, 20, 10, 3);

            CreateLevelAsset(4, "Rise of the Snow Golem", GameConstants.Scenes.Level4Golem, LevelMode.Coop_MiniBoss,
                "Mini-Boss Battle! Defeat the towering Snow Golem and board the Escape Sleigh!",
                0, 0, 0, true, 2.5f, 0.85f, new Color(0.42f, 0.58f, 0.80f), 0.016f, s4Intro, null, 5, 25, 12, 4);

            CreateLevelAsset(5, "Final Boss: Evil Santa", GameConstants.Scenes.Level5EvilSanta, LevelMode.Coop_FinalBoss,
                "Final Boss! Defeat Evil Santa across all 3 phases to win Christmas rewards!",
                0, 0, 0, true, 2.8f, 1.0f, new Color(0.24f, 0.16f, 0.30f), 0.018f, s5Intro, victoryOutro, 10, 50, 30, 5);
        }

        private static StorySequenceSO CreateStoryAsset(string fileName, string title, string line1, string line2, Sprite slideSprite)
        {
            return CreateOrLoadAsset<StorySequenceSO>($"{SO_ROOT}/Story/{fileName}.asset", seq =>
            {
                seq.SequenceId = fileName;
                seq.Slides.Clear();
                seq.Slides.Add(new StorySlide
                {
                    Title = title,
                    Speaker = "Narrator",
                    NarrativeText = line1,
                    SlideImage = slideSprite,
                    FallbackTint = new Color(0.11f, 0.21f, 0.36f, 1f)
                });
                seq.Slides.Add(new StorySlide
                {
                    Title = title,
                    Speaker = "Mission Santa",
                    NarrativeText = line2,
                    SlideImage = slideSprite,
                    FallbackTint = new Color(0.18f, 0.14f, 0.30f, 1f)
                });
            });
        }

        private static void CreateLevelAsset(
            int number, string title, string sceneName, LevelMode mode, string objective,
            int reqDeco, int reqKeys, int reqGifts, bool reqAllEnemies, float coldDrain, float snow,
            Color fogColor, float fogDensity,
            StorySequenceSO intro, StorySequenceSO outro,
            int bonusGifts, int bonusCandies, int bonusSweets, int bonusStars)
        {
            CreateOrLoadAsset<LevelConfigSO>($"{SO_ROOT}/Levels/Level{number}_{sceneName}.asset", cfg =>
            {
                cfg.LevelNumber = number;
                cfg.LevelTitle = title;
                cfg.SceneName = sceneName;
                cfg.Mode = mode;
                cfg.ObjectiveDescription = objective;
                cfg.RequiredGardenDecorationsBroken = reqDeco;
                cfg.RequiredKeysToEscape = reqKeys;
                cfg.RequiredGiftsToEscape = reqGifts;
                cfg.RequireAllEnemiesDefeated = reqAllEnemies;
                cfg.AmbientWarmthDrainPerSecond = coldDrain;
                cfg.SnowIntensity = snow;
                cfg.FogColor = fogColor;
                cfg.FogDensity = fogDensity;
                cfg.IntroStory = intro;
                cfg.OutroStory = outro;
                cfg.BonusGifts = bonusGifts;
                cfg.BonusCandies = bonusCandies;
                cfg.BonusSweets = bonusSweets;
                cfg.BonusStars = bonusStars;
            });
        }

        private static List<LevelConfigSO> LoadAllLevelConfigs()
        {
            List<LevelConfigSO> list = new List<LevelConfigSO>();
            string[] guids = AssetDatabase.FindAssets("t:LevelConfigSO", new[] { $"{SO_ROOT}/Levels" });
            foreach (string guid in guids)
            {
                LevelConfigSO cfg = AssetDatabase.LoadAssetAtPath<LevelConfigSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (cfg != null) list.Add(cfg);
            }
            list.Sort((a, b) => a.LevelNumber.CompareTo(b.LevelNumber));
            return list;
        }

        private static void CreateMainMenuScene(string scenePath, List<LevelConfigSO> levels)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EnsureEventSystem();

            GameObject gmObj = new GameObject("GameManager");
            GameManager gm = gmObj.AddComponent<GameManager>();
            SerializedObject gmSO = new SerializedObject(gm);
            SerializedProperty camLevelsProp = gmSO.FindProperty("campaignLevels");
            camLevelsProp.arraySize = levels.Count;
            for (int i = 0; i < levels.Count; i++)
            {
                camLevelsProp.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            }
            gmSO.ApplyModifiedPropertiesWithoutUndo();
            gmObj.AddComponent<AudioManager>();

            GameObject atmo = new GameObject("WinterAtmosphere");
            WinterAtmosphereController wac = atmo.AddComponent<WinterAtmosphereController>();
            wac.ApplyLevelAtmosphere(0.65f, new Color(0.55f, 0.72f, 0.92f), 0.01f);

            Canvas canvas = CreateScreenCanvas("MainMenuCanvas");
            MainMenuUI menuUI = canvas.gameObject.AddComponent<MainMenuUI>();

            RectTransform bg = CreatePanel(canvas.transform, "Background", UI_NavyBg, Vector2.zero, Vector2.one);
            RectTransform card = CreatePanel(bg, "FrostedCard", UI_FrostedBlue, new Vector2(0.14f, 0.06f), new Vector2(0.86f, 0.94f));

            TMP_Text title = CreateTMPText(card, "Title", "FROZEN ESCAPE : MISSION SANTA", 40, TextAlignmentOptions.Center, new Vector2(0.5f, 0.87f), new Vector2(860, 72));
            title.color = UI_SnowWhite;
            TMP_Text sub = CreateTMPText(card, "Subtitle", "Season 1 — 3D Winter Action-Survival Adventure", 18, TextAlignmentOptions.Center, new Vector2(0.5f, 0.79f), new Vector2(700, 32));
            sub.color = UI_Gold;

            TMP_Text rewardsText = CreateTMPText(card, "RewardsSummary", "Festive Vault", 18, TextAlignmentOptions.Center, new Vector2(0.5f, 0.72f), new Vector2(820, 40));
            Button playBtn = CreateButton(card, "PlayNewCampaign", "Play Story Campaign", new Vector2(0.5f, 0.60f), new Vector2(320, 50), UI_FestiveGreen);
            Button contBtn = CreateButton(card, "ContinueCampaign", "Continue Campaign", new Vector2(0.5f, 0.50f), new Vector2(320, 46), UI_IceBlueBtn);

            Button[] lvlButtons = new Button[5];
            for (int i = 0; i < 5; i++)
            {
                float x = 0.20f + i * 0.15f;
                lvlButtons[i] = CreateButton(card, $"Level{i + 1}Btn", $"Level {i + 1}", new Vector2(x, 0.37f), new Vector2(118, 42), new Color(0.16f, 0.28f, 0.48f));
            }

            Toggle aiToggle = CreateToggle(card, "AIPartnerToggle", "Player 2 AI Partner (Solo Mode)", new Vector2(0.5f, 0.25f), true);
            Toggle mobToggle = CreateToggle(card, "MobileToggle", "Show Mobile Touch Controls", new Vector2(0.5f, 0.18f), false);
            Button quitBtn = CreateButton(card, "QuitButton", "Quit Game", new Vector2(0.5f, 0.08f), new Vector2(190, 42), UI_Crimson);

            SerializedObject so = new SerializedObject(menuUI);
            so.FindProperty("playNewCampaignButton").objectReferenceValue = playBtn;
            so.FindProperty("continueCampaignButton").objectReferenceValue = contBtn;
            SerializedProperty lvlProp = so.FindProperty("levelSelectButtons");
            lvlProp.arraySize = 5;
            for (int i = 0; i < 5; i++) lvlProp.GetArrayElementAtIndex(i).objectReferenceValue = lvlButtons[i];
            so.FindProperty("aiPartnerToggle").objectReferenceValue = aiToggle;
            so.FindProperty("mobileControlsToggle").objectReferenceValue = mobToggle;
            so.FindProperty("rewardsSummaryText").objectReferenceValue = rewardsText;
            so.FindProperty("quitButton").objectReferenceValue = quitBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void CreateGameplayScene(
            string scenePath,
            LevelConfigSO cfg,
            GameObject snowballPrefab,
            GameObject p1Prefab,
            GameObject p2Prefab,
            GameObject penguinPrefab,
            GameObject snowmanPrefab,
            GameObject golemPrefab,
            GameObject santaPrefab,
            Dictionary<string, GameObject> envPrefabs,
            StorySequenceSO angrySantaStory)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EnsureEventSystem();

            // Snow Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "SnowGround";
            ground.tag = GameConstants.Tags.Ground;
            ground.transform.localScale = new Vector3(9f, 1f, 9f);
            ground.GetComponent<Renderer>().sharedMaterial = cfg.LevelNumber == 5 ? StylizedAssetFactory.Mats.CastleStone : StylizedAssetFactory.Mats.Snow;

            // Core Scene Managers + Snowball Object Pool + VFX Helper
            GameObject lmObj = new GameObject("LevelManager");
            LevelManager lm = lmObj.AddComponent<LevelManager>();
            lmObj.AddComponent<WinterVFXHelper>();

            SnowballPool pool = lmObj.AddComponent<SnowballPool>();
            SerializedObject poolSO = new SerializedObject(pool);
            poolSO.FindProperty("prefab").objectReferenceValue = snowballPrefab.GetComponent<SnowballProjectile>();
            poolSO.ApplyModifiedPropertiesWithoutUndo();

            GameObject atmoObj = new GameObject("WinterAtmosphere");
            WinterAtmosphereController wac = atmoObj.AddComponent<WinterAtmosphereController>();

            // Instantiate Stylized Player Prefabs
            GameObject p1Obj = (GameObject)PrefabUtility.InstantiatePrefab(p1Prefab);
            p1Obj.transform.position = new Vector3(-2.5f, 0.1f, -13f);
            GameObject p2Obj = (GameObject)PrefabUtility.InstantiatePrefab(p2Prefab);
            p2Obj.transform.position = new Vector3(2.5f, 0.1f, -13f);

            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam != null)
            {
                ThirdPersonFollowCamera camFollow = mainCam.gameObject.AddComponent<ThirdPersonFollowCamera>();
                camFollow.SetTargets(new List<Transform> { p1Obj.transform, p2Obj.transform });
            }

            // Campfires (warmth safe zones)
            InstantiateAt(envPrefabs["Campfire"], new Vector3(-13f, 0f, -4f));
            InstantiateAt(envPrefabs["Campfire"], new Vector3(13f, 0f, 6f));

            // Slippery Ice Patch
            CreateIcePatch(new Vector3(0f, 0.02f, 0f), new Vector3(11f, 0.08f, 8f));

            // Escape Sleigh
            GameObject sleighObj = InstantiateAt(envPrefabs["EscapeSleigh"], new Vector3(0f, 0f, 27f));
            EscapeSleighGate gate = sleighObj.GetComponent<EscapeSleighGate>();

            // Unique Level Environment & Enemies
            GameObject cameoSanta = null;
            if (cfg.Mode == LevelMode.PvP_SantasGarden)
            {
                BuildLevel1SantasGarden(envPrefabs, santaPrefab, out cameoSanta);
            }
            else if (cfg.LevelNumber == 2)
            {
                BuildLevel2PenguinForest(envPrefabs, penguinPrefab);
            }
            else if (cfg.LevelNumber == 3)
            {
                BuildLevel3SnowmanVillage(envPrefabs, snowmanPrefab);
            }
            else if (cfg.LevelNumber == 4)
            {
                BuildLevel4SnowGolemMountain(envPrefabs, golemPrefab);
            }
            else if (cfg.LevelNumber == 5)
            {
                BuildLevel5EvilSantaCastle(envPrefabs, santaPrefab);
            }

            SerializedObject lmSO = new SerializedObject(lm);
            lmSO.FindProperty("levelConfig").objectReferenceValue = cfg;
            lmSO.FindProperty("escapeGate").objectReferenceValue = gate;
            lmSO.FindProperty("atmosphereController").objectReferenceValue = wac;
            lmSO.FindProperty("angrySantaCameoObject").objectReferenceValue = cameoSanta;
            lmSO.FindProperty("santaAngerCutscene").objectReferenceValue = angrySantaStory;
            lmSO.ApplyModifiedPropertiesWithoutUndo();

            CreateGameplayUICanvas();

            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildLevel1SantasGarden(Dictionary<string, GameObject> env, GameObject santaPrefab, out GameObject cameoSanta)
        {
            GameObject envRoot = new GameObject("SantasGardenEnvironment");

            // Stone/snow garden pathway
            StylizedAssetFactory.AddPart(envRoot, "GardenWalkway", PrimitiveType.Cube, new Vector3(0f, 0.01f, 6f), new Vector3(4.5f, 0.04f, 38f), StylizedAssetFactory.Mats.FrostCrystal);

            // Garden fences along perimeter
            for (int z = -18; z <= 26; z += 6)
            {
                StylizedAssetFactory.AddPart(envRoot, $"FenceL_{z}", PrimitiveType.Cube, new Vector3(-22f, 0.65f, z), new Vector3(0.4f, 1.3f, 5.2f), StylizedAssetFactory.Mats.CozyWood);
                StylizedAssetFactory.AddPart(envRoot, $"FenceR_{z}", PrimitiveType.Cube, new Vector3(22f, 0.65f, z), new Vector3(0.4f, 1.3f, 5.2f), StylizedAssetFactory.Mats.CozyWood);
            }

            // Destructible Christmas Trees, Gift Boxes & Candy Cane Pillars around the garden
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                Vector3 pos = new Vector3(Mathf.Cos(angle) * 9.5f, 0f, Mathf.Sin(angle) * 9.5f);
                GameObject prefab = (i % 3 == 0) ? env["ChristmasTree"] : (i % 3 == 1 ? env["GiftBoxProp"] : env["CandyCanePillar"]);
                InstantiateAt(prefab, pos, envRoot.transform);
            }

            // Extra decorative ice sculptures & lamp posts
            StylizedAssetFactory.AddPart(envRoot, "IceSculptureCenter", PrimitiveType.Cube, new Vector3(0f, 1.1f, 8f), new Vector3(1.5f, 2.2f, 1.5f), StylizedAssetFactory.Mats.FrostCrystal);
            CreateFestiveLampPost(envRoot.transform, new Vector3(-4.5f, 0f, -6f), new Color(1f, 0.85f, 0.4f));
            CreateFestiveLampPost(envRoot.transform, new Vector3(4.5f, 0f, 14f), new Color(1f, 0.85f, 0.4f));

            // Evil Santa Cameo at the north gate (activated when garden is ruined!)
            cameoSanta = (GameObject)PrefabUtility.InstantiatePrefab(santaPrefab);
            cameoSanta.name = "AngrySantaCameo";
            cameoSanta.transform.position = new Vector3(0f, 0f, 19f);
            cameoSanta.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            EvilSantaBossAI ai = cameoSanta.GetComponent<EvilSantaBossAI>();
            if (ai != null) ai.enabled = false;
            cameoSanta.SetActive(false);
        }

        private static void BuildLevel2PenguinForest(Dictionary<string, GameObject> env, GameObject penguinPrefab)
        {
            GameObject envRoot = new GameObject("PenguinForestEnvironment");

            // Snow pine forest border
            for (int i = 0; i < 12; i++)
            {
                float side = (i % 2 == 0) ? -17f : 17f;
                float z = -14f + (i / 2) * 7.5f;
                CreateDecorativeSnowPine(envRoot.transform, new Vector3(side, 0f, z));
            }

            // Ice Cave Arch near Sleigh
            CreateIceArch(envRoot.transform, new Vector3(0f, 0f, 21f));

            // 5 Snow Penguins with patrol points
            for (int i = 0; i < 5; i++)
            {
                Vector3 pos = new Vector3(-10f + i * 5f, 0f, 6f + (i % 2) * 5f);
                GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(penguinPrefab);
                p.name = $"SnowPenguin_{i + 1}";
                p.transform.position = pos;
            }

            InstantiateAt(env["Collectible_Gift"], new Vector3(-10f, 0.8f, 3f));
            InstantiateAt(env["Collectible_Gift"], new Vector3(10f, 0.8f, 13f));
            InstantiateAt(env["Collectible_Key"], new Vector3(0f, 0.8f, 16f));
            InstantiateAt(env["Collectible_HotCocoa"], new Vector3(-6f, 0.8f, -2f));
        }

        private static void BuildLevel3SnowmanVillage(Dictionary<string, GameObject> env, GameObject snowmanPrefab)
        {
            GameObject envRoot = new GameObject("SnowmanVillageEnvironment");

            // Frozen houses & winter bridge
            CreateFrozenHouse(envRoot.transform, new Vector3(-16f, 0f, 4f));
            CreateFrozenHouse(envRoot.transform, new Vector3(16f, 0f, 12f));
            StylizedAssetFactory.AddPart(envRoot, "WinterBridge", PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(5f, 0.35f, 9f), StylizedAssetFactory.Mats.CozyWood);

            // Blizzard wind & falling icicles
            CreateBlizzardZone(new Vector3(0f, 2f, 11f), new Vector3(20f, 4f, 8f));
            CreateFallingIcicle(new Vector3(-5f, 8f, 5f));
            CreateFallingIcicle(new Vector3(5f, 8f, 9f));

            // 4 Evil Snowmen
            for (int i = 0; i < 4; i++)
            {
                GameObject s = (GameObject)PrefabUtility.InstantiatePrefab(snowmanPrefab);
                s.name = $"EvilSnowman_{i + 1}";
                s.transform.position = new Vector3(-9f + i * 6f, 0f, 10f);
            }

            InstantiateAt(env["Collectible_Gift"], new Vector3(-11f, 0.8f, 6f));
            InstantiateAt(env["Collectible_Gift"], new Vector3(11f, 0.8f, 6f));
            InstantiateAt(env["Collectible_Gift"], new Vector3(0f, 0.8f, 15f));
            InstantiateAt(env["Collectible_Key"], new Vector3(-8f, 0.8f, 19f));
            InstantiateAt(env["Collectible_Key"], new Vector3(8f, 0.8f, 19f));
            InstantiateAt(env["Collectible_Candy"], new Vector3(0f, 0.8f, -4f));
        }

        private static void BuildLevel4SnowGolemMountain(Dictionary<string, GameObject> env, GameObject golemPrefab)
        {
            GameObject envRoot = new GameObject("SnowGolemMountainArena");

            // Towering jagged ice pillars circling the arena
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 2f / 10f;
                Vector3 pos = new Vector3(Mathf.Cos(a) * 19f, 3.2f, 6f + Mathf.Sin(a) * 16f);
                GameObject pillar = StylizedAssetFactory.AddPart(envRoot, $"IcePillar_{i}", PrimitiveType.Cube, pos, new Vector3(2.2f, 6.5f, 2.2f), StylizedAssetFactory.Mats.FrostCrystal);
                pillar.transform.rotation = Quaternion.Euler(Random.Range(-8f, 8f), a * Mathf.Rad2Deg, Random.Range(-8f, 8f));
            }

            CreateBlizzardZone(new Vector3(0f, 2f, 9f), new Vector3(22f, 4f, 10f));
            CreateFallingIcicle(new Vector3(-6f, 9f, 6f));
            CreateFallingIcicle(new Vector3(6f, 9f, 10f));

            GameObject golem = (GameObject)PrefabUtility.InstantiatePrefab(golemPrefab);
            golem.name = "SnowGolemBoss";
            golem.transform.position = new Vector3(0f, 0f, 12f);
            golem.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            InstantiateAt(env["Collectible_HotCocoa"], new Vector3(-9f, 0.8f, 2f));
            InstantiateAt(env["Collectible_Candy"], new Vector3(9f, 0.8f, 2f));
        }

        private static void BuildLevel5EvilSantaCastle(Dictionary<string, GameObject> env, GameObject santaPrefab)
        {
            GameObject envRoot = new GameObject("EvilSantaCastleArena");

            // Dark Frozen Castle Walls
            StylizedAssetFactory.AddPart(envRoot, "CastleWall_L", PrimitiveType.Cube, new Vector3(-21f, 3.5f, 6f), new Vector3(2f, 7f, 46f), StylizedAssetFactory.Mats.CastleStone);
            StylizedAssetFactory.AddPart(envRoot, "CastleWall_R", PrimitiveType.Cube, new Vector3(21f, 3.5f, 6f), new Vector3(2f, 7f, 46f), StylizedAssetFactory.Mats.CastleStone);
            StylizedAssetFactory.AddPart(envRoot, "CastleWall_Back", PrimitiveType.Cube, new Vector3(0f, 4.5f, 30f), new Vector3(44f, 9f, 2f), StylizedAssetFactory.Mats.CastleStone);

            // Frozen Throne behind Evil Santa
            StylizedAssetFactory.AddPart(envRoot, "ThroneBase", PrimitiveType.Cube, new Vector3(0f, 0.6f, 20f), new Vector3(5.5f, 1.2f, 4f), StylizedAssetFactory.Mats.DarkIron);
            StylizedAssetFactory.AddPart(envRoot, "ThroneBack", PrimitiveType.Cube, new Vector3(0f, 3.0f, 21.5f), new Vector3(3.6f, 4.5f, 0.8f), StylizedAssetFactory.Mats.FrostCrystal);

            // Corrupted Crimson Lights & Broken Candy Cane Pillars
            CreateFestiveLampPost(envRoot.transform, new Vector3(-11f, 0f, 14f), new Color(1f, 0.15f, 0.2f));
            CreateFestiveLampPost(envRoot.transform, new Vector3(11f, 0f, 14f), new Color(1f, 0.15f, 0.2f));
            InstantiateAt(env["CandyCanePillar"], new Vector3(-8f, 0f, 8f), envRoot.transform);
            InstantiateAt(env["CandyCanePillar"], new Vector3(8f, 0f, 8f), envRoot.transform);
            InstantiateAt(env["GiftBoxProp"], new Vector3(-12f, 0f, 18f), envRoot.transform);
            InstantiateAt(env["GiftBoxProp"], new Vector3(12f, 0f, 18f), envRoot.transform);

            CreateBlizzardZone(new Vector3(0f, 2f, 10f), new Vector3(24f, 4f, 10f));

            GameObject boss = (GameObject)PrefabUtility.InstantiatePrefab(santaPrefab);
            boss.name = "EvilSantaFinalBoss";
            boss.transform.position = new Vector3(0f, 0f, 14f);
            boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            InstantiateAt(env["Collectible_HotCocoa"], new Vector3(-10f, 0.8f, -2f));
            InstantiateAt(env["Collectible_Candy"], new Vector3(10f, 0.8f, -2f));
        }

        private static GameObject InstantiateAt(GameObject prefab, Vector3 pos, Transform parent = null)
        {
            GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            obj.transform.position = pos;
            if (parent != null) obj.transform.SetParent(parent, true);
            return obj;
        }

        private static void CreateDecorativeSnowPine(Transform parent, Vector3 pos)
        {
            GameObject pine = new GameObject("SnowPineTree");
            pine.transform.SetParent(parent, false);
            pine.transform.position = pos;
            StylizedAssetFactory.AddPart(pine, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.8f, 0f), new Vector3(0.5f, 0.8f, 0.5f), StylizedAssetFactory.Mats.Bark);
            StylizedAssetFactory.AddPart(pine, "Leaves1", PrimitiveType.Cylinder, new Vector3(0f, 2.0f, 0f), new Vector3(2.4f, 0.7f, 2.4f), StylizedAssetFactory.Mats.PineGreen);
            StylizedAssetFactory.AddPart(pine, "SnowCap", PrimitiveType.Cylinder, new Vector3(0f, 3.0f, 0f), new Vector3(1.5f, 0.5f, 1.5f), StylizedAssetFactory.Mats.Snow);
        }

        private static void CreateIceArch(Transform parent, Vector3 pos)
        {
            GameObject arch = new GameObject("IceCaveArch");
            arch.transform.SetParent(parent, false);
            arch.transform.position = pos;
            StylizedAssetFactory.AddPart(arch, "PillarL", PrimitiveType.Cube, new Vector3(-4.5f, 2.5f, 0f), new Vector3(1.6f, 5f, 2f), StylizedAssetFactory.Mats.FrostCrystal);
            StylizedAssetFactory.AddPart(arch, "PillarR", PrimitiveType.Cube, new Vector3(4.5f, 2.5f, 0f), new Vector3(1.6f, 5f, 2f), StylizedAssetFactory.Mats.FrostCrystal);
            StylizedAssetFactory.AddPart(arch, "Span", PrimitiveType.Cube, new Vector3(0f, 5.2f, 0f), new Vector3(10.8f, 1.4f, 2.2f), StylizedAssetFactory.Mats.FrostCrystal);
        }

        private static void CreateFrozenHouse(Transform parent, Vector3 pos)
        {
            GameObject house = new GameObject("FrozenHouse");
            house.transform.SetParent(parent, false);
            house.transform.position = pos;
            StylizedAssetFactory.AddPart(house, "Walls", PrimitiveType.Cube, new Vector3(0f, 1.6f, 0f), new Vector3(4.5f, 3.2f, 4.5f), StylizedAssetFactory.Mats.CozyWood);
            StylizedAssetFactory.AddPart(house, "SnowRoof", PrimitiveType.Cube, new Vector3(0f, 3.55f, 0f), new Vector3(5.2f, 0.9f, 5.2f), StylizedAssetFactory.Mats.Snow);
            StylizedAssetFactory.AddPart(house, "Door", PrimitiveType.Cube, new Vector3(0f, 1.0f, 2.3f), new Vector3(1.1f, 2.0f, 0.15f), StylizedAssetFactory.Mats.DarkIron);
        }

        private static void CreateFestiveLampPost(Transform parent, Vector3 pos, Color glowColor)
        {
            GameObject post = new GameObject("FestiveLampPost");
            post.transform.SetParent(parent, false);
            post.transform.position = pos;
            StylizedAssetFactory.AddPart(post, "Pole", PrimitiveType.Cylinder, new Vector3(0f, 1.6f, 0f), new Vector3(0.2f, 1.6f, 0.2f), StylizedAssetFactory.Mats.DarkIron);
            StylizedAssetFactory.AddPart(post, "Lantern", PrimitiveType.Sphere, new Vector3(0f, 3.3f, 0f), Vector3.one * 0.55f, StylizedAssetFactory.Mats.GoldTrim);
            Light l = post.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = glowColor;
            l.range = 10f;
            l.intensity = 2.2f;
        }

        private static void CreateIcePatch(Vector3 pos, Vector3 scale)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "SlipperyIcePatch";
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = StylizedAssetFactory.Mats.Ice;
            go.AddComponent<SlipperyIceZone>();
        }

        private static void CreateBlizzardZone(Vector3 pos, Vector3 scale)
        {
            GameObject go = new GameObject("BlizzardWindZone");
            go.transform.position = pos;
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.size = scale;
            bc.isTrigger = true;
            go.AddComponent<BlizzardWindZone>();
        }

        private static void CreateFallingIcicle(Vector3 pos)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "FallingIcicle";
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.45f, 1.4f, 0.45f);
            go.GetComponent<Renderer>().sharedMaterial = StylizedAssetFactory.Mats.FrostCrystal;
            go.AddComponent<FallingIcicle>();
        }

        private static void CreateGameplayUICanvas()
        {
            Canvas canvas = CreateScreenCanvas("GameplayUICanvas");

            // HUD
            HUDController hud = canvas.gameObject.AddComponent<HUDController>();
            RectTransform topBanner = CreatePanel(canvas.transform, "TopObjectivePanel", UI_NavyBg, new Vector2(0.24f, 0.87f), new Vector2(0.76f, 0.99f));
            TMP_Text objText = CreateTMPText(topBanner, "ObjectiveText", "Objective", 18, TextAlignmentOptions.Center, new Vector2(0.5f, 0.68f), new Vector2(640, 36));
            TMP_Text progText = CreateTMPText(topBanner, "ProgressText", "", 15, TextAlignmentOptions.Center, new Vector2(0.5f, 0.34f), new Vector2(460, 26));
            TMP_Text pvpText = CreateTMPText(topBanner, "PvPScoreText", "", 15, TextAlignmentOptions.Center, new Vector2(0.5f, 0.12f), new Vector2(420, 24));
            pvpText.color = UI_Gold;

            RectTransform colBox = CreatePanel(canvas.transform, "CollectiblesPanel", UI_FrostedBlue, new Vector2(0.77f, 0.91f), new Vector2(0.99f, 0.99f));
            TMP_Text colText = CreateTMPText(colBox, "CollectiblesText", "Gifts: 0 | Keys: 0", 15, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(270, 44));

            RectTransform p1Box = CreatePanel(canvas.transform, "P1Card", UI_FrostedBlue, new Vector2(0.01f, 0.84f), new Vector2(0.22f, 0.99f));
            Slider p1Hp = CreateBar(p1Box, "P1_HP", new Vector2(0.5f, 0.74f), new Color(0.2f, 0.85f, 0.4f));
            Slider p1Warmth = CreateBar(p1Box, "P1_Warmth", new Vector2(0.5f, 0.45f), new Color(1f, 0.55f, 0.15f));
            TMP_Text p1Snow = CreateTMPText(p1Box, "P1_Snowballs", "P1 Snowballs: 12", 14, TextAlignmentOptions.Center, new Vector2(0.5f, 0.18f), new Vector2(210, 24));

            RectTransform p2Box = CreatePanel(canvas.transform, "P2Card", UI_FrostedBlue, new Vector2(0.01f, 0.67f), new Vector2(0.22f, 0.82f));
            Slider p2Hp = CreateBar(p2Box, "P2_HP", new Vector2(0.5f, 0.74f), UI_Crimson);
            Slider p2Warmth = CreateBar(p2Box, "P2_Warmth", new Vector2(0.5f, 0.45f), new Color(1f, 0.65f, 0.25f));
            TMP_Text p2Snow = CreateTMPText(p2Box, "P2_Snowballs", "P2 Snowballs: 12", 14, TextAlignmentOptions.Center, new Vector2(0.5f, 0.18f), new Vector2(210, 24));

            RectTransform bossRoot = CreatePanel(canvas.transform, "BossBarRoot", UI_NavyBg, new Vector2(0.24f, 0.04f), new Vector2(0.76f, 0.13f));
            TMP_Text bossName = CreateTMPText(bossRoot, "BossName", "Boss", 19, TextAlignmentOptions.Center, new Vector2(0.5f, 0.72f), new Vector2(460, 28));
            bossName.color = UI_Gold;
            Slider bossBar = CreateBar(bossRoot, "BossHP", new Vector2(0.5f, 0.30f), UI_Crimson);
            bossRoot.gameObject.SetActive(false);

            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("p1HealthBar").objectReferenceValue = p1Hp;
            hudSO.FindProperty("p1WarmthBar").objectReferenceValue = p1Warmth;
            hudSO.FindProperty("p1SnowballText").objectReferenceValue = p1Snow;
            hudSO.FindProperty("p2HealthBar").objectReferenceValue = p2Hp;
            hudSO.FindProperty("p2WarmthBar").objectReferenceValue = p2Warmth;
            hudSO.FindProperty("p2SnowballText").objectReferenceValue = p2Snow;
            hudSO.FindProperty("objectiveText").objectReferenceValue = objText;
            hudSO.FindProperty("progressText").objectReferenceValue = progText;
            hudSO.FindProperty("collectiblesText").objectReferenceValue = colText;
            hudSO.FindProperty("pvpScoreText").objectReferenceValue = pvpText;
            hudSO.FindProperty("bossBarRoot").objectReferenceValue = bossRoot.gameObject;
            hudSO.FindProperty("bossNameText").objectReferenceValue = bossName;
            hudSO.FindProperty("bossHealthBar").objectReferenceValue = bossBar;
            hudSO.ApplyModifiedPropertiesWithoutUndo();

            // Story Cutscene Panel
            StoryCutsceneUI storyUI = canvas.gameObject.AddComponent<StoryCutsceneUI>();
            RectTransform storyRoot = CreatePanel(canvas.transform, "StoryCutscenePanel", UI_NavyBg, Vector2.zero, Vector2.one);
            CanvasGroup storyCG = storyRoot.gameObject.AddComponent<CanvasGroup>();
            Image slideImg = storyRoot.gameObject.GetComponent<Image>();
            RectTransform captionBox = CreatePanel(storyRoot, "CaptionPanel", UI_NavyBg, new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.38f));
            TMP_Text sTitle = CreateTMPText(storyRoot, "StoryTitle", "Chapter", 32, TextAlignmentOptions.Center, new Vector2(0.5f, 0.90f), new Vector2(900, 56));
            sTitle.color = UI_Gold;
            TMP_Text sSpeaker = CreateTMPText(captionBox, "StorySpeaker", "Narrator", 20, TextAlignmentOptions.Left, new Vector2(0.45f, 0.80f), new Vector2(820, 32));
            sSpeaker.color = UI_Gold;
            TMP_Text sCounter = CreateTMPText(captionBox, "SlideCounter", "1 / 2", 16, TextAlignmentOptions.Right, new Vector2(0.88f, 0.80f), new Vector2(120, 28));
            TMP_Text sBody = CreateTMPText(captionBox, "StoryNarrative", "", 22, TextAlignmentOptions.TopLeft, new Vector2(0.5f, 0.45f), new Vector2(900, 110));
            Button contBtn = CreateButton(captionBox, "ContinueStory", "Continue", new Vector2(0.72f, 0.16f), new Vector2(180, 42), UI_FestiveGreen);
            Button skipBtn = CreateButton(captionBox, "SkipStory", "Skip", new Vector2(0.90f, 0.16f), new Vector2(130, 42), UI_Crimson);
            storyRoot.gameObject.SetActive(false);

            SerializedObject storySO = new SerializedObject(storyUI);
            storySO.FindProperty("panelRoot").objectReferenceValue = storyRoot.gameObject;
            storySO.FindProperty("canvasGroup").objectReferenceValue = storyCG;
            storySO.FindProperty("slideImage").objectReferenceValue = slideImg;
            storySO.FindProperty("titleText").objectReferenceValue = sTitle;
            storySO.FindProperty("speakerText").objectReferenceValue = sSpeaker;
            storySO.FindProperty("narrativeText").objectReferenceValue = sBody;
            storySO.FindProperty("slideCounterText").objectReferenceValue = sCounter;
            storySO.FindProperty("continueButton").objectReferenceValue = contBtn;
            storySO.FindProperty("skipButton").objectReferenceValue = skipBtn;
            storySO.ApplyModifiedPropertiesWithoutUndo();

            // Pause / Settings / GameOver / LevelComplete / FinalVictory Panels
            PauseMenuUI pauseUI = canvas.gameObject.AddComponent<PauseMenuUI>();
            RectTransform pauseP = CreatePanel(canvas.transform, "PausePanel", UI_NavyBg, new Vector2(0.28f, 0.16f), new Vector2(0.72f, 0.84f));
            CreateTMPText(pauseP, "PauseTitle", "PAUSED & SETTINGS", 30, TextAlignmentOptions.Center, new Vector2(0.5f, 0.88f), new Vector2(360, 44));
            Button resBtn = CreateButton(pauseP, "Resume", "Resume", new Vector2(0.5f, 0.72f), new Vector2(230, 42), UI_FestiveGreen);
            Button restBtn = CreateButton(pauseP, "Restart", "Restart Level", new Vector2(0.5f, 0.59f), new Vector2(230, 42), UI_IceBlueBtn);
            Button qualBtn = CreateButton(pauseP, "QualityCycle", "Graphics: High", new Vector2(0.5f, 0.46f), new Vector2(230, 40), UI_FrostedBlue);
            TMP_Text qualTxt = qualBtn.GetComponentInChildren<TMP_Text>();
            Toggle mobPauseToggle = CreateToggle(pauseP, "PauseMobileToggle", "Show Mobile Controls", new Vector2(0.5f, 0.32f), false);
            Button menuPBtn = CreateButton(pauseP, "MainMenu", "Main Menu", new Vector2(0.5f, 0.14f), new Vector2(230, 42), UI_Crimson);
            pauseP.gameObject.SetActive(false);

            RectTransform overP = CreatePanel(canvas.transform, "GameOverPanel", new Color(0.18f, 0.04f, 0.06f, 0.92f), new Vector2(0.3f, 0.28f), new Vector2(0.7f, 0.72f));
            CreateTMPText(overP, "OverTitle", "FROZEN OVER!", 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.78f), new Vector2(360, 50));
            Button retryBtn = CreateButton(overP, "Retry", "Try Again", new Vector2(0.5f, 0.50f), new Vector2(220, 46), UI_FestiveGreen);
            Button menuOBtn = CreateButton(overP, "MenuOver", "Main Menu", new Vector2(0.5f, 0.28f), new Vector2(220, 46), UI_Crimson);
            overP.gameObject.SetActive(false);

            RectTransform winP = CreatePanel(canvas.transform, "LevelCompletePanel", UI_NavyBg, new Vector2(0.24f, 0.24f), new Vector2(0.76f, 0.76f));
            TMP_Text winTitle = CreateTMPText(winP, "WinTitle", "LEVEL COMPLETE!", 32, TextAlignmentOptions.Center, new Vector2(0.5f, 0.80f), new Vector2(440, 48));
            winTitle.color = UI_Gold;
            TMP_Text winDetails = CreateTMPText(winP, "LevelCompleteDetails", "Ready for the next winter challenge!", 20, TextAlignmentOptions.Center, new Vector2(0.5f, 0.56f), new Vector2(540, 70));
            Button nextBtn = CreateButton(winP, "NextLevel", "Continue Story", new Vector2(0.5f, 0.26f), new Vector2(250, 48), UI_FestiveGreen);
            winP.gameObject.SetActive(false);

            RectTransform finalP = CreatePanel(canvas.transform, "CampaignVictoryPanel", UI_NavyBg, new Vector2(0.20f, 0.18f), new Vector2(0.80f, 0.82f));
            TMP_Text vRewards = CreateTMPText(finalP, "VictoryRewards", "MISSION SANTA COMPLETE!", 22, TextAlignmentOptions.Center, new Vector2(0.5f, 0.58f), new Vector2(600, 230));
            vRewards.color = UI_Gold;
            Button menuVBtn = CreateButton(finalP, "MenuVictory", "Return to Menu", new Vector2(0.5f, 0.16f), new Vector2(250, 48), UI_IceBlueBtn);
            finalP.gameObject.SetActive(false);

            SerializedObject pSO = new SerializedObject(pauseUI);
            pSO.FindProperty("pausePanel").objectReferenceValue = pauseP.gameObject;
            pSO.FindProperty("gameOverPanel").objectReferenceValue = overP.gameObject;
            pSO.FindProperty("levelCompletePanel").objectReferenceValue = winP.gameObject;
            pSO.FindProperty("campaignVictoryPanel").objectReferenceValue = finalP.gameObject;
            pSO.FindProperty("resumeButton").objectReferenceValue = resBtn;
            pSO.FindProperty("restartFromPauseButton").objectReferenceValue = restBtn;
            pSO.FindProperty("menuFromPauseButton").objectReferenceValue = menuPBtn;
            pSO.FindProperty("mobileOverlayToggle").objectReferenceValue = mobPauseToggle;
            pSO.FindProperty("qualityCycleButton").objectReferenceValue = qualBtn;
            pSO.FindProperty("qualityButtonText").objectReferenceValue = qualTxt;
            pSO.FindProperty("retryButton").objectReferenceValue = retryBtn;
            pSO.FindProperty("menuFromGameOverButton").objectReferenceValue = menuOBtn;
            pSO.FindProperty("nextLevelButton").objectReferenceValue = nextBtn;
            pSO.FindProperty("menuFromVictoryButton").objectReferenceValue = menuVBtn;
            pSO.FindProperty("levelCompleteDetailsText").objectReferenceValue = winDetails;
            pSO.FindProperty("victoryRewardsText").objectReferenceValue = vRewards;
            pSO.ApplyModifiedPropertiesWithoutUndo();

            // Mobile Controls Overlay
            MobileControlsUI mobUI = canvas.gameObject.AddComponent<MobileControlsUI>();
            RectTransform mobRoot = CreatePanel(canvas.transform, "MobileControlsRoot", new Color(0, 0, 0, 0), Vector2.zero, Vector2.one);
            RectTransform joyBg = CreatePanel(mobRoot, "JoystickBg", new Color(1, 1, 1, 0.22f), new Vector2(0.04f, 0.06f), new Vector2(0.18f, 0.28f));
            RectTransform joyHandle = CreatePanel(joyBg, "JoystickHandle", new Color(1, 1, 1, 0.65f), new Vector2(0.32f, 0.32f), new Vector2(0.68f, 0.68f));
            VirtualJoystick vj = joyBg.gameObject.AddComponent<VirtualJoystick>();
            SerializedObject vjSO = new SerializedObject(vj);
            vjSO.FindProperty("background").objectReferenceValue = joyBg;
            vjSO.FindProperty("handle").objectReferenceValue = joyHandle;
            vjSO.ApplyModifiedPropertiesWithoutUndo();

            Button mMelee = CreateButton(mobRoot, "MobMelee", "Attack", new Vector2(0.88f, 0.24f), new Vector2(105, 50), UI_Crimson);
            Button mThrow = CreateButton(mobRoot, "MobThrow", "Snowball", new Vector2(0.76f, 0.24f), new Vector2(105, 50), UI_IceBlueBtn);
            Button mJump = CreateButton(mobRoot, "MobJump", "Jump", new Vector2(0.88f, 0.11f), new Vector2(105, 50), UI_FestiveGreen);
            Button mDash = CreateButton(mobRoot, "MobDash", "Dash", new Vector2(0.76f, 0.11f), new Vector2(105, 50), UI_Gold);
            mobRoot.gameObject.SetActive(false);

            SerializedObject mSO = new SerializedObject(mobUI);
            mSO.FindProperty("controlsRoot").objectReferenceValue = mobRoot.gameObject;
            mSO.FindProperty("joystick").objectReferenceValue = vj;
            mSO.FindProperty("meleeButton").objectReferenceValue = mMelee;
            mSO.FindProperty("throwButton").objectReferenceValue = mThrow;
            mSO.FindProperty("jumpButton").objectReferenceValue = mJump;
            mSO.FindProperty("dashButton").objectReferenceValue = mDash;
            mSO.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateScreenCanvas(string name)
        {
            GameObject go = new GameObject(name);
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280, 720);
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        private static RectTransform CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static TMP_Text CreateTMPText(Transform parent, string name, string text, int size, TextAlignmentOptions align, Vector2 anchor, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = UI_SnowWhite;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = Vector2.zero;
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 sizeDelta, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            Button btn = go.AddComponent<Button>();
            go.AddComponent<UIButtonJuice>();
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = Vector2.zero;

            TMP_Text txt = CreateTMPText(go.transform, "Label", label, 18, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), sizeDelta);
            txt.color = UI_SnowWhite;
            return btn;
        }

        private static Toggle CreateToggle(Transform parent, string name, string label, Vector2 anchor, bool defaultVal)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(380, 32);

            RectTransform bg = CreatePanel(go.transform, "Box", new Color(0.20f, 0.32f, 0.50f), new Vector2(0, 0.1f), new Vector2(0.08f, 0.9f));
            RectTransform check = CreatePanel(bg, "Checkmark", UI_FestiveGreen, new Vector2(0.15f, 0.15f), new Vector2(0.85f, 0.85f));
            CreateTMPText(go.transform, "Label", label, 17, TextAlignmentOptions.Left, new Vector2(0.58f, 0.5f), new Vector2(320, 30));

            Toggle toggle = go.AddComponent<Toggle>();
            toggle.targetGraphic = bg.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = defaultVal;
            return toggle;
        }

        private static Slider CreateBar(Transform parent, string name, Vector2 anchor, Color fillColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(230, 18);

            CreatePanel(go.transform, "Background", new Color(0, 0, 0, 0.55f), Vector2.zero, Vector2.one);
            RectTransform fillArea = CreatePanel(go.transform, "FillArea", new Color(0, 0, 0, 0), new Vector2(0.02f, 0.12f), new Vector2(0.98f, 0.88f));
            RectTransform fill = CreatePanel(fillArea, "Fill", fillColor, Vector2.zero, Vector2.one);

            Slider s = go.AddComponent<Slider>();
            s.fillRect = fill;
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = 1f;
            s.interactable = false;
            return s;
        }

        private static T CreateOrLoadAsset<T>(string path, System.Action<T> configure) where T : ScriptableObject
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            configure?.Invoke(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
#endif
