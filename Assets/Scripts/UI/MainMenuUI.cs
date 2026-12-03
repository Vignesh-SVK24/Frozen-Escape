using FrozenEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Main Menu controller for Frozen Escape: Mission Santa.
    /// Supports Story Campaign, Level Select (Levels 1-5), 2-Player / AI Partner toggle,
    /// Mobile Controls toggle, and Festive Rewards summary.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Navigation Buttons")]
        [SerializeField] private Button playNewCampaignButton;
        [SerializeField] private Button continueCampaignButton;
        [SerializeField] private Button[] levelSelectButtons;
        [SerializeField] private Button quitButton;

        [Header("Settings & Modes")]
        [SerializeField] private Toggle aiPartnerToggle;
        [SerializeField] private Toggle mobileControlsToggle;
        [SerializeField] private Slider volumeSlider;

        [Header("Rewards Display")]
        [SerializeField] private TMP_Text rewardsSummaryText;

        private void Start()
        {
            if (playNewCampaignButton != null)
                playNewCampaignButton.onClick.AddListener(() => GameManager.Instance?.StartNewCampaign());

            if (continueCampaignButton != null)
                continueCampaignButton.onClick.AddListener(() => GameManager.Instance?.ContinueCampaign());

            if (quitButton != null)
                quitButton.onClick.AddListener(QuitGame);

            RefreshUI();
        }

        public void RefreshUI()
        {
            GameManager gm = GameManager.Instance;
            PlayerSaveData save = gm != null ? gm.SaveData : SaveSystem.Load();

            if (continueCampaignButton != null)
            {
                continueCampaignButton.interactable = save.HighestUnlockedLevel > 1;
            }

            if (levelSelectButtons != null)
            {
                for (int i = 0; i < levelSelectButtons.Length; i++)
                {
                    if (levelSelectButtons[i] == null) continue;
                    int levelNum = i + 1;
                    levelSelectButtons[i].interactable = levelNum <= save.HighestUnlockedLevel;
                    levelSelectButtons[i].onClick.RemoveAllListeners();
                    levelSelectButtons[i].onClick.AddListener(() => GameManager.Instance?.LoadLevelByNumber(levelNum, true));
                }
            }

            if (aiPartnerToggle != null)
            {
                aiPartnerToggle.SetIsOnWithoutNotify(save.UseAIPartnerForPlayer2);
                aiPartnerToggle.onValueChanged.RemoveAllListeners();
                aiPartnerToggle.onValueChanged.AddListener(val =>
                {
                    if (GameManager.Instance != null) GameManager.Instance.UseAIPartnerForPlayer2 = val;
                });
            }

            if (mobileControlsToggle != null)
            {
                mobileControlsToggle.SetIsOnWithoutNotify(save.ForceMobileControls);
                mobileControlsToggle.onValueChanged.RemoveAllListeners();
                mobileControlsToggle.onValueChanged.AddListener(val =>
                {
                    if (GameManager.Instance != null) GameManager.Instance.ForceMobileControls = val;
                });
            }

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(save.MasterVolume);
                volumeSlider.onValueChanged.RemoveAllListeners();
                volumeSlider.onValueChanged.AddListener(val => GameManager.Instance?.SetMasterVolume(val));
            }

            if (rewardsSummaryText != null)
            {
                rewardsSummaryText.text =
                    $"Festive Vault — Gifts: {save.TotalGiftsCollected} | Candies: {save.TotalCandiesCollected} | Sweets: {save.TotalSweetsCollected} | Stars: {save.TotalStarsCollected}";
            }
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
