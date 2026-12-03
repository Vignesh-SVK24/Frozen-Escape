#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using FrozenEscape.Collectibles;
using FrozenEscape.Core;
using FrozenEscape.Data;
using FrozenEscape.Enemies;
using FrozenEscape.Environment;
using FrozenEscape.Player;
using FrozenEscape.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.EditorTools
{
    /// <summary>
    /// Creates URP stylized materials, temporary winter story slide sprites, and reusable
    /// multi-part stylized 3D prefabs for Characters, Enemies, Evil Santa, Environment, and Collectibles.
    /// </summary>
    public static class StylizedAssetFactory
    {
        private const string MAT_DIR = "Assets/Art/Materials";
        private const string SLIDE_DIR = "Assets/Art/StorySlides";
        private const string PREFAB_DIR = "Assets/Prefabs";

        public static class Mats
        {
            public static Material Snow;
            public static Material Ice;
            public static Material FrostCrystal;
            public static Material PineGreen;
            public static Material Bark;
            public static Material CrimsonCoat;
            public static Material SantaFur;
            public static Material GoldTrim;
            public static Material DarkIron;
            public static Material GlowRed;
            public static Material GlowBlue;
            public static Material CandyRed;
            public static Material CandyWhite;
            public static Material CozyWood;
            public static Material CastleStone;
            public static Material HeroBlue;
            public static Material HeroCrimson;
            public static Material SkinTone;
            public static Material PenguinBody;
            public static Material OrangeBeak;
            public static Material Ember;
        }

        public static void EnsureAllMaterials()
        {
            Directory.CreateDirectory(MAT_DIR);
            Mats.Snow = GetOrCreateMat("Mat_Snow", new Color(0.90f, 0.95f, 1.0f), 0.15f, 0f);
            Mats.Ice = GetOrCreateMat("Mat_Ice", new Color(0.55f, 0.88f, 1.0f), 0.88f, 0.1f);
            Mats.FrostCrystal = GetOrCreateMat("Mat_FrostCrystal", new Color(0.40f, 0.78f, 0.98f), 0.85f, 0.15f, new Color(0.15f, 0.45f, 0.75f));
            Mats.PineGreen = GetOrCreateMat("Mat_PineGreen", new Color(0.10f, 0.42f, 0.22f), 0.2f, 0f);
            Mats.Bark = GetOrCreateMat("Mat_Bark", new Color(0.36f, 0.22f, 0.12f), 0.1f, 0f);
            Mats.CrimsonCoat = GetOrCreateMat("Mat_CrimsonCoat", new Color(0.62f, 0.08f, 0.12f), 0.35f, 0.05f);
            Mats.SantaFur = GetOrCreateMat("Mat_SantaFur", new Color(0.96f, 0.96f, 0.98f), 0.1f, 0f);
            Mats.GoldTrim = GetOrCreateMat("Mat_GoldTrim", new Color(0.95f, 0.76f, 0.22f), 0.78f, 0.85f, new Color(0.25f, 0.18f, 0.02f));
            Mats.DarkIron = GetOrCreateMat("Mat_DarkIron", new Color(0.14f, 0.16f, 0.22f), 0.65f, 0.8f);
            Mats.GlowRed = GetOrCreateMat("Mat_GlowRed", new Color(1f, 0.15f, 0.2f), 0.6f, 0f, new Color(1.8f, 0.15f, 0.2f));
            Mats.GlowBlue = GetOrCreateMat("Mat_GlowBlue", new Color(0.25f, 0.85f, 1f), 0.7f, 0f, new Color(0.35f, 1.3f, 1.8f));
            Mats.CandyRed = GetOrCreateMat("Mat_CandyRed", new Color(0.92f, 0.14f, 0.18f), 0.6f, 0f);
            Mats.CandyWhite = GetOrCreateMat("Mat_CandyWhite", new Color(0.98f, 0.97f, 0.99f), 0.5f, 0f);
            Mats.CozyWood = GetOrCreateMat("Mat_CozyWood", new Color(0.46f, 0.29f, 0.16f), 0.2f, 0f);
            Mats.CastleStone = GetOrCreateMat("Mat_CastleStone", new Color(0.22f, 0.25f, 0.34f), 0.25f, 0.05f);
            Mats.HeroBlue = GetOrCreateMat("Mat_HeroBlue", new Color(0.16f, 0.56f, 0.90f), 0.35f, 0.05f);
            Mats.HeroCrimson = GetOrCreateMat("Mat_HeroCrimson", new Color(0.86f, 0.22f, 0.32f), 0.35f, 0.05f);
            Mats.SkinTone = GetOrCreateMat("Mat_SkinTone", new Color(0.95f, 0.78f, 0.66f), 0.25f, 0f);
            Mats.PenguinBody = GetOrCreateMat("Mat_PenguinBody", new Color(0.14f, 0.18f, 0.28f), 0.4f, 0.05f);
            Mats.OrangeBeak = GetOrCreateMat("Mat_OrangeBeak", new Color(0.98f, 0.55f, 0.12f), 0.45f, 0f);
            Mats.Ember = GetOrCreateMat("Mat_Ember", new Color(1f, 0.45f, 0.1f), 0.4f, 0f, new Color(1.6f, 0.65f, 0.12f));
        }

        private static Material GetOrCreateMat(string name, Color baseColor, float smoothness, float metallic, Color emission = default)
        {
            string path = $"{MAT_DIR}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            else mat.color = baseColor;

            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

            if (emission != default && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission);
            }

            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Dictionary<string, Sprite> EnsureStorySlideSprites()
        {
            Directory.CreateDirectory(SLIDE_DIR);
            Dictionary<string, Sprite> slides = new Dictionary<string, Sprite>();

            slides["Garden"] = CreatePlaceholderStorySlide("Slide_Garden", new Color(0.08f, 0.22f, 0.36f), new Color(0.15f, 0.55f, 0.32f), new Color(0.95f, 0.85f, 0.35f));
            slides["SantaAngry"] = CreatePlaceholderStorySlide("Slide_SantaAngry", new Color(0.28f, 0.05f, 0.08f), new Color(0.65f, 0.10f, 0.15f), new Color(1f, 0.25f, 0.25f));
            slides["Penguins"] = CreatePlaceholderStorySlide("Slide_Penguins", new Color(0.07f, 0.18f, 0.32f), new Color(0.20f, 0.45f, 0.72f), new Color(0.70f, 0.92f, 1f));
            slides["Snowmen"] = CreatePlaceholderStorySlide("Slide_Snowmen", new Color(0.10f, 0.16f, 0.28f), new Color(0.35f, 0.55f, 0.75f), new Color(0.92f, 0.96f, 1f));
            slides["SnowGolem"] = CreatePlaceholderStorySlide("Slide_SnowGolem", new Color(0.06f, 0.14f, 0.26f), new Color(0.22f, 0.62f, 0.86f), new Color(0.45f, 0.92f, 1f));
            slides["EvilSanta"] = CreatePlaceholderStorySlide("Slide_EvilSanta", new Color(0.18f, 0.04f, 0.10f), new Color(0.55f, 0.08f, 0.16f), new Color(1f, 0.18f, 0.25f));
            slides["Victory"] = CreatePlaceholderStorySlide("Slide_Victory", new Color(0.08f, 0.24f, 0.20f), new Color(0.95f, 0.75f, 0.25f), new Color(1f, 0.95f, 0.75f));

            AssetDatabase.Refresh();
            foreach (string key in new List<string>(slides.Keys))
            {
                string path = $"{SLIDE_DIR}/Slide_{key}.png";
                slides[key] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return slides;
        }

        private static Sprite CreatePlaceholderStorySlide(string fileName, Color skyTop, Color horizon, Color accent)
        {
            string path = $"{SLIDE_DIR}/{fileName}.png";
            if (!File.Exists(path))
            {
                const int w = 512;
                const int h = 288;
                Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                Color[] pixels = new Color[w * h];

                for (int y = 0; y < h; y++)
                {
                    float ny = (float)y / h;
                    Color rowColor = Color.Lerp(horizon, skyTop, ny);
                    for (int x = 0; x < w; x++)
                    {
                        float nx = (float)x / w;
                        // Snowy hills silhouette at bottom
                        float hill = 0.22f + 0.06f * Mathf.Sin(nx * Mathf.PI * 3f) + 0.03f * Mathf.Cos(nx * Mathf.PI * 7f);
                        Color c = rowColor;
                        if (ny < hill)
                        {
                            c = Color.Lerp(new Color(0.80f, 0.90f, 0.98f), Color.white, ny / Mathf.Max(0.01f, hill));
                        }
                        else
                        {
                            // Moon/glowing aura in upper center
                            float dist = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.5f, 0.68f));
                            if (dist < 0.12f) c = Color.Lerp(accent, c, dist / 0.12f);

                            // Deterministic snowflakes
                            int hash = (x * 73856093) ^ (y * 19349663);
                            if ((hash & 1023) == 0) c = Color.white;
                        }

                        // Subtle frame border
                        if (x < 6 || x >= w - 6 || y < 6 || y >= h - 6)
                        {
                            c = Color.Lerp(c, accent, 0.65f);
                        }

                        pixels[y * w + x] = c;
                    }
                }

                tex.SetPixels(pixels);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.SaveAndReimport();
                }
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        public static GameObject CreateSnowballProjectilePrefab()
        {
            string path = $"{PREFAB_DIR}/Projectiles/SnowballProjectile.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject root = new GameObject("SnowballProjectile");
            AddPart(root, "Visual", PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.36f, Mats.Snow);

            TrailRenderer tr = root.AddComponent<TrailRenderer>();
            tr.time = 0.22f;
            tr.startWidth = 0.26f;
            tr.endWidth = 0.02f;
            tr.startColor = new Color(0.75f, 0.94f, 1f, 0.8f);
            tr.endColor = new Color(0.75f, 0.94f, 1f, 0f);
            tr.sharedMaterial = Mats.GlowBlue;

            SnowballProjectile sb = root.AddComponent<SnowballProjectile>();
            SerializedObject so = new SerializedObject(sb);
            so.FindProperty("trail").objectReferenceValue = tr;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, path);
        }

        public static GameObject CreatePlayerPrefab(string name, int index, CharacterStatsSO stats, WeaponDataSO weapon, GameObject snowballPrefab)
        {
            string path = $"{PREFAB_DIR}/Characters/{name}.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            Material coatMat = index == 0 ? Mats.HeroBlue : Mats.HeroCrimson;
            Color ringColor = index == 0 ? new Color(0.2f, 0.85f, 1f) : new Color(1f, 0.3f, 0.42f);

            GameObject root = new GameObject(name);
            root.tag = GameConstants.Tags.Player;
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 1.0f, 0f);
            cc.height = 2.0f;
            cc.radius = 0.45f;

            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(root.transform, false);

            // Legs & winter boots
            AddPart(visual, "Boot_L", PrimitiveType.Cube, new Vector3(-0.18f, 0.20f, 0.04f), new Vector3(0.20f, 0.40f, 0.30f), Mats.DarkIron);
            AddPart(visual, "Boot_R", PrimitiveType.Cube, new Vector3(0.18f, 0.20f, 0.04f), new Vector3(0.20f, 0.40f, 0.30f), Mats.DarkIron);
            // Parka Torso & Fur Trim
            AddPart(visual, "ParkaTorso", PrimitiveType.Capsule, new Vector3(0f, 0.90f, 0f), new Vector3(0.72f, 0.56f, 0.56f), coatMat);
            AddPart(visual, "FurHem", PrimitiveType.Cylinder, new Vector3(0f, 0.50f, 0f), new Vector3(0.76f, 0.09f, 0.60f), Mats.SantaFur);
            // Cozy Scarf
            AddPart(visual, "Scarf", PrimitiveType.Cylinder, new Vector3(0f, 1.32f, 0f), new Vector3(0.56f, 0.10f, 0.56f), Mats.GoldTrim);
            AddPart(visual, "ScarfTail", PrimitiveType.Cube, new Vector3(0.18f, 1.15f, -0.26f), new Vector3(0.16f, 0.36f, 0.10f), Mats.GoldTrim);
            // Head, Eyes & Winter Beanie
            AddPart(visual, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.62f, 0f), new Vector3(0.48f, 0.48f, 0.48f), Mats.SkinTone);
            AddPart(visual, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.10f, 1.65f, 0.21f), Vector3.one * 0.07f, Mats.DarkIron);
            AddPart(visual, "Eye_R", PrimitiveType.Sphere, new Vector3(0.10f, 1.65f, 0.21f), Vector3.one * 0.07f, Mats.DarkIron);
            AddPart(visual, "Beanie", PrimitiveType.Sphere, new Vector3(0f, 1.76f, -0.02f), new Vector3(0.52f, 0.38f, 0.52f), coatMat);
            AddPart(visual, "PomPom", PrimitiveType.Sphere, new Vector3(0f, 1.98f, -0.04f), Vector3.one * 0.16f, Mats.SantaFur);
            // Left Arm & Mitten
            AddPart(visual, "Arm_L", PrimitiveType.Capsule, new Vector3(-0.46f, 0.95f, 0.05f), new Vector3(0.18f, 0.32f, 0.18f), coatMat);
            AddPart(visual, "Mitten_L", PrimitiveType.Sphere, new Vector3(-0.46f, 0.68f, 0.10f), Vector3.one * 0.18f, Mats.SantaFur);

            // Right Arm Pivot + Held Candy Cane Striker
            GameObject weaponPivot = new GameObject("WeaponPivot");
            weaponPivot.transform.SetParent(visual.transform, false);
            weaponPivot.transform.localPosition = new Vector3(0.45f, 1.05f, 0.05f);
            AddPart(weaponPivot, "Arm_R", PrimitiveType.Capsule, new Vector3(0f, -0.10f, 0.05f), new Vector3(0.18f, 0.30f, 0.18f), coatMat);
            AddPart(weaponPivot, "Mitten_R", PrimitiveType.Sphere, new Vector3(0f, -0.32f, 0.16f), Vector3.one * 0.18f, Mats.SantaFur);
            AddPart(weaponPivot, "CandyStaff", PrimitiveType.Cylinder, new Vector3(0.02f, -0.18f, 0.48f), new Vector3(0.08f, 0.45f, 0.08f), Mats.CandyRed)
                .transform.localRotation = Quaternion.Euler(70f, 0f, 0f);
            AddPart(weaponPivot, "CandyStripe", PrimitiveType.Sphere, new Vector3(0.02f, 0.02f, 0.85f), Vector3.one * 0.15f, Mats.CandyWhite);

            // Floor Player Indicator Ring
            AddPart(root, "PlayerIndicatorRing", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(1.15f, 0.015f, 1.15f),
                index == 0 ? Mats.GlowBlue : Mats.GlowRed);

            // Overhead P1/P2 Badge
            WorldHealthBar overhead = CreateWorldBarChild(root.transform, $"P{index + 1}", ringColor, new Vector3(0f, 2.35f, 0f), false);

            // Gameplay Components
            PlayerInputHandler input = root.AddComponent<PlayerInputHandler>();
            input.PlayerIndex = index;

            PlayerController ctrl = root.AddComponent<PlayerController>();
            SerializedObject ctrlSO = new SerializedObject(ctrl);
            ctrlSO.FindProperty("playerIndex").intValue = index;
            ctrlSO.FindProperty("stats").objectReferenceValue = stats;
            ctrlSO.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            ctrlSO.ApplyModifiedPropertiesWithoutUndo();

            PlayerCombat combat = root.AddComponent<PlayerCombat>();
            SerializedObject combatSO = new SerializedObject(combat);
            combatSO.FindProperty("equippedWeapon").objectReferenceValue = weapon;
            combatSO.FindProperty("snowballPrefab").objectReferenceValue = snowballPrefab != null ? snowballPrefab.GetComponent<SnowballProjectile>() : null;
            combatSO.ApplyModifiedPropertiesWithoutUndo();

            root.AddComponent<PlayerWarmth>();
            if (index > 0) root.AddComponent<PlayerPartnerAI>();

            ProceduralCharacterAnimator proc = root.AddComponent<ProceduralCharacterAnimator>();
            SerializedObject procSO = new SerializedObject(proc);
            procSO.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            procSO.FindProperty("weaponPivot").objectReferenceValue = weaponPivot.transform;
            procSO.ApplyModifiedPropertiesWithoutUndo();

            // Initialize overhead badge label
            TMP_Text lbl = overhead.GetComponentInChildren<TMP_Text>();
            if (lbl != null) lbl.text = index == 0 ? "P1" : "P2";

            return SaveAsPrefab(root, path);
        }

        public static GameObject CreateSnowPenguinPrefab(EnemyDataSO data)
        {
            string path = $"{PREFAB_DIR}/Enemies/Enemy_SnowPenguin.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject root = new GameObject("SnowPenguin");
            root.tag = GameConstants.Tags.Enemy;
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.7f, 0f);
            col.height = 1.4f;
            col.radius = 0.5f;

            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(root.transform, false);

            AddPart(visual, "Body", PrimitiveType.Capsule, new Vector3(0f, 0.65f, 0f), new Vector3(0.85f, 0.60f, 0.78f), Mats.PenguinBody);
            AddPart(visual, "Belly", PrimitiveType.Sphere, new Vector3(0f, 0.60f, 0.24f), new Vector3(0.60f, 0.75f, 0.45f), Mats.SantaFur);
            AddPart(visual, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.25f, 0.05f), new Vector3(0.62f, 0.56f, 0.60f), Mats.PenguinBody);
            AddPart(visual, "Beak", PrimitiveType.Cube, new Vector3(0f, 1.20f, 0.38f), new Vector3(0.18f, 0.10f, 0.26f), Mats.OrangeBeak);
            AddPart(visual, "Foot_L", PrimitiveType.Cube, new Vector3(-0.20f, 0.06f, 0.14f), new Vector3(0.22f, 0.10f, 0.34f), Mats.OrangeBeak);
            AddPart(visual, "Foot_R", PrimitiveType.Cube, new Vector3(0.20f, 0.06f, 0.14f), new Vector3(0.22f, 0.10f, 0.34f), Mats.OrangeBeak);
            AddPart(visual, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.14f, 1.30f, 0.28f), Vector3.one * 0.09f, Mats.GlowRed);
            AddPart(visual, "Eye_R", PrimitiveType.Sphere, new Vector3(0.14f, 1.30f, 0.28f), Vector3.one * 0.09f, Mats.GlowRed);
            AddPart(visual, "Scarf", PrimitiveType.Cylinder, new Vector3(0f, 1.02f, 0.02f), new Vector3(0.66f, 0.08f, 0.66f), Mats.CandyRed);
            AddPart(visual, "Flipper_L", PrimitiveType.Cube, new Vector3(-0.48f, 0.68f, 0f), new Vector3(0.12f, 0.45f, 0.24f), Mats.PenguinBody)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 20f);
            AddPart(visual, "Flipper_R", PrimitiveType.Cube, new Vector3(0.48f, 0.68f, 0f), new Vector3(0.12f, 0.45f, 0.24f), Mats.PenguinBody)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -20f);

            CreateWorldBarChild(root.transform, "Snow Penguin", new Color(0.92f, 0.22f, 0.28f), new Vector3(0f, 1.9f, 0f), true);
            root.AddComponent<EnemyVision>();
            SnowPenguinAI ai = root.AddComponent<SnowPenguinAI>();
            WireEnemyData(ai, data);

            ProceduralCharacterAnimator proc = root.AddComponent<ProceduralCharacterAnimator>();
            WireProceduralAnim(proc, visual.transform, null);

            return SaveAsPrefab(root, path);
        }

        public static GameObject CreateSnowmanPrefab(EnemyDataSO data, GameObject snowballPrefab)
        {
            string path = $"{PREFAB_DIR}/Enemies/Enemy_Snowman.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject root = new GameObject("EvilSnowman");
            root.tag = GameConstants.Tags.Enemy;
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1.15f, 0f);
            col.height = 2.3f;
            col.radius = 0.58f;

            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(root.transform, false);

            AddPart(visual, "BaseSphere", PrimitiveType.Sphere, new Vector3(0f, 0.50f, 0f), Vector3.one * 1.05f, Mats.Snow);
            AddPart(visual, "MidSphere", PrimitiveType.Sphere, new Vector3(0f, 1.22f, 0f), Vector3.one * 0.78f, Mats.Snow);
            AddPart(visual, "HeadSphere", PrimitiveType.Sphere, new Vector3(0f, 1.82f, 0f), Vector3.one * 0.56f, Mats.Snow);
            AddPart(visual, "CarrotNose", PrimitiveType.Cylinder, new Vector3(0f, 1.82f, 0.34f), new Vector3(0.08f, 0.18f, 0.08f), Mats.OrangeBeak)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            AddPart(visual, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.12f, 1.90f, 0.25f), Vector3.one * 0.08f, Mats.GlowBlue);
            AddPart(visual, "Eye_R", PrimitiveType.Sphere, new Vector3(0.12f, 1.90f, 0.25f), Vector3.one * 0.08f, Mats.GlowBlue);
            AddPart(visual, "Scarf", PrimitiveType.Cylinder, new Vector3(0f, 1.54f, 0f), new Vector3(0.62f, 0.08f, 0.62f), Mats.CrimsonCoat);
            AddPart(visual, "HatBrim", PrimitiveType.Cylinder, new Vector3(0f, 2.08f, 0f), new Vector3(0.75f, 0.04f, 0.75f), Mats.DarkIron);
            AddPart(visual, "HatRibbon", PrimitiveType.Cylinder, new Vector3(0f, 2.16f, 0f), new Vector3(0.48f, 0.06f, 0.48f), Mats.CrimsonCoat);
            AddPart(visual, "HatCrown", PrimitiveType.Cylinder, new Vector3(0f, 2.34f, 0f), new Vector3(0.46f, 0.18f, 0.46f), Mats.DarkIron);

            GameObject armPivot = new GameObject("ArmPivot");
            armPivot.transform.SetParent(visual.transform, false);
            armPivot.transform.localPosition = new Vector3(0.45f, 1.32f, 0f);
            AddPart(armPivot, "StickArm_R", PrimitiveType.Cylinder, new Vector3(0.22f, 0f, 0f), new Vector3(0.08f, 0.38f, 0.08f), Mats.Bark)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 70f);
            AddPart(visual, "StickArm_L", PrimitiveType.Cylinder, new Vector3(-0.55f, 1.32f, 0f), new Vector3(0.08f, 0.38f, 0.08f), Mats.Bark)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -70f);

            CreateWorldBarChild(root.transform, "Frost Snowman", new Color(0.92f, 0.22f, 0.28f), new Vector3(0f, 2.75f, 0f), true);
            root.AddComponent<EnemyVision>();
            SnowmanAI ai = root.AddComponent<SnowmanAI>();
            WireEnemyData(ai, data);
            if (snowballPrefab != null)
            {
                SerializedObject so = new SerializedObject(ai);
                so.FindProperty("snowballPrefab").objectReferenceValue = snowballPrefab.GetComponent<SnowballProjectile>();
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            ProceduralCharacterAnimator proc = root.AddComponent<ProceduralCharacterAnimator>();
            WireProceduralAnim(proc, visual.transform, armPivot.transform);

            return SaveAsPrefab(root, path);
        }

        public static GameObject CreateSnowGolemPrefab(EnemyDataSO data)
        {
            string path = $"{PREFAB_DIR}/Enemies/Enemy_SnowGolem.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject root = new GameObject("SnowGolem");
            root.tag = GameConstants.Tags.Enemy;
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1.85f, 0f);
            col.height = 3.7f;
            col.radius = 1.15f;

            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(root.transform, false);

            AddPart(visual, "Leg_L", PrimitiveType.Cube, new Vector3(-0.52f, 0.55f, 0f), new Vector3(0.55f, 1.10f, 0.65f), Mats.Snow);
            AddPart(visual, "Leg_R", PrimitiveType.Cube, new Vector3(0.52f, 0.55f, 0f), new Vector3(0.55f, 1.10f, 0.65f), Mats.Snow);
            AddPart(visual, "MassiveTorso", PrimitiveType.Cube, new Vector3(0f, 1.85f, 0f), new Vector3(1.85f, 1.55f, 1.25f), Mats.Snow);
            AddPart(visual, "IceCore", PrimitiveType.Sphere, new Vector3(0f, 1.90f, 0.56f), Vector3.one * 0.55f, Mats.GlowBlue);
            AddPart(visual, "ShoulderSpike_L", PrimitiveType.Cube, new Vector3(-1.05f, 2.65f, 0f), new Vector3(0.45f, 0.85f, 0.45f), Mats.FrostCrystal)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
            AddPart(visual, "ShoulderSpike_R", PrimitiveType.Cube, new Vector3(1.05f, 2.65f, 0f), new Vector3(0.45f, 0.85f, 0.45f), Mats.FrostCrystal)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            AddPart(visual, "Head", PrimitiveType.Cube, new Vector3(0f, 2.95f, 0.1f), new Vector3(0.95f, 0.85f, 0.90f), Mats.FrostCrystal);
            AddPart(visual, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.22f, 3.02f, 0.55f), Vector3.one * 0.16f, Mats.GlowBlue);
            AddPart(visual, "Eye_R", PrimitiveType.Sphere, new Vector3(0.22f, 3.02f, 0.55f), Vector3.one * 0.16f, Mats.GlowBlue);

            GameObject fistPivot = new GameObject("FistPivot");
            fistPivot.transform.SetParent(visual.transform, false);
            fistPivot.transform.localPosition = new Vector3(1.25f, 2.0f, 0.1f);
            AddPart(fistPivot, "Arm_R", PrimitiveType.Cube, new Vector3(0f, -0.45f, 0f), new Vector3(0.55f, 1.35f, 0.55f), Mats.FrostCrystal);
            AddPart(visual, "Arm_L", PrimitiveType.Cube, new Vector3(-1.25f, 1.55f, 0.1f), new Vector3(0.55f, 1.35f, 0.55f), Mats.FrostCrystal);

            CreateWorldBarChild(root.transform, "Snow Golem", new Color(0.25f, 0.85f, 1f), new Vector3(0f, 3.9f, 0f), false);
            root.AddComponent<EnemyVision>();
            SnowGolemAI ai = root.AddComponent<SnowGolemAI>();
            WireEnemyData(ai, data);

            ProceduralCharacterAnimator proc = root.AddComponent<ProceduralCharacterAnimator>();
            WireProceduralAnim(proc, visual.transform, fistPivot.transform);

            return SaveAsPrefab(root, path);
        }

        public static GameObject CreateEvilSantaPrefab(EnemyDataSO data, GameObject penguinPrefab, GameObject snowmanPrefab)
        {
            string path = $"{PREFAB_DIR}/Enemies/Boss_EvilSanta.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject root = new GameObject("EvilSantaBoss");
            root.tag = GameConstants.Tags.Enemy;
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1.6f, 0f);
            col.height = 3.2f;
            col.radius = 0.95f;

            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(root.transform, false);

            // Heavy winter battle boots
            AddPart(visual, "BattleBoot_L", PrimitiveType.Cube, new Vector3(-0.36f, 0.32f, 0.08f), new Vector3(0.42f, 0.64f, 0.56f), Mats.DarkIron);
            AddPart(visual, "BattleBoot_R", PrimitiveType.Cube, new Vector3(0.36f, 0.32f, 0.08f), new Vector3(0.42f, 0.64f, 0.56f), Mats.DarkIron);
            // Massive muscular crimson coat torso + white fur trim
            AddPart(visual, "MuscularTorso", PrimitiveType.Capsule, new Vector3(0f, 1.48f, 0f), new Vector3(1.45f, 0.98f, 1.15f), Mats.CrimsonCoat);
            AddPart(visual, "CoatFurTrim", PrimitiveType.Cylinder, new Vector3(0f, 0.72f, 0f), new Vector3(1.48f, 0.16f, 1.18f), Mats.SantaFur);
            AddPart(visual, "CollarFur", PrimitiveType.Cylinder, new Vector3(0f, 2.25f, 0f), new Vector3(1.05f, 0.14f, 0.95f), Mats.SantaFur);
            // Belt & Skull-style Buckle
            AddPart(visual, "Belt", PrimitiveType.Cylinder, new Vector3(0f, 1.15f, 0f), new Vector3(1.44f, 0.14f, 1.16f), Mats.DarkIron);
            AddPart(visual, "SkullBuckle", PrimitiveType.Cube, new Vector3(0f, 1.15f, 0.58f), new Vector3(0.32f, 0.28f, 0.12f), Mats.GoldTrim);
            // Spiked black/ice shoulder armor
            AddPart(visual, "Pauldron_L", PrimitiveType.Sphere, new Vector3(-0.88f, 2.12f, 0f), new Vector3(0.58f, 0.45f, 0.58f), Mats.DarkIron);
            AddPart(visual, "Spike_L", PrimitiveType.Cylinder, new Vector3(-1.05f, 2.42f, 0f), new Vector3(0.14f, 0.28f, 0.14f), Mats.FrostCrystal)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
            AddPart(visual, "Pauldron_R", PrimitiveType.Sphere, new Vector3(0.88f, 2.12f, 0f), new Vector3(0.58f, 0.45f, 0.58f), Mats.DarkIron);
            AddPart(visual, "Spike_R", PrimitiveType.Cylinder, new Vector3(1.05f, 2.42f, 0f), new Vector3(0.14f, 0.28f, 0.14f), Mats.FrostCrystal)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            // Head, Long Thick White Beard, Glowing Red Eyes, Angry Brow & Oversized Santa Hat
            AddPart(visual, "Head", PrimitiveType.Sphere, new Vector3(0f, 2.58f, 0.05f), new Vector3(0.76f, 0.78f, 0.76f), Mats.SkinTone);
            AddPart(visual, "BeardMain", PrimitiveType.Cube, new Vector3(0f, 2.10f, 0.34f), new Vector3(0.68f, 0.72f, 0.30f), Mats.SantaFur);
            AddPart(visual, "BeardTip", PrimitiveType.Cube, new Vector3(0f, 1.70f, 0.38f), new Vector3(0.42f, 0.32f, 0.22f), Mats.SantaFur);
            AddPart(visual, "Eye_L", PrimitiveType.Sphere, new Vector3(-0.16f, 2.66f, 0.38f), Vector3.one * 0.11f, Mats.GlowRed);
            AddPart(visual, "Eye_R", PrimitiveType.Sphere, new Vector3(0.16f, 2.66f, 0.38f), Vector3.one * 0.11f, Mats.GlowRed);
            AddPart(visual, "AngryBrow", PrimitiveType.Cube, new Vector3(0f, 2.78f, 0.38f), new Vector3(0.52f, 0.08f, 0.10f), Mats.SantaFur);
            AddPart(visual, "HatRim", PrimitiveType.Cylinder, new Vector3(0f, 2.86f, 0.04f), new Vector3(0.88f, 0.11f, 0.88f), Mats.SantaFur);
            AddPart(visual, "HatCone", PrimitiveType.Cylinder, new Vector3(0f, 3.22f, -0.06f), new Vector3(0.62f, 0.36f, 0.62f), Mats.CrimsonCoat)
                .transform.localRotation = Quaternion.Euler(-18f, 0f, 0f);
            AddPart(visual, "HatPom", PrimitiveType.Sphere, new Vector3(0f, 3.50f, -0.22f), Vector3.one * 0.22f, Mats.SantaFur);
            // Corrupted Christmas Gift Sack on Back
            AddPart(visual, "CorruptedGiftSack", PrimitiveType.Sphere, new Vector3(-0.22f, 1.65f, -0.78f), new Vector3(0.95f, 1.15f, 0.75f), Mats.DarkIron);
            // Left Clawed Glove
            AddPart(visual, "Arm_L", PrimitiveType.Capsule, new Vector3(-0.92f, 1.55f, 0.12f), new Vector3(0.32f, 0.45f, 0.32f), Mats.CrimsonCoat);
            AddPart(visual, "ClawGlove_L", PrimitiveType.Sphere, new Vector3(-0.92f, 1.10f, 0.22f), Vector3.one * 0.34f, Mats.DarkIron);

            // Right Weapon Arm + Giant Cursed Candy-Cane Weapon
            GameObject weaponPivot = new GameObject("CursedCandyCanePivot");
            weaponPivot.transform.SetParent(visual.transform, false);
            weaponPivot.transform.localPosition = new Vector3(0.92f, 1.75f, 0.12f);
            AddPart(weaponPivot, "Arm_R", PrimitiveType.Capsule, new Vector3(0f, -0.25f, 0.05f), new Vector3(0.32f, 0.42f, 0.32f), Mats.CrimsonCoat);
            AddPart(weaponPivot, "ClawGlove_R", PrimitiveType.Sphere, new Vector3(0f, -0.58f, 0.22f), Vector3.one * 0.34f, Mats.DarkIron);
            AddPart(weaponPivot, "CursedCaneShaft", PrimitiveType.Cylinder, new Vector3(0.05f, -0.35f, 0.85f), new Vector3(0.16f, 1.15f, 0.16f), Mats.CandyRed)
                .transform.localRotation = Quaternion.Euler(75f, 0f, 0f);
            AddPart(weaponPivot, "CursedCaneHook", PrimitiveType.Cube, new Vector3(0.05f, -0.05f, 1.85f), new Vector3(0.20f, 0.48f, 0.26f), Mats.GlowRed);

            CreateWorldBarChild(root.transform, "EVIL SANTA", new Color(0.95f, 0.12f, 0.18f), new Vector3(0f, 4.0f, 0f), false);
            root.AddComponent<EnemyVision>();
            EvilSantaBossAI bossAI = root.AddComponent<EvilSantaBossAI>();
            WireEnemyData(bossAI, data);

            SerializedObject bossSO = new SerializedObject(bossAI);
            if (penguinPrefab != null) bossSO.FindProperty("snowPenguinPrefab").objectReferenceValue = penguinPrefab.GetComponent<EnemyBase>();
            if (snowmanPrefab != null) bossSO.FindProperty("snowmanPrefab").objectReferenceValue = snowmanPrefab.GetComponent<EnemyBase>();
            bossSO.ApplyModifiedPropertiesWithoutUndo();

            ProceduralCharacterAnimator proc = root.AddComponent<ProceduralCharacterAnimator>();
            WireProceduralAnim(proc, visual.transform, weaponPivot.transform);

            return SaveAsPrefab(root, path);
        }

        public static Dictionary<string, GameObject> CreateEnvironmentAndCollectiblePrefabs()
        {
            Dictionary<string, GameObject> map = new Dictionary<string, GameObject>();

            // Destructible Christmas Tree
            GameObject tree = new GameObject("Prop_ChristmasTree");
            tree.tag = GameConstants.Tags.Destructible;
            BoxCollider tCol = tree.AddComponent<BoxCollider>();
            tCol.center = new Vector3(0f, 1.4f, 0f);
            tCol.size = new Vector3(1.6f, 2.8f, 1.6f);
            AddPart(tree, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.35f, 0f), new Vector3(0.36f, 0.35f, 0.36f), Mats.Bark);
            AddPart(tree, "Tier1", PrimitiveType.Cylinder, new Vector3(0f, 0.95f, 0f), new Vector3(1.65f, 0.45f, 1.65f), Mats.PineGreen);
            AddPart(tree, "Tier2", PrimitiveType.Cylinder, new Vector3(0f, 1.55f, 0f), new Vector3(1.25f, 0.45f, 1.25f), Mats.PineGreen);
            AddPart(tree, "Tier3", PrimitiveType.Cylinder, new Vector3(0f, 2.15f, 0f), new Vector3(0.75f, 0.45f, 0.75f), Mats.PineGreen);
            AddPart(tree, "StarTopper", PrimitiveType.Sphere, new Vector3(0f, 2.68f, 0f), Vector3.one * 0.28f, Mats.GoldTrim);
            AddPart(tree, "Ornament1", PrimitiveType.Sphere, new Vector3(0.55f, 1.15f, 0.45f), Vector3.one * 0.20f, Mats.GlowRed);
            AddPart(tree, "Ornament2", PrimitiveType.Sphere, new Vector3(-0.45f, 1.65f, 0.35f), Vector3.one * 0.20f, Mats.GlowBlue);
            tree.AddComponent<DestructibleProp>();
            map["ChristmasTree"] = SaveAsPrefab(tree, $"{PREFAB_DIR}/Environment/Prop_ChristmasTree.prefab");

            // Destructible Gift Box Stack
            GameObject giftProp = new GameObject("Prop_GiftBox");
            giftProp.tag = GameConstants.Tags.Destructible;
            BoxCollider gCol = giftProp.AddComponent<BoxCollider>();
            gCol.center = new Vector3(0f, 0.6f, 0f);
            gCol.size = new Vector3(1.1f, 1.2f, 1.1f);
            AddPart(giftProp, "Box", PrimitiveType.Cube, new Vector3(0f, 0.55f, 0f), new Vector3(1.05f, 1.05f, 1.05f), Mats.CandyRed);
            AddPart(giftProp, "RibbonX", PrimitiveType.Cube, new Vector3(0f, 0.56f, 0f), new Vector3(1.10f, 1.08f, 0.18f), Mats.GoldTrim);
            AddPart(giftProp, "RibbonZ", PrimitiveType.Cube, new Vector3(0f, 0.56f, 0f), new Vector3(0.18f, 1.08f, 1.10f), Mats.GoldTrim);
            giftProp.AddComponent<DestructibleProp>();
            map["GiftBoxProp"] = SaveAsPrefab(giftProp, $"{PREFAB_DIR}/Environment/Prop_GiftBox.prefab");

            // Candy Cane Pillar
            GameObject cane = new GameObject("Prop_CandyCanePillar");
            cane.tag = GameConstants.Tags.Destructible;
            BoxCollider cCol = cane.AddComponent<BoxCollider>();
            cCol.center = new Vector3(0f, 1.2f, 0f);
            cCol.size = new Vector3(0.6f, 2.4f, 0.6f);
            AddPart(cane, "Post", PrimitiveType.Cylinder, new Vector3(0f, 1.0f, 0f), new Vector3(0.32f, 1.0f, 0.32f), Mats.CandyWhite);
            AddPart(cane, "Stripe1", PrimitiveType.Cylinder, new Vector3(0f, 0.6f, 0f), new Vector3(0.35f, 0.18f, 0.35f), Mats.CandyRed);
            AddPart(cane, "Stripe2", PrimitiveType.Cylinder, new Vector3(0f, 1.4f, 0f), new Vector3(0.35f, 0.18f, 0.35f), Mats.CandyRed);
            AddPart(cane, "HookTop", PrimitiveType.Cube, new Vector3(0.18f, 2.05f, 0f), new Vector3(0.55f, 0.25f, 0.28f), Mats.CandyRed);
            cane.AddComponent<DestructibleProp>();
            map["CandyCanePillar"] = SaveAsPrefab(cane, $"{PREFAB_DIR}/Environment/Prop_CandyCanePillar.prefab");

            // Campfire Safe Zone
            GameObject camp = new GameObject("Env_Campfire");
            camp.tag = GameConstants.Tags.SafeZone;
            SphereCollider campCol = camp.AddComponent<SphereCollider>();
            campCol.radius = 2.8f;
            campCol.isTrigger = true;
            AddPart(camp, "StoneRing", PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0f), new Vector3(2.2f, 0.08f, 2.2f), Mats.CastleStone);
            AddPart(camp, "Log1", PrimitiveType.Cylinder, new Vector3(0f, 0.22f, 0f), new Vector3(0.22f, 0.7f, 0.22f), Mats.Bark)
                .transform.localRotation = Quaternion.Euler(0f, 25f, 75f);
            AddPart(camp, "Log2", PrimitiveType.Cylinder, new Vector3(0f, 0.22f, 0f), new Vector3(0.22f, 0.7f, 0.22f), Mats.Bark)
                .transform.localRotation = Quaternion.Euler(0f, -45f, 75f);
            AddPart(camp, "EmberFlame", PrimitiveType.Sphere, new Vector3(0f, 0.45f, 0f), new Vector3(0.55f, 0.75f, 0.55f), Mats.Ember);
            Light fireLight = camp.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.62f, 0.22f);
            fireLight.range = 9f;
            fireLight.intensity = 2.6f;
            CampfireZone cz = camp.AddComponent<CampfireZone>();
            SerializedObject czSO = new SerializedObject(cz);
            czSO.FindProperty("fireLight").objectReferenceValue = fireLight;
            czSO.ApplyModifiedPropertiesWithoutUndo();
            map["Campfire"] = SaveAsPrefab(camp, $"{PREFAB_DIR}/Environment/Env_Campfire.prefab");

            // Escape Sleigh Gate
            GameObject sleigh = new GameObject("Env_EscapeSleigh");
            BoxCollider sCol = sleigh.AddComponent<BoxCollider>();
            sCol.center = new Vector3(0f, 1f, 0f);
            sCol.size = new Vector3(4.2f, 2.2f, 3.2f);
            sCol.isTrigger = true;
            AddPart(sleigh, "Runner_L", PrimitiveType.Cube, new Vector3(-1.1f, 0.12f, 0f), new Vector3(0.16f, 0.16f, 3.4f), Mats.GoldTrim);
            AddPart(sleigh, "Runner_R", PrimitiveType.Cube, new Vector3(1.1f, 0.12f, 0f), new Vector3(0.16f, 0.16f, 3.4f), Mats.GoldTrim);
            AddPart(sleigh, "SleighBody", PrimitiveType.Cube, new Vector3(0f, 0.75f, 0f), new Vector3(2.3f, 0.9f, 2.8f), Mats.CrimsonCoat);
            AddPart(sleigh, "SleighBack", PrimitiveType.Cube, new Vector3(0f, 1.45f, -1.1f), new Vector3(2.3f, 1.0f, 0.3f), Mats.GoldTrim);
            GameObject beacon = AddPart(sleigh, "BeaconCrystal", PrimitiveType.Sphere, new Vector3(0f, 2.5f, 0f), Vector3.one * 0.65f, Mats.GlowRed);
            Light bLight = sleigh.AddComponent<Light>();
            bLight.type = LightType.Point;
            bLight.range = 10f;
            EscapeSleighGate gate = sleigh.AddComponent<EscapeSleighGate>();
            SerializedObject gSO = new SerializedObject(gate);
            gSO.FindProperty("gateStatusIndicator").objectReferenceValue = beacon.GetComponent<Renderer>();
            gSO.FindProperty("beaconLight").objectReferenceValue = bLight;
            gSO.ApplyModifiedPropertiesWithoutUndo();
            map["EscapeSleigh"] = SaveAsPrefab(sleigh, $"{PREFAB_DIR}/Environment/Env_EscapeSleigh.prefab");

            // Collectibles
            map["Collectible_Gift"] = CreateCollectiblePrefab("Collectible_Gift", CollectibleType.Gift, Mats.CandyRed, Mats.GoldTrim);
            map["Collectible_Key"] = CreateCollectiblePrefab("Collectible_Key", CollectibleType.Key, Mats.GoldTrim, Mats.GlowBlue);
            map["Collectible_Candy"] = CreateCollectiblePrefab("Collectible_Candy", CollectibleType.Candy, Mats.CandyWhite, Mats.CandyRed);
            map["Collectible_HotCocoa"] = CreateCollectiblePrefab("Collectible_HotCocoa", CollectibleType.HotCocoa, Mats.Ember, Mats.SantaFur);

            return map;
        }

        private static GameObject CreateCollectiblePrefab(string name, CollectibleType type, Material mainMat, Material trimMat)
        {
            string path = $"{PREFAB_DIR}/Collectibles/{name}.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            GameObject go = new GameObject(name);
            SphereCollider sc = go.AddComponent<SphereCollider>();
            sc.radius = 0.75f;
            sc.isTrigger = true;
            AddPart(go, "Body", PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.55f, mainMat);
            AddPart(go, "Trim", PrimitiveType.Cube, Vector3.zero, new Vector3(0.62f, 0.18f, 0.62f), trimMat);
            CollectibleItem item = go.AddComponent<CollectibleItem>();
            item.ConfigureFallback(type, 1);
            return SaveAsPrefab(go, path);
        }

        public static GameObject AddPart(GameObject parent, string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;

            Collider c = part.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);

            Renderer r = part.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return part;
        }

        private static WorldHealthBar CreateWorldBarChild(Transform parent, string label, Color fillColor, Vector3 offset, bool autoHideWhenFull)
        {
            GameObject canvasGo = new GameObject("WorldStatusCanvas");
            canvasGo.transform.SetParent(parent, false);
            canvasGo.transform.localPosition = offset;
            canvasGo.transform.localScale = Vector3.one * 0.012f;

            Canvas c = canvasGo.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            RectTransform crt = canvasGo.GetComponent<RectTransform>();
            crt.sizeDelta = new Vector2(180f, 44f);

            GameObject bgGo = new GameObject("Bg");
            bgGo.transform.SetParent(canvasGo.transform, false);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.05f, 0.1f, 0.2f, 0.75f);
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(canvasGo.transform, false);
            TextMeshProUGUI tmp = lblGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 18;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            RectTransform lblRt = lblGo.GetComponent<RectTransform>();
            lblRt.anchorMin = new Vector2(0f, 0.45f);
            lblRt.anchorMax = new Vector2(1f, 1f);
            lblRt.offsetMin = Vector2.zero;
            lblRt.offsetMax = Vector2.zero;

            GameObject sliderGo = new GameObject("Bar");
            sliderGo.transform.SetParent(canvasGo.transform, false);
            RectTransform sRt = sliderGo.AddComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.06f, 0.1f);
            sRt.anchorMax = new Vector2(0.94f, 0.38f);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;

            GameObject fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(sliderGo.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillArea.transform, false);
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = fillColor;
            RectTransform fRt = fillGo.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;

            Slider slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;

            WorldHealthBar whb = canvasGo.AddComponent<WorldHealthBar>();
            SerializedObject whbSO = new SerializedObject(whb);
            whbSO.FindProperty("healthSlider").objectReferenceValue = slider;
            whbSO.FindProperty("labelText").objectReferenceValue = tmp;
            whbSO.FindProperty("worldOffset").vector3Value = offset;
            whbSO.FindProperty("hideWhenFull").boolValue = autoHideWhenFull;
            whbSO.ApplyModifiedPropertiesWithoutUndo();
            return whb;
        }

        private static void WireEnemyData(EnemyBase ai, EnemyDataSO data)
        {
            SerializedObject so = new SerializedObject(ai);
            so.FindProperty("enemyData").objectReferenceValue = data;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireProceduralAnim(ProceduralCharacterAnimator proc, Transform visual, Transform weaponPivot)
        {
            SerializedObject so = new SerializedObject(proc);
            so.FindProperty("visualRoot").objectReferenceValue = visual;
            so.FindProperty("weaponPivot").objectReferenceValue = weaponPivot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject SaveAsPrefab(GameObject tempRoot, string prefabPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(prefabPath));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempRoot, prefabPath);
            Object.DestroyImmediate(tempRoot);
            return prefab;
        }
    }
}
#endif
