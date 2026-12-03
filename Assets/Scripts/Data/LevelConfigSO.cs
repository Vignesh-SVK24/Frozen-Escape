using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Data
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Frozen Escape/Level Config")]
    public class LevelConfigSO : ScriptableObject
    {
        [Header("Level Identity")]
        public int LevelNumber = 1;
        public string LevelTitle = "Santa's Decorated Garden";
        public string SceneName = GameConstants.Scenes.Level1Garden;
        public LevelMode Mode = LevelMode.PvP_SantasGarden;

        [Header("Objectives")]
        [TextArea(2, 4)]
        public string ObjectiveDescription = "Battle your friend and watch out for the Christmas decorations!";
        public int RequiredGardenDecorationsBroken = 6; // Level 1
        public int RequiredKeysToEscape = 0;            // Levels 2-3
        public int RequiredGiftsToEscape = 3;           // Levels 2-3
        public bool RequireAllEnemiesDefeated = false;

        [Header("Winter Atmosphere & Cold")]
        public float AmbientWarmthDrainPerSecond = 1.6f;
        [Range(0f, 1f)]
        public float SnowIntensity = 0.5f;
        public Color FogColor = new Color(0.68f, 0.80f, 0.92f, 1f);
        public float FogDensity = 0.012f;

        [Header("Cinematic Story Sequences")]
        public StorySequenceSO IntroStory;
        public StorySequenceSO OutroStory;

        [Header("Audio")]
        public AudioClip LevelBGM;

        [Header("Festive Completion Rewards")]
        public int BonusGifts = 2;
        public int BonusCandies = 10;
        public int BonusSweets = 5;
        public int BonusStars = 3;
    }
}
