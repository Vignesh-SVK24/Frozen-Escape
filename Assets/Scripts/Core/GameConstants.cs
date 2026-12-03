namespace FrozenEscape.Core
{
    /// <summary>
    /// Central constants, tags, layers, and enums shared across Frozen Escape: Mission Santa.
    /// </summary>
    public static class GameConstants
    {
        public const string GameTitle = "Frozen Escape : Mission Santa";
        public const int TotalCampaignLevels = 5;

        public static class Tags
        {
            public const string Player = "Player";
            public const string Enemy = "Enemy";
            public const string Destructible = "Destructible";
            public const string Ground = "Ground";
            public const string SafeZone = "SafeZone";
        }

        public static class Scenes
        {
            public const string MainMenu = "MainMenu";
            public const string Level1Garden = "Level1_SantasGarden";
            public const string Level2Penguins = "Level2_SnowPenguins";
            public const string Level3Snowmen = "Level3_SnowmenFortress";
            public const string Level4Golem = "Level4_SnowGolemCavern";
            public const string Level5EvilSanta = "Level5_EvilSantaBoss";
        }

        public static class AnimatorParams
        {
            public const string Speed = "Speed";
            public const string IsGrounded = "IsGrounded";
            public const string IsDashing = "IsDashing";
            public const string AttackTrigger = "Attack";
            public const string ThrowTrigger = "Throw";
            public const string HitTrigger = "Hit";
            public const string DieTrigger = "Die";
            public const string ComboIndex = "ComboIndex";
            public const string Phase = "Phase";
        }
    }

    public enum GameState
    {
        MainMenu,
        StoryCutscene,
        Playing,
        Paused,
        LevelComplete,
        GameOver,
        CampaignVictory
    }

    public enum LevelMode
    {
        /// <summary>Level 1: P1 vs P2 fun PvP battle in Santa's garden until decorations are destroyed.</summary>
        PvP_SantasGarden,
        /// <summary>Levels 2-3: Co-op survival, stealth/combat, collect gifts & keys, reach sleigh.</summary>
        Coop_SurvivalEscape,
        /// <summary>Level 4: Co-op mini-boss arena against the Snow Golem.</summary>
        Coop_MiniBoss,
        /// <summary>Level 5: Epic final boss fight against Evil Santa.</summary>
        Coop_FinalBoss
    }

    public enum TeamId
    {
        Player1 = 0,
        Player2 = 1,
        CoopPlayers = 2,
        Enemy = 3,
        NeutralProp = 4
    }

    public enum EnemyType
    {
        SnowPenguin,
        Snowman,
        SnowGolem,
        EvilSanta
    }

    public enum EnemyState
    {
        Patrol,
        Suspicious,
        Chase,
        Attack,
        Stunned,
        Dead
    }

    public enum CollectibleType
    {
        Gift,
        Key,
        Star,
        Candy,
        Sweet,
        HotCocoa,
        SnowballPack
    }
}
