using FrozenEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Gameplay HUD showing P1 & P2 health, warmth/cold meters, snowballs,
    /// level objective progress, collectibles, and Boss Health bar.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Player 1 HUD")]
        [SerializeField] private Slider p1HealthBar;
        [SerializeField] private Slider p1WarmthBar;
        [SerializeField] private TMP_Text p1SnowballText;

        [Header("Player 2 HUD")]
        [SerializeField] private Slider p2HealthBar;
        [SerializeField] private Slider p2WarmthBar;
        [SerializeField] private TMP_Text p2SnowballText;

        [Header("Level & Objectives")]
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text collectiblesText;
        [SerializeField] private TMP_Text pvpScoreText;

        [Header("Boss Bar")]
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private TMP_Text bossNameText;
        [SerializeField] private Slider bossHealthBar;

        private int _gifts;
        private int _keys;
        private int _candies;
        private int _sweets;

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
            GameEvents.OnPlayerWarmthChanged += HandleWarmthChanged;
            GameEvents.OnPlayerSnowballsChanged += HandleSnowballsChanged;
            GameEvents.OnObjectiveUpdated += HandleObjectiveUpdated;
            GameEvents.OnGardenDestructionChanged += HandleGardenProgress;
            GameEvents.OnEnemyWaveProgressChanged += HandleWaveProgress;
            GameEvents.OnCollectiblePickedUp += HandleCollectiblePickedUp;
            GameEvents.OnBossHealthChanged += HandleBossHealthChanged;
            GameEvents.OnBossDefeated += HandleBossDefeated;
            GameEvents.OnPvPScoreChanged += HandlePvPScoreChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
            GameEvents.OnPlayerWarmthChanged -= HandleWarmthChanged;
            GameEvents.OnPlayerSnowballsChanged -= HandleSnowballsChanged;
            GameEvents.OnObjectiveUpdated -= HandleObjectiveUpdated;
            GameEvents.OnGardenDestructionChanged -= HandleGardenProgress;
            GameEvents.OnEnemyWaveProgressChanged -= HandleWaveProgress;
            GameEvents.OnCollectiblePickedUp -= HandleCollectiblePickedUp;
            GameEvents.OnBossHealthChanged -= HandleBossHealthChanged;
            GameEvents.OnBossDefeated -= HandleBossDefeated;
            GameEvents.OnPvPScoreChanged -= HandlePvPScoreChanged;
        }

        private void Start()
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(false);
            if (pvpScoreText != null) pvpScoreText.gameObject.SetActive(false);
            RefreshCollectiblesText();
        }

        private void HandleHealthChanged(int playerIndex, float current, float max)
        {
            Slider bar = playerIndex == 0 ? p1HealthBar : p2HealthBar;
            if (bar != null) bar.value = max > 0f ? current / max : 0f;
        }

        private void HandleWarmthChanged(int playerIndex, float current, float max)
        {
            Slider bar = playerIndex == 0 ? p1WarmthBar : p2WarmthBar;
            if (bar != null) bar.value = max > 0f ? current / max : 0f;
        }

        private void HandleSnowballsChanged(int playerIndex, int count)
        {
            TMP_Text label = playerIndex == 0 ? p1SnowballText : p2SnowballText;
            if (label != null) label.text = $"Snowballs: {count}";
        }

        private void HandleObjectiveUpdated(string text)
        {
            if (objectiveText != null) objectiveText.text = text;
        }

        private void HandleGardenProgress(int broken, int required)
        {
            if (progressText != null) progressText.text = $"Garden Chaos: {broken}/{required}";
            if (pvpScoreText != null && !pvpScoreText.gameObject.activeSelf)
            {
                pvpScoreText.gameObject.SetActive(true);
                pvpScoreText.text = "Duel KOs — P1: 0 | P2: 0";
            }
        }

        private void HandlePvPScoreChanged(int p1KOs, int p2KOs)
        {
            if (pvpScoreText != null)
            {
                pvpScoreText.gameObject.SetActive(true);
                pvpScoreText.text = $"Duel KOs — P1: {p1KOs} | P2: {p2KOs}";
            }
        }

        private void HandleWaveProgress(int defeated, int total)
        {
            if (progressText != null) progressText.text = $"Enemies Defeated: {defeated}/{total}";
        }

        private void HandleCollectiblePickedUp(CollectibleType type, int totalInLevel)
        {
            switch (type)
            {
                case CollectibleType.Gift: _gifts = totalInLevel; break;
                case CollectibleType.Key: _keys = totalInLevel; break;
                case CollectibleType.Candy: _candies = totalInLevel; break;
                case CollectibleType.Sweet: _sweets = totalInLevel; break;
            }
            RefreshCollectiblesText();
        }

        private void RefreshCollectiblesText()
        {
            if (collectiblesText != null)
            {
                collectiblesText.text = $"Gifts: {_gifts}  |  Keys: {_keys}  |  Candies: {_candies}  |  Sweets: {_sweets}";
            }
        }

        private void HandleBossHealthChanged(string bossName, float current, float max)
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(true);
            if (bossNameText != null) bossNameText.text = bossName;
            if (bossHealthBar != null) bossHealthBar.value = max > 0f ? current / max : 0f;
        }

        private void HandleBossDefeated()
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(false);
        }
    }
}
