using System.Collections;
using FrozenEscape.Core;
using FrozenEscape.Data;
using UnityEngine;

namespace FrozenEscape.Player
{
    /// <summary>
    /// 3D third-person character movement with smooth camera-relative steering,
    /// dash, jump, slippery ice physics, blizzard wind forces, and frost slow support.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Identity")]
        [SerializeField] private int playerIndex = 0;
        [SerializeField] private CharacterStatsSO stats;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private AudioClip jumpSFX;
        [SerializeField] private AudioClip dashSFX;

        private CharacterController _controller;
        private PlayerInputHandler _input;
        private PlayerCombat _combat;

        private Vector3 _horizontalVelocity;
        private Vector3 _externalForce;
        private Vector3 _windForce;
        private float _verticalVelocity;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private Vector3 _dashDirection;

        private float _frostSlowTimer;
        private float _frostSlowMultiplier = 1f;
        private float _warmthSlowMultiplier = 1f;
        private int _iceZoneCount;
        private Vector3 _spawnPosition;

        public int PlayerIndex
        {
            get => playerIndex;
            set
            {
                playerIndex = value;
                if (_input != null) _input.PlayerIndex = value;
            }
        }

        public CharacterStatsSO Stats => stats;
        public bool IsOnIce => _iceZoneCount > 0;
        public bool IsDashing => _dashTimer > 0f;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputHandler>();
            _combat = GetComponent<PlayerCombat>();
            _input.PlayerIndex = playerIndex;
            _spawnPosition = transform.position;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            if (_combat != null && !_combat.IsAlive)
            {
                return;
            }

            UpdateTimers();
            HandleDashInput();
            HandleMovement();
            UpdateAnimator();
        }

        private void UpdateTimers()
        {
            if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;
            if (_frostSlowTimer > 0f)
            {
                _frostSlowTimer -= Time.deltaTime;
                if (_frostSlowTimer <= 0f)
                {
                    _frostSlowMultiplier = 1f;
                }
            }
        }

        private void HandleDashInput()
        {
            if (_input.DashPressed && _dashCooldownTimer <= 0f && _dashTimer <= 0f)
            {
                float dashDuration = stats != null ? stats.DashDuration : 0.22f;
                float dashCooldown = stats != null ? stats.DashCooldown : 1.1f;

                _dashTimer = dashDuration;
                _dashCooldownTimer = dashCooldown;
                _dashDirection = GetCameraRelativeInput(_input.MoveInput);
                if (_dashDirection.sqrMagnitude < 0.01f)
                {
                    _dashDirection = transform.forward;
                }
                _dashDirection.Normalize();

                AudioManager.Instance?.PlaySFX(dashSFX, 0.7f);
            }
        }

        private void HandleMovement()
        {
            float walkSpeed = stats != null ? stats.WalkSpeed : 6.5f;
            float gravity = stats != null ? stats.Gravity : -22f;
            float jumpForce = stats != null ? stats.JumpForce : 7.5f;
            float rotSpeed = stats != null ? stats.RotationSpeed : 12f;
            float dashSpeed = stats != null ? stats.DashSpeed : 15f;
            float accel = IsOnIce
                ? (stats != null ? stats.IceAcceleration : 3.2f)
                : (stats != null ? stats.NormalAcceleration : 18f);

            float speedFactor = _frostSlowMultiplier * _warmthSlowMultiplier;

            if (_dashTimer > 0f)
            {
                _dashTimer -= Time.deltaTime;
                _horizontalVelocity = _dashDirection * dashSpeed;
            }
            else
            {
                Vector3 moveDir = GetCameraRelativeInput(_input.MoveInput);
                Vector3 targetVel = moveDir * (walkSpeed * speedFactor);

                if (IsOnIce && moveDir.sqrMagnitude < 0.01f)
                {
                    float iceFriction = stats != null ? stats.IceFriction : 1.6f;
                    _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, Vector3.zero, iceFriction * Time.deltaTime);
                }
                else
                {
                    _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, targetVel, accel * Time.deltaTime);
                }

                if (moveDir.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotSpeed * Time.deltaTime);
                }
            }

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f) _verticalVelocity = -2f;
                if (_input.JumpPressed)
                {
                    _verticalVelocity = jumpForce;
                    AudioManager.Instance?.PlaySFX(jumpSFX, 0.65f);
                }
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            // Decay external knockback
            _externalForce = Vector3.Lerp(_externalForce, Vector3.zero, 8f * Time.deltaTime);

            Vector3 finalVelocity = _horizontalVelocity + _externalForce + _windForce;
            finalVelocity.y = _verticalVelocity;

            _controller.Move(finalVelocity * Time.deltaTime);
        }

        private Vector3 GetCameraRelativeInput(Vector2 rawInput)
        {
            if (rawInput.sqrMagnitude < 0.001f) return Vector3.zero;

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                return new Vector3(rawInput.x, 0f, rawInput.y).normalized;
            }

            Vector3 camForward = cam.transform.forward;
            Vector3 camRight = cam.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            return (camForward * rawInput.y + camRight * rawInput.x).normalized;
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;
            animator.SetFloat(GameConstants.AnimatorParams.Speed, _horizontalVelocity.magnitude);
            animator.SetBool(GameConstants.AnimatorParams.IsGrounded, _controller.isGrounded);
            animator.SetBool(GameConstants.AnimatorParams.IsDashing, IsDashing);
        }

        public void ApplyKnockback(Vector3 force)
        {
            _externalForce += force;
        }

        public void ApplyFrostSlow(float duration, float multiplier)
        {
            if (duration <= 0f) return;
            _frostSlowTimer = Mathf.Max(_frostSlowTimer, duration);
            _frostSlowMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);
        }

        public void SetWarmthSlowMultiplier(float multiplier)
        {
            _warmthSlowMultiplier = Mathf.Clamp(multiplier, 0.4f, 1f);
        }

        public void EnterIceZone() => _iceZoneCount++;
        public void ExitIceZone() => _iceZoneCount = Mathf.Max(0, _iceZoneCount - 1);

        public void SetWindForce(Vector3 wind) => _windForce = wind;

        public void ScheduleRespawn(float delay)
        {
            StartCoroutine(RespawnRoutine(delay));
        }

        private IEnumerator RespawnRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            _controller.enabled = false;
            transform.position = _spawnPosition + Vector3.up * 0.5f;
            _horizontalVelocity = Vector3.zero;
            _externalForce = Vector3.zero;
            _verticalVelocity = 0f;
            _controller.enabled = true;

            _combat?.ReviveFull();
            GetComponent<PlayerWarmth>()?.RestoreFullWarmth();
        }
    }
}
