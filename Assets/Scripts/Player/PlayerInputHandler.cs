using UnityEngine;
using UnityEngine.InputSystem;

namespace FrozenEscape.Player
{
    /// <summary>
    /// Unified input layer for PC (Keyboard/Mouse/Gamepad) and Mobile touch UI using Unity's New Input System.
    /// Player 0 uses WASD + Space (Jump) + LeftShift (Dash) + J/LMB (Melee) + K/RMB (Snowball) + E (Interact).
    /// Player 1 uses Arrow Keys + RightShift (Jump) + Slash (Dash) + Keypad1/Enter (Melee) + Keypad2 (Snowball) + Keypad0 (Interact), or Gamepad[1]/Gamepad[0].
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private int playerIndex = 0;

        public Vector2 MoveInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool DashPressed { get; private set; }
        public bool MeleePressed { get; private set; }
        public bool ThrowPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool HasHumanInputThisFrame { get; private set; }

        // Mobile UI virtual inputs (injected by MobileControlsUI for Player 0)
        private Vector2 _mobileMove;
        private bool _mobileJump;
        private bool _mobileDash;
        private bool _mobileMelee;
        private bool _mobileThrow;
        private bool _mobileInteract;

        // AI override inputs (used by PlayerPartnerAI when P2 is AI-controlled)
        private bool _aiOverrideActive;
        private Vector2 _aiMove;
        private bool _aiJump;
        private bool _aiDash;
        private bool _aiMelee;
        private bool _aiThrow;

        public int PlayerIndex
        {
            get => playerIndex;
            set => playerIndex = value;
        }

        public void SetMobileMove(Vector2 move) => _mobileMove = Vector2.ClampMagnitude(move, 1f);
        public void TriggerMobileJump() => _mobileJump = true;
        public void TriggerMobileDash() => _mobileDash = true;
        public void TriggerMobileMelee() => _mobileMelee = true;
        public void TriggerMobileThrow() => _mobileThrow = true;
        public void TriggerMobileInteract() => _mobileInteract = true;

        public void SetAIInputs(bool active, Vector2 move, bool jump, bool dash, bool melee, bool throwBall)
        {
            _aiOverrideActive = active;
            _aiMove = Vector2.ClampMagnitude(move, 1f);
            _aiJump = jump;
            _aiDash = dash;
            _aiMelee = melee;
            _aiThrow = throwBall;
        }

        private void Update()
        {
            JumpPressed = false;
            DashPressed = false;
            MeleePressed = false;
            ThrowPressed = false;
            InteractPressed = false;
            HasHumanInputThisFrame = false;

            if (playerIndex == 0)
            {
                ReadPlayer1Input();
            }
            else
            {
                ReadPlayer2Input();
            }
        }

        private void ReadPlayer1Input()
        {
            Vector2 move = _mobileMove;
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (kb != null)
            {
                float x = 0f;
                float y = 0f;
                if (kb.aKey.isPressed) x -= 1f;
                if (kb.dKey.isPressed) x += 1f;
                if (kb.sKey.isPressed) y -= 1f;
                if (kb.wKey.isPressed) y += 1f;

                if (Mathf.Abs(x) > 0.01f || Mathf.Abs(y) > 0.01f)
                {
                    move = new Vector2(x, y).normalized;
                    HasHumanInputThisFrame = true;
                }

                if (kb.spaceKey.wasPressedThisFrame) { JumpPressed = true; HasHumanInputThisFrame = true; }
                if (kb.leftShiftKey.wasPressedThisFrame) { DashPressed = true; HasHumanInputThisFrame = true; }
                if (kb.jKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame) { MeleePressed = true; HasHumanInputThisFrame = true; }
                if (kb.kKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame) { ThrowPressed = true; HasHumanInputThisFrame = true; }
                if (kb.eKey.wasPressedThisFrame) { InteractPressed = true; HasHumanInputThisFrame = true; }
                if (kb.escapeKey.wasPressedThisFrame) { Core.GameManager.Instance?.TogglePause(); }
            }

            bool pointerOverUI = UnityEngine.EventSystems.EventSystem.current != null &&
                                 UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
            if (mouse != null && !pointerOverUI)
            {
                if (mouse.leftButton.wasPressedThisFrame) { MeleePressed = true; HasHumanInputThisFrame = true; }
                if (mouse.rightButton.wasPressedThisFrame) { ThrowPressed = true; HasHumanInputThisFrame = true; }
            }

            if (Gamepad.all.Count > 0)
            {
                Gamepad gp = Gamepad.all[0];
                Vector2 stick = gp.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.04f)
                {
                    move = Vector2.ClampMagnitude(stick, 1f);
                    HasHumanInputThisFrame = true;
                }
                if (gp.buttonSouth.wasPressedThisFrame) { JumpPressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonEast.wasPressedThisFrame) { DashPressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonWest.wasPressedThisFrame || gp.rightTrigger.wasPressedThisFrame) { MeleePressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonNorth.wasPressedThisFrame || gp.leftTrigger.wasPressedThisFrame) { ThrowPressed = true; HasHumanInputThisFrame = true; }
                if (gp.startButton.wasPressedThisFrame) { Core.GameManager.Instance?.TogglePause(); }
            }

