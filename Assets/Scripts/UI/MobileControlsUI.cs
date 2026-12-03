using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// On-screen mobile controls overlay connected to Player 1's PlayerInputHandler.
    /// </summary>
    public class MobileControlsUI : MonoBehaviour
    {
        [SerializeField] private GameObject controlsRoot;
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private Button jumpButton;
        [SerializeField] private Button dashButton;
        [SerializeField] private Button meleeButton;
        [SerializeField] private Button throwButton;
        [SerializeField] private Button interactButton;

        private PlayerInputHandler _player1Input;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void Start()
        {
            BindPlayer1();

            if (jumpButton != null) jumpButton.onClick.AddListener(() => _player1Input?.TriggerMobileJump());
            if (dashButton != null) dashButton.onClick.AddListener(() => _player1Input?.TriggerMobileDash());
            if (meleeButton != null) meleeButton.onClick.AddListener(() => _player1Input?.TriggerMobileMelee());
            if (throwButton != null) throwButton.onClick.AddListener(() => _player1Input?.TriggerMobileThrow());
            if (interactButton != null) interactButton.onClick.AddListener(() => _player1Input?.TriggerMobileInteract());

            RefreshVisibility(GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.Playing);
        }

        private void Update()
        {
            if (_player1Input == null) BindPlayer1();
            if (_player1Input != null && joystick != null)
            {
                _player1Input.SetMobileMove(joystick.Direction);
            }
        }

        private void BindPlayer1()
        {
            if (LevelManager.Instance != null)
            {
                foreach (PlayerController p in LevelManager.Instance.Players)
                {
                    if (p != null && p.PlayerIndex == 0)
                    {
                        _player1Input = p.GetComponent<PlayerInputHandler>();
                        return;
                    }
                }
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            RefreshVisibility(state);
        }

        public void RefreshVisibility(GameState state)
        {
            if (controlsRoot == null) return;
            bool isMobileOrForced = Application.isMobilePlatform ||
                                    (GameManager.Instance != null && GameManager.Instance.ForceMobileControls);
            controlsRoot.SetActive(isMobileOrForced && state == GameState.Playing);
        }
    }
}
