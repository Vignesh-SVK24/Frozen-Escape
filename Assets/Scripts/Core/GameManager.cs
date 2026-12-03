using System;
using System.Collections.Generic;
using FrozenEscape.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Persistent campaign and game-state coordinator for Frozen Escape: Mission Santa.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Campaign Configuration (Ordered Levels 1..5)")]
        [SerializeField] private List<LevelConfigSO> campaignLevels = new List<LevelConfigSO>();

        [Header("Audio")]
        [SerializeField] private AudioClip menuBGM;
        [SerializeField] private AudioClip victoryBGM;

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public PlayerSaveData SaveData { get; private set; }
        public int CurrentLevelIndex { get; private set; } = 0;

        public bool UseAIPartnerForPlayer2
        {
            get => SaveData != null && SaveData.UseAIPartnerForPlayer2;
            set
            {
                if (SaveData == null) return;
                SaveData.UseAIPartnerForPlayer2 = value;
                SaveSystem.Save(SaveData);
            }
        }

        public bool ForceMobileControls
        {
            get => SaveData != null && SaveData.ForceMobileControls;
            set
            {
                if (SaveData == null) return;
                SaveData.ForceMobileControls = value;
                SaveSystem.Save(SaveData);
            }
        }

        public LevelConfigSO CurrentLevelConfig =>
            (CurrentLevelIndex >= 0 && CurrentLevelIndex < campaignLevels.Count)
                ? campaignLevels[CurrentLevelIndex]
                : null;

        private bool _pendingIntroStory;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            SaveData = SaveSystem.Load();
            if (QualitySettings.names.Length > 0)
            {
                int q = Mathf.Clamp(SaveData.QualityLevel, 0, QualitySettings.names.Length - 1);
                QualitySettings.SetQualityLevel(q, true);
            }
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(SaveData.MasterVolume);
            }

            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name == GameConstants.Scenes.MainMenu)
            {
                SetState(GameState.MainMenu);
                AudioManager.Instance?.PlayBGM(menuBGM);
            }
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Paused || newState == GameState.StoryCutscene) ? 0f : 1f;
            GameEvents.RaiseGameStateChanged(newState);
        }

        public void StartNewCampaign()
        {
            LoadLevelByNumber(1, playIntroStory: true);
        }

        public void ContinueCampaign()
        {
            int targetLevel = Mathf.Clamp(SaveData.HighestUnlockedLevel, 1, Mathf.Max(1, campaignLevels.Count));
            LoadLevelByNumber(targetLevel, playIntroStory: true);
        }

        public void LoadLevelByNumber(int levelNumber, bool playIntroStory = true)
        {
            int idx = Mathf.Clamp(levelNumber - 1, 0, Mathf.Max(0, campaignLevels.Count - 1));
            CurrentLevelIndex = idx;
            _pendingIntroStory = playIntroStory;

            LevelConfigSO cfg = CurrentLevelConfig;
            string sceneName = cfg != null && !string.IsNullOrEmpty(cfg.SceneName)
                ? cfg.SceneName
                : GetDefaultSceneNameForLevel(levelNumber);

            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void RestartCurrentLevel()
        {
            Time.timeScale = 1f;
            _pendingIntroStory = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SetState(GameState.MainMenu);
            SceneManager.LoadScene(GameConstants.Scenes.MainMenu);
            AudioManager.Instance?.PlayBGM(menuBGM);
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void CompleteCurrentLevel(int giftsInLevel, int candiesInLevel, int sweetsInLevel, int starsInLevel)
        {
            LevelConfigSO cfg = CurrentLevelConfig;
            int levelNum = cfg != null ? cfg.LevelNumber : CurrentLevelIndex + 1;

            SaveData.TotalGiftsCollected += giftsInLevel + (cfg != null ? cfg.BonusGifts : 1);
            SaveData.TotalCandiesCollected += candiesInLevel + (cfg != null ? cfg.BonusCandies : 5);
            SaveData.TotalSweetsCollected += sweetsInLevel + (cfg != null ? cfg.BonusSweets : 3);
            SaveData.TotalStarsCollected += starsInLevel + (cfg != null ? cfg.BonusStars : 1);

            bool isFinal = levelNum >= GameConstants.TotalCampaignLevels || CurrentLevelIndex >= campaignLevels.Count - 1;
            if (isFinal)
            {
                SaveData.CampaignCompleted = true;
            }
            else
            {
                SaveData.HighestUnlockedLevel = Mathf.Max(SaveData.HighestUnlockedLevel, levelNum + 1);
            }

            SaveSystem.Save(SaveData);

            if (cfg != null && cfg.OutroStory != null && cfg.OutroStory.Slides.Count > 0)
            {
                PlayStorySequence(cfg.OutroStory, () => FinishLevelTransition(levelNum, isFinal));
            }
            else
            {
                FinishLevelTransition(levelNum, isFinal);
            }
        }

        private void FinishLevelTransition(int levelNum, bool isFinal)
        {
            if (isFinal)
            {
                SetState(GameState.CampaignVictory);
                AudioManager.Instance?.PlayBGM(victoryBGM);
            }
            else
            {
                SetState(GameState.LevelComplete);
            }

            GameEvents.RaiseLevelCompleted(levelNum, isFinal);
        }

        public void AdvanceToNextLevel()
        {
            int nextIndex = CurrentLevelIndex + 1;
            if (nextIndex < campaignLevels.Count)
            {
                LoadLevelByNumber(nextIndex + 1, playIntroStory: true);
            }
            else
            {
                ReturnToMainMenu();
            }
        }

        public void TriggerGameOver()
        {
            if (CurrentState == GameState.GameOver) return;
            SetState(GameState.GameOver);
        }

        public void PlayStorySequence(StorySequenceSO sequence, Action onComplete)
        {
            if (sequence == null || sequence.Slides == null || sequence.Slides.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            SetState(GameState.StoryCutscene);
            if (sequence.SequenceBGM != null)
            {
                AudioManager.Instance?.PlayBGM(sequence.SequenceBGM);
            }

            GameEvents.RaiseStoryRequested(sequence, () =>
            {
                SetState(GameState.Playing);
                if (CurrentLevelConfig != null && CurrentLevelConfig.LevelBGM != null)
                {
                    AudioManager.Instance?.PlayBGM(CurrentLevelConfig.LevelBGM);
                }
                onComplete?.Invoke();
            });
        }

        public void SetMasterVolume(float volume)
        {
            if (SaveData == null) return;
            SaveData.MasterVolume = Mathf.Clamp01(volume);
            AudioManager.Instance?.SetMasterVolume(SaveData.MasterVolume);
            SaveSystem.Save(SaveData);
        }

        public IReadOnlyList<LevelConfigSO> GetCampaignLevels() => campaignLevels;

        public void SetCampaignLevels(List<LevelConfigSO> levels)
        {
            campaignLevels = levels ?? new List<LevelConfigSO>();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == GameConstants.Scenes.MainMenu)
            {
                SetState(GameState.MainMenu);
                return;
            }

            // Sync CurrentLevelIndex if scene was launched directly in Editor
            for (int i = 0; i < campaignLevels.Count; i++)
            {
                if (campaignLevels[i] != null && campaignLevels[i].SceneName == scene.name)
                {
                    CurrentLevelIndex = i;
                    break;
                }
            }

            LevelConfigSO cfg = CurrentLevelConfig;
            if (_pendingIntroStory && cfg != null && cfg.IntroStory != null && cfg.IntroStory.Slides.Count > 0)
            {
                _pendingIntroStory = false;
                PlayStorySequence(cfg.IntroStory, null);
            }
            else
            {
                _pendingIntroStory = false;
                SetState(GameState.Playing);
                if (cfg != null && cfg.LevelBGM != null)
                {
                    AudioManager.Instance?.PlayBGM(cfg.LevelBGM);
                }
            }
        }

        private static string GetDefaultSceneNameForLevel(int levelNumber)
        {
            switch (levelNumber)
            {
                case 1: return GameConstants.Scenes.Level1Garden;
                case 2: return GameConstants.Scenes.Level2Penguins;
                case 3: return GameConstants.Scenes.Level3Snowmen;
                case 4: return GameConstants.Scenes.Level4Golem;
                case 5: return GameConstants.Scenes.Level5EvilSanta;
                default: return GameConstants.Scenes.MainMenu;
            }
        }
    }
}