            if (_mobileJump) { JumpPressed = true; _mobileJump = false; }
            if (_mobileDash) { DashPressed = true; _mobileDash = false; }
            if (_mobileMelee) { MeleePressed = true; _mobileMelee = false; }
            if (_mobileThrow) { ThrowPressed = true; _mobileThrow = false; }
            if (_mobileInteract) { InteractPressed = true; _mobileInteract = false; }

            MoveInput = Vector2.ClampMagnitude(move, 1f);
        }

        private void ReadPlayer2Input()
        {
            Vector2 move = Vector2.zero;
            Keyboard kb = Keyboard.current;

            if (kb != null)
            {
                float x = 0f;
                float y = 0f;
                if (kb.leftArrowKey.isPressed) x -= 1f;
                if (kb.rightArrowKey.isPressed) x += 1f;
                if (kb.downArrowKey.isPressed) y -= 1f;
                if (kb.upArrowKey.isPressed) y += 1f;

                if (Mathf.Abs(x) > 0.01f || Mathf.Abs(y) > 0.01f)
                {
                    move = new Vector2(x, y).normalized;
                    HasHumanInputThisFrame = true;
                }

                if (kb.rightShiftKey.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) { JumpPressed = true; HasHumanInputThisFrame = true; }
                if (kb.slashKey.wasPressedThisFrame || kb.rightCtrlKey.wasPressedThisFrame) { DashPressed = true; HasHumanInputThisFrame = true; }
                if (kb.enterKey.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) { MeleePressed = true; HasHumanInputThisFrame = true; }
                if (kb.numpad2Key.wasPressedThisFrame || kb.periodKey.wasPressedThisFrame) { ThrowPressed = true; HasHumanInputThisFrame = true; }
                if (kb.numpad3Key.wasPressedThisFrame || kb.rightAltKey.wasPressedThisFrame) { InteractPressed = true; HasHumanInputThisFrame = true; }
            }

            if (Gamepad.all.Count > 1)
            {
                Gamepad gp = Gamepad.all[1];
                Vector2 stick = gp.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.04f)
                {
                    move = Vector2.ClampMagnitude(stick, 1f);
                    HasHumanInputThisFrame = true;
                }
                if (gp.buttonSouth.wasPressedThisFrame) { JumpPressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonEast.wasPressedThisFrame) { DashPressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonWest.wasPressedThisFrame || gp.rightTrigger.wasPressedThisFrame) { MeleePressed = true; HasHumanInputThisFrame = true; }
                if (gp.buttonNorth.wasPressedThisFrame || gp.leftTrigger.wasPressedThisFrame) { ThrowPressed = true; HasHumanInputThisFrame = true; }
            }

            if (!HasHumanInputThisFrame && _aiOverrideActive)
            {
                move = _aiMove;
                JumpPressed = _aiJump;
                DashPressed = _aiDash;
                MeleePressed = _aiMelee;
                ThrowPressed = _aiThrow;
            }

            MoveInput = Vector2.ClampMagnitude(move, 1f);
        }
    }
}
