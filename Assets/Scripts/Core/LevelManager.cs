using System.Collections.Generic;
using FrozenEscape.Data;
using FrozenEscape.Enemies;
using FrozenEscape.Environment;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Orchestrates level-specific gameplay: PvP garden destruction in Level 1,
    /// cooperative survival/escape in Levels 2-4, and the Evil Santa boss fight in Level 5.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Configuration")]
        [SerializeField] private LevelConfigSO levelConfig;

        [Header("Scene References")]
        [SerializeField] private EscapeSleighGate escapeGate;
        [SerializeField] private WinterAtmosphereController atmosphereController;
        [SerializeField] private GameObject angrySantaCameoObject;
        [SerializeField] private StorySequenceSO santaAngerCutscene;

        [Header("Tracked Entities (Auto-discovered if empty)")]
        [SerializeField] private List<PlayerController> players = new List<PlayerController>();
        [SerializeField] private List<EnemyBase> levelEnemies = new List<EnemyBase>();

        private int _brokenDecorations;
        private int _keysCollected;
        private int _giftsCollected;
        private int _candiesCollected;
        private int _sweetsCollected;
        private int _starsCollected;
        private int _enemiesDefeated;
        private int _p1Knockouts;
        private int _p2Knockouts;
        private int _lastKoFrame = -1;
        private int _simultaneousKnockouts;
        private bool _levelCompleted;
        private bool _santaAwakenedInLevel1;

        public LevelConfigSO Config => levelConfig != null ? levelConfig : GameManager.Instance?.CurrentLevelConfig;
        public IReadOnlyList<PlayerController> Players => players;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            DiscoverSceneEntities();
            ConfigureAtmosphere();
            ConfigureTeamsForLevelMode();
            UpdateInitialObjectives();
        }

        private void DiscoverSceneEntities()
        {
            if (players.Count == 0)
            {
                players.AddRange(FindObjectsByType<PlayerController>());
                players.Sort((a, b) => a.PlayerIndex.CompareTo(b.PlayerIndex));
            }

            if (levelEnemies.Count == 0)
            {
                levelEnemies.AddRange(FindObjectsByType<EnemyBase>());
            }

            if (escapeGate == null)
            {
                escapeGate = FindAnyObjectByType<EscapeSleighGate>();
            }

            if (atmosphereController == null)
            {
                atmosphereController = FindAnyObjectByType<WinterAtmosphereController>();
            }

            if (angrySantaCameoObject != null)
            {
                angrySantaCameoObject.SetActive(false);
            }
        }

        private void ConfigureAtmosphere()
        {
            LevelConfigSO cfg = Config;
            if (cfg == null) return;

            if (atmosphereController != null)
            {
                atmosphereController.ApplyLevelAtmosphere(cfg.SnowIntensity, cfg.FogColor, cfg.FogDensity);
            }

            foreach (PlayerController p in players)
            {
                if (p == null) continue;
                PlayerWarmth warmth = p.GetComponent<PlayerWarmth>();
                if (warmth != null)
                {
                    warmth.SetBaseColdDrain(cfg.AmbientWarmthDrainPerSecond);
                }
            }
        }

        private void ConfigureTeamsForLevelMode()
        {
            LevelConfigSO cfg = Config;
            bool isPvP = cfg != null && cfg.Mode == LevelMode.PvP_SantasGarden;

            foreach (PlayerController p in players)
            {
                if (p == null) continue;
                PlayerCombat combat = p.GetComponent<PlayerCombat>();
                if (combat != null)
                {
                    combat.SetTeam(isPvP
                        ? (p.PlayerIndex == 0 ? TeamId.Player1 : TeamId.Player2)
                        : TeamId.CoopPlayers);
                }
            }
        }

        private void UpdateInitialObjectives()
        {
            LevelConfigSO cfg = Config;
            if (cfg == null) return;

            GameEvents.RaiseObjectiveUpdated(cfg.ObjectiveDescription);

            if (escapeGate != null)
            {
                bool autoOpen = cfg.Mode == LevelMode.Coop_SurvivalEscape &&
                                cfg.RequiredKeysToEscape == 0 &&
                                cfg.RequiredGiftsToEscape == 0 &&
                                !cfg.RequireAllEnemiesDefeated;
                escapeGate.SetUnlocked(autoOpen);
            }

            if (cfg.Mode == LevelMode.PvP_SantasGarden)
            {
                GameEvents.RaiseGardenDestructionChanged(0, cfg.RequiredGardenDecorationsBroken);
            }
        }

        public void RegisterEnemy(EnemyBase enemy)
        {
            if (enemy != null && !levelEnemies.Contains(enemy))
            {
                levelEnemies.Add(enemy);
            }
        }

        public void NotifyDecorationDestroyed()
        {
            if (_levelCompleted) return;
            _brokenDecorations++;

            LevelConfigSO cfg = Config;
            int required = cfg != null ? cfg.RequiredGardenDecorationsBroken : 6;
            GameEvents.RaiseGardenDestructionChanged(_brokenDecorations, required);

            if (cfg != null && cfg.Mode == LevelMode.PvP_SantasGarden && !_santaAwakenedInLevel1 && _brokenDecorations >= required)
            {
                TriggerAngrySantaEvent();
            }
        }

        private void TriggerAngrySantaEvent()
        {
            _santaAwakenedInLevel1 = true;

            if (angrySantaCameoObject != null)
            {
                angrySantaCameoObject.SetActive(true);
            }

            GameEvents.RaiseObjectiveUpdated("Oh no! Santa's garden is ruined — Angry Santa approaches! Escape to the sleigh!");

            if (santaAngerCutscene != null && GameManager.Instance != null)
            {
                GameManager.Instance.PlayStorySequence(santaAngerCutscene, UnlockExitAndPromptEscape);
            }
            else
            {
                UnlockExitAndPromptEscape();
            }
        }

        private void UnlockExitAndPromptEscape()
        {
            if (escapeGate != null)
            {
                escapeGate.SetUnlocked(true);
                GameEvents.RaiseEscapeGateUnlocked(true);
            }
            else
            {
                CompleteLevel();
            }
        }

        public void NotifyCollectiblePickedUp(CollectibleType type, int value)
        {
            switch (type)
            {
                case CollectibleType.Key:
                    _keysCollected += value;
                    GameEvents.RaiseCollectiblePickedUp(type, _keysCollected);
                    break;
                case CollectibleType.Gift:
                    _giftsCollected += value;
                    GameEvents.RaiseCollectiblePickedUp(type, _giftsCollected);
                    break;
                case CollectibleType.Candy:
                    _candiesCollected += value;
                    GameEvents.RaiseCollectiblePickedUp(type, _candiesCollected);
                    break;
                case CollectibleType.Sweet:
                    _sweetsCollected += value;
                    GameEvents.RaiseCollectiblePickedUp(type, _sweetsCollected);
                    break;
                case CollectibleType.Star:
                    _starsCollected += value;
                    GameEvents.RaiseCollectiblePickedUp(type, _starsCollected);
                    break;
            }

            CheckEscapeUnlockConditions();
        }

        public void NotifyEnemyDefeated(EnemyBase enemy)
        {
            if (_levelCompleted) return;
            _enemiesDefeated++;

            int total = Mathf.Max(_enemiesDefeated, levelEnemies.Count);
            GameEvents.RaiseEnemyWaveProgressChanged(_enemiesDefeated, total);

            if (enemy != null && enemy.Data != null && enemy.Data.Type == EnemyType.EvilSanta)
            {
                GameEvents.RaiseBossDefeated();
                CompleteLevel();
                return;
            }

            if (enemy != null && enemy.Data != null && enemy.Data.Type == EnemyType.SnowGolem)
            {
                GameEvents.RaiseBossDefeated();
                UnlockExitAndPromptEscape();
                return;
            }

            CheckEscapeUnlockConditions();
        }

        private void CheckEscapeUnlockConditions()
        {
            LevelConfigSO cfg = Config;
            if (cfg == null || cfg.Mode != LevelMode.Coop_SurvivalEscape) return;

            bool hasKeys = _keysCollected >= cfg.RequiredKeysToEscape;
            bool hasGifts = _giftsCollected >= cfg.RequiredGiftsToEscape;
            bool enemiesCleared = !cfg.RequireAllEnemiesDefeated || AreAllLevelEnemiesDefeated();

            if (hasKeys && hasGifts && enemiesCleared && escapeGate != null && !escapeGate.IsUnlocked)
            {
                escapeGate.SetUnlocked(true);
                GameEvents.RaiseEscapeGateUnlocked(true);
                GameEvents.RaiseObjectiveUpdated("Escape Sleigh Unlocked! Reach the sleigh together!");
            }
        }

        private bool AreAllLevelEnemiesDefeated()
        {
            foreach (EnemyBase enemy in levelEnemies)
            {
                if (enemy != null && enemy.IsAlive) return false;
            }
            return true;
        }

        public void NotifyPlayerDefeated(int playerIndex)
        {
            LevelConfigSO cfg = Config;

            // In Level 1 fun PvP battle, award a KO to the opponent and respawn the defeated player after 2.5s!
            if (cfg != null && cfg.Mode == LevelMode.PvP_SantasGarden)
            {
                if (playerIndex == 0) _p2Knockouts++;
                else if (playerIndex == 1) _p1Knockouts++;

                if (_lastKoFrame == Time.frameCount)
                {
                    _simultaneousKnockouts++;
                }
                _lastKoFrame = Time.frameCount;

                GameEvents.RaisePvPScoreChanged(_p1Knockouts, _p2Knockouts);

                foreach (PlayerController p in players)
                {
                    if (p != null && p.PlayerIndex == playerIndex)
                    {
                        p.ScheduleRespawn(2.5f);
                        return;
                    }
                }
            }

            // In Co-op survival (Levels 2-5), game over only when ALL active players are down
            bool anyAlive = false;
            foreach (PlayerController p in players)
            {
                if (p != null && p.gameObject.activeInHierarchy)
                {
                    PlayerCombat combat = p.GetComponent<PlayerCombat>();
                    if (combat != null && combat.IsAlive)
                    {
                        anyAlive = true;
                        break;
                    }
                }
            }

            if (!anyAlive)
            {
                GameManager.Instance?.TriggerGameOver();
            }
        }

        public void CompleteLevel()
        {
            if (_levelCompleted) return;
            _levelCompleted = true;

            LevelConfigSO cfg = Config;
            if (cfg != null && cfg.Mode == LevelMode.PvP_SantasGarden)
            {
                GameEvents.RaiseLevel1WinnerDetermined(DetermineLevel1WinnerSummary());
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.CompleteCurrentLevel(_giftsCollected, _candiesCollected, _sweetsCollected, _starsCollected);
            }
            else
            {
                GameEvents.RaiseLevelCompleted(cfg != null ? cfg.LevelNumber : 1, false);
            }
        }

        private string DetermineLevel1WinnerSummary()
        {
            if (_p1Knockouts > _p2Knockouts)
            {
                return $"Garden Duel Winner: Player 1! ({_p1Knockouts} - {_p2Knockouts} KOs)";
            }
            if (_p2Knockouts > _p1Knockouts)
            {
                return $"Garden Duel Winner: Player 2! ({_p2Knockouts} - {_p1Knockouts} KOs)";
            }

            float p1Hp = 0f;
            float p2Hp = 0f;
            foreach (PlayerController p in players)
            {
                if (p == null) continue;
                PlayerCombat c = p.GetComponent<PlayerCombat>();
                if (c == null) continue;
                if (p.PlayerIndex == 0) p1Hp = c.CurrentHealth;
                else if (p.PlayerIndex == 1) p2Hp = c.CurrentHealth;
            }

            if (p1Hp <= 0.5f && p2Hp <= 0.5f)
            {
                return $"Garden Duel Result: Double Knockout Tie! ({_p1Knockouts} - {_p2Knockouts} KOs)";
            }

            if (p1Hp > p2Hp + 0.5f) return $"Garden Duel Winner: Player 1 (HP Advantage {(int)p1Hp} vs {(int)p2Hp})";
            if (p2Hp > p1Hp + 0.5f) return $"Garden Duel Winner: Player 2 (HP Advantage {(int)p2Hp} vs {(int)p1Hp})";

            if (_simultaneousKnockouts > 0)
            {
                return $"Garden Duel Result: Simultaneous KO Tie! ({_p1Knockouts} - {_p2Knockouts} KOs)";
            }
            return $"Garden Duel Result: Friendly Draw! ({_p1Knockouts} - {_p2Knockouts} KOs, Tied HP)";
        }

        public PlayerController GetNearestAlivePlayer(Vector3 fromPosition)
        {
            PlayerController best = null;
            float bestDistSq = float.MaxValue;

            foreach (PlayerController p in players)
            {
                if (p == null || !p.gameObject.activeInHierarchy) continue;
                PlayerCombat combat = p.GetComponent<PlayerCombat>();
                if (combat != null && !combat.IsAlive) continue;

                float distSq = (p.transform.position - fromPosition).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = p;
                }
            }

            return best;
        }
    }
}
