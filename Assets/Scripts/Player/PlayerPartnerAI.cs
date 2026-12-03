using FrozenEscape.Core;
using FrozenEscape.Enemies;
using UnityEngine;

namespace FrozenEscape.Player
{
    /// <summary>
    /// Optional AI partner driver for Player 2 when playing solo (e.g. single keyboard or mobile).
    /// Automatically yields to human Player 2 whenever Player 2 inputs are detected.
    /// </summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    [RequireComponent(typeof(PlayerController))]
    public class PlayerPartnerAI : MonoBehaviour
    {
        [Header("AI Behavior")]
        [SerializeField] private PlayerController partnerToFollow;
        [SerializeField] private float followDistance = 3.5f;
        [SerializeField] private float combatEngageRadius = 14f;
        [SerializeField] private float humanYieldDuration = 8f;

        private PlayerInputHandler _input;
        private PlayerCombat _combat;
        private PlayerWarmth _warmth;
        private float _humanActiveTimer;
        private float _aiDecisionTimer;
        private Vector2 _cachedMove;

        private void Awake()
        {
            _input = GetComponent<PlayerInputHandler>();
            _combat = GetComponent<PlayerCombat>();
            _warmth = GetComponent<PlayerWarmth>();
        }

        private void Start()
        {
            if (partnerToFollow == null && LevelManager.Instance != null && LevelManager.Instance.Players != null)
            {
                foreach (PlayerController p in LevelManager.Instance.Players)
                {
                    if (p != null && p.PlayerIndex == 0)
                    {
                        partnerToFollow = p;
                        break;
                    }
                }
            }
        }

        private void Update()
        {
            if (_input == null) return;

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                _input.SetAIInputs(false, Vector2.zero, false, false, false, false);
                return;
            }

            if (_input.PlayerIndex == 0)
            {
                _input.SetAIInputs(false, Vector2.zero, false, false, false, false);
                return;
            }

            if (_input.HasHumanInputThisFrame)
            {
                _humanActiveTimer = humanYieldDuration;
            }

            bool aiEnabled = GameManager.Instance == null || GameManager.Instance.UseAIPartnerForPlayer2;
            if (!aiEnabled || _humanActiveTimer > 0f)
            {
                if (_humanActiveTimer > 0f) _humanActiveTimer -= Time.deltaTime;
                _input.SetAIInputs(false, Vector2.zero, false, false, false, false);
                return;
            }

            if (_combat != null && !_combat.IsAlive)
            {
                _input.SetAIInputs(true, Vector2.zero, false, false, false, false);
                return;
            }

            DriveCompanionLogic();
        }

        private void DriveCompanionLogic()
        {
            bool wantMelee = false;
            bool wantThrow = false;
            bool wantDash = false;
            Vector3 desiredMoveWorld = Vector3.zero;

            LevelMode mode = LevelManager.Instance?.Config != null
                ? LevelManager.Instance.Config.Mode
                : LevelMode.Coop_SurvivalEscape;

            if (mode == LevelMode.PvP_SantasGarden && partnerToFollow != null)
            {
                // Playful PvP sparring against P1 in Santa's Garden
                Vector3 toP1 = partnerToFollow.transform.position - transform.position;
                toP1.y = 0f;
                float dist = toP1.magnitude;

                if (dist > 2f) desiredMoveWorld = toP1.normalized;
                if (dist <= 2.3f) wantMelee = true;
                else if (dist <= 10f && Random.value < 0.02f) wantThrow = true;
            }
            else
            {
                // Co-op mode: fight nearest enemy or follow P1
                EnemyBase nearestEnemy = FindNearestAliveEnemy();
                if (nearestEnemy != null)
                {
                    Vector3 toEnemy = nearestEnemy.transform.position - transform.position;
                    toEnemy.y = 0f;
                    float dist = toEnemy.magnitude;

                    if (dist > 2f)
                    {
                        desiredMoveWorld = toEnemy.normalized;
                        if (dist > 5f && dist < 11f && _combat != null && _combat.SnowballAmmo > 2 && Random.value < 0.03f)
                        {
                            wantThrow = true;
                        }
                    }
                    else
                    {
                        wantMelee = true;
                    }
                }
                else if (partnerToFollow != null)
                {
                    Vector3 toPartner = partnerToFollow.transform.position - transform.position;
                    toPartner.y = 0f;
                    if (toPartner.magnitude > followDistance)
                    {
                        desiredMoveWorld = toPartner.normalized;
                    }
                }
            }

            // Convert world direction to camera-relative Vector2 expected by PlayerController
            Vector2 moveInput = WorldDirToCameraInput(desiredMoveWorld);

            _aiDecisionTimer -= Time.deltaTime;
            if (_aiDecisionTimer <= 0f)
            {
                _aiDecisionTimer = 0.12f;
                _cachedMove = moveInput;
            }

            // Occasionally dash if warmth is low or dodging
            if (_warmth != null && _warmth.CurrentWarmth < 25f && Random.value < 0.005f)
            {
                wantDash = true;
            }

            _input.SetAIInputs(true, _cachedMove, false, wantDash, wantMelee, wantThrow);
        }

        private EnemyBase FindNearestAliveEnemy()
        {
            EnemyBase[] enemies = FindObjectsByType<EnemyBase>();
            EnemyBase best = null;
            float bestDistSq = combatEngageRadius * combatEngageRadius;

            foreach (EnemyBase e in enemies)
            {
                if (e == null || !e.IsAlive) continue;
                float dSq = (e.transform.position - transform.position).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = e;
                }
            }

            return best;
        }

        private static Vector2 WorldDirToCameraInput(Vector3 worldDir)
        {
            if (worldDir.sqrMagnitude < 0.001f) return Vector2.zero;

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null) return new Vector2(worldDir.x, worldDir.z).normalized;

            Vector3 camF = cam.transform.forward;
            Vector3 camR = cam.transform.right;
            camF.y = 0f;
            camR.y = 0f;
            camF.Normalize();
            camR.Normalize();

            float x = Vector3.Dot(worldDir, camR);
            float y = Vector3.Dot(worldDir, camF);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }
    }
}
