using System;
using FrozenEscape.Data;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Lightweight static event bus decoupling gameplay systems, UI, and audio.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GameState> OnGameStateChanged;
        public static event Action<int, float, float> OnPlayerHealthChanged;      // playerIndex, current, max
        public static event Action<int, float, float> OnPlayerWarmthChanged;      // playerIndex, current, max
        public static event Action<int, int> OnPlayerSnowballsChanged;            // playerIndex, count
        public static event Action<int> OnPlayerDefeated;                         // playerIndex

        public static event Action<CollectibleType, int> OnCollectiblePickedUp;   // type, totalInLevel
        public static event Action<int, int> OnGardenDestructionChanged;          // broken, required
        public static event Action<int, int> OnEnemyWaveProgressChanged;          // defeated, total
        public static event Action<bool> OnEscapeGateUnlocked;                    // unlocked
        public static event Action<string> OnObjectiveUpdated;                    // objectiveText

        public static event Action<string, float, float> OnBossHealthChanged;     // bossName, current, max
        public static event Action OnBossDefeated;
        public static event Action<float> OnGlobalAlertLevelChanged;              // max suspicion 0..1

        public static event Action<StorySequenceSO, Action> OnStoryRequested;     // sequence, onComplete
        public static event Action<int, bool> OnLevelCompleted;                   // levelNumber, isFinalVictory
        public static event Action<int, int> OnPvPScoreChanged;                   // p1KOs, p2KOs
        public static event Action<string> OnLevel1WinnerDetermined;              // winnerSummary
        public static event Action<UnityEngine.Vector3, float, bool> OnDamageDealt; // hitPos, amount, isFrost

        public static void RaiseGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void RaisePlayerHealthChanged(int playerIndex, float current, float max) => OnPlayerHealthChanged?.Invoke(playerIndex, current, max);
        public static void RaisePlayerWarmthChanged(int playerIndex, float current, float max) => OnPlayerWarmthChanged?.Invoke(playerIndex, current, max);
        public static void RaisePlayerSnowballsChanged(int playerIndex, int count) => OnPlayerSnowballsChanged?.Invoke(playerIndex, count);
        public static void RaisePlayerDefeated(int playerIndex) => OnPlayerDefeated?.Invoke(playerIndex);

        public static void RaiseCollectiblePickedUp(CollectibleType type, int total) => OnCollectiblePickedUp?.Invoke(type, total);
        public static void RaiseGardenDestructionChanged(int broken, int required) => OnGardenDestructionChanged?.Invoke(broken, required);
        public static void RaiseEnemyWaveProgressChanged(int defeated, int total) => OnEnemyWaveProgressChanged?.Invoke(defeated, total);
        public static void RaiseEscapeGateUnlocked(bool unlocked) => OnEscapeGateUnlocked?.Invoke(unlocked);
        public static void RaiseObjectiveUpdated(string text) => OnObjectiveUpdated?.Invoke(text);

        public static void RaiseBossHealthChanged(string bossName, float current, float max) => OnBossHealthChanged?.Invoke(bossName, current, max);
        public static void RaiseBossDefeated() => OnBossDefeated?.Invoke();
        public static void RaiseGlobalAlertLevelChanged(float level) => OnGlobalAlertLevelChanged?.Invoke(level);

        public static void RaiseStoryRequested(StorySequenceSO sequence, Action onComplete) => OnStoryRequested?.Invoke(sequence, onComplete);
        public static void RaiseLevelCompleted(int levelNumber, bool isFinalVictory) => OnLevelCompleted?.Invoke(levelNumber, isFinalVictory);
        public static void RaisePvPScoreChanged(int p1KOs, int p2KOs) => OnPvPScoreChanged?.Invoke(p1KOs, p2KOs);
        public static void RaiseLevel1WinnerDetermined(string winnerSummary) => OnLevel1WinnerDetermined?.Invoke(winnerSummary);
        public static void RaiseDamageDealt(UnityEngine.Vector3 hitPos, float amount, bool isFrost) => OnDamageDealt?.Invoke(hitPos, amount, isFrost);

        /// <summary>
        /// Clears all subscribers when resetting play sessions if needed.
        /// </summary>
        public static void ClearAll()
        {
            OnGameStateChanged = null;
            OnPlayerHealthChanged = null;
            OnPlayerWarmthChanged = null;
            OnPlayerSnowballsChanged = null;
            OnPlayerDefeated = null;
            OnCollectiblePickedUp = null;
            OnGardenDestructionChanged = null;
            OnEnemyWaveProgressChanged = null;
            OnEscapeGateUnlocked = null;
            OnObjectiveUpdated = null;
            OnBossHealthChanged = null;
            OnBossDefeated = null;
            OnGlobalAlertLevelChanged = null;
            OnStoryRequested = null;
            OnLevelCompleted = null;
            OnPvPScoreChanged = null;
            OnLevel1WinnerDetermined = null;
            OnDamageDealt = null;
        }
    }
}
