using FrozenEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Manages Pause, Game Over, Level Complete, and Campaign Final Victory Reward panels.
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private GameObject campaignVictoryPanel;

        [Header("Pause & Settings Controls")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartFromPauseButton;
        [SerializeField] private Button menuFromPauseButton;
        [SerializeField] private Toggle mobileOverlayToggle;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Button qualityCycleButton;
        [SerializeField] private TMP_Text qualityButtonText;

        [Header("Game Over Controls")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button menuFromGameOverButton;

        [Header("Level Complete & Final Victory Controls")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button menuFromVictoryButton;
        [SerializeField] private TMP_Text levelCompleteDetailsText;
        [SerializeField] private TMP_Text victoryRewardsText;

        private string _lastWinnerSummary = string.Empty;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnLevel1WinnerDetermined += HandleWinnerDetermined;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnLevel1WinnerDetermined -= HandleWinnerDetermined;
        }

        private void HandleWinnerDetermined(string summary)
        {
            _lastWinnerSummary = summary;
            if (levelCompleteDetailsText != null)
            {
                levelCompleteDetailsText.text = summary;
            }
        }

        private void Start()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            if (restartFromPauseButton != null) restartFromPauseButton.onClick.AddListener(() => GameManager.Instance?.RestartCurrentLevel());
            if (menuFromPauseButton != null) menuFromPauseButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (retryButton != null) retryButton.onClick.AddListener(() => GameManager.Instance?.RestartCurrentLevel());
            if (menuFromGameOverButton != null) menuFromGameOverButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(() => GameManager.Instance?.AdvanceToNextLevel());
            if (menuFromVictoryButton != null) menuFromVictoryButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (mobileOverlayToggle != null && GameManager.Instance != null)
            {
                mobileOverlayToggle.SetIsOnWithoutNotify(GameManager.Instance.ForceMobileControls);
                mobileOverlayToggle.onValueChanged.AddListener(val =>
                {
                    GameManager.Instance.ForceMobileControls = val;
                    FindAnyObjectByType<MobileControlsUI>()?.RefreshVisibility(GameManager.Instance.CurrentState);
                });
            }

            if (volumeSlider != null && GameManager.Instance != null)
            {
                volumeSlider.SetValueWithoutNotify(GameManager.Instance.SaveData.MasterVolume);
                volumeSlider.onValueChanged.AddListener(val => GameManager.Instance?.SetMasterVolume(val));
            }

            if (qualityCycleButton != null)
            {
                qualityCycleButton.onClick.AddListener(CycleQualityPreset);
                RefreshQualityLabel();
            }

            HideAllPanels();
        }

        private void CycleQualityPreset()
        {
            int count = Mathf.Max(1, QualitySettings.names.Length);
            int next = (QualitySettings.GetQualityLevel() + 1) % count;
            QualitySettings.SetQualityLevel(next, true);
            if (GameManager.Instance != null && GameManager.Instance.SaveData != null)
            {
                GameManager.Instance.SaveData.QualityLevel = next;
                SaveSystem.Save(GameManager.Instance.SaveData);
            }
            RefreshQualityLabel();
        }

        private void RefreshQualityLabel()
        {
            if (qualityButtonText == null) return;
            string[] names = QualitySettings.names;
            int idx = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, names.Length - 1));
            string qName = names.Length > 0 ? names[idx] : "Standard";
            qualityButtonText.text = $"Graphics: {qName}";
        }

        private void HandleGameStateChanged(GameState state)
        {
            HideAllPanels();

            switch (state)
            {
                case GameState.Paused:
                    if (pausePanel != null) pausePanel.SetActive(true);
                    break;
                case GameState.GameOver:
                    if (gameOverPanel != null) gameOverPanel.SetActive(true);
                    break;
                case GameState.LevelComplete:
                    if (levelCompletePanel != null) levelCompletePanel.SetActive(true);
                    if (levelCompleteDetailsText != null)
                    {
                        levelCompleteDetailsText.text = string.IsNullOrEmpty(_lastWinnerSummary)
                            ? "Great teamwork! Ready for the next winter challenge!"
                            : _lastWinnerSummary;
                    }
                    break;
                case GameState.CampaignVictory:
                    if (campaignVictoryPanel != null) campaignVictoryPanel.SetActive(true);
                    PopulateFinalRewards();
                    break;
            }
        }

        private void PopulateFinalRewards()
        {
            if (victoryRewardsText == null || GameManager.Instance == null) return;
            PlayerSaveData save = GameManager.Instance.SaveData;
            victoryRewardsText.text =
                $"MISSION SANTA COMPLETE!\n\n" +
                $"Christmas Gifts Earned: {save.TotalGiftsCollected}\n" +
                $"Candies Collected: {save.TotalCandiesCollected}\n" +
                $"Festive Sweets: {save.TotalSweetsCollected}\n" +
                $"Winter Stars: {save.TotalStarsCollected}";
        }

        private void HideAllPanels()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
            if (campaignVictoryPanel != null) campaignVictoryPanel.SetActive(false);
        }
    }
}
