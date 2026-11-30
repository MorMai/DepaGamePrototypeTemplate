using UnityEngine;
using UnityEngine.InputSystem;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Ready-made controls so designers never have to wire input.
    /// Keyboard: WASD/Arrows move, Space jump, E interact, Esc pause, Tab teacher view.
    /// Gamepad: left stick, South (A/Cross) jump, West (X/Square) interact, Start pause, Select teacher view.
    /// </summary>
    public static class DKInput
    {
        private static InputAction s_Move;
        private static InputAction s_Jump;
        private static InputAction s_Interact;
        private static InputAction s_Pause;
        private static InputAction s_TeacherView;
        private static InputAction s_Fire;

        public static InputAction Move
        {
            get
            {
                if (s_Move == null)
                {
                    s_Move = new InputAction("DK Move", InputActionType.Value);
                    s_Move.AddCompositeBinding("2DVector")
                        .With("Up", "<Keyboard>/w")
                        .With("Down", "<Keyboard>/s")
                        .With("Left", "<Keyboard>/a")
                        .With("Right", "<Keyboard>/d");
                    s_Move.AddCompositeBinding("2DVector")
                        .With("Up", "<Keyboard>/upArrow")
                        .With("Down", "<Keyboard>/downArrow")
                        .With("Left", "<Keyboard>/leftArrow")
                        .With("Right", "<Keyboard>/rightArrow");
                    s_Move.AddBinding("<Gamepad>/leftStick");
                    s_Move.Enable();
                }

                return s_Move;
            }
        }

        public static InputAction Jump
        {
            get { return Button(ref s_Jump, "DK Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth"); }
        }

        public static InputAction Interact
        {
            get { return Button(ref s_Interact, "DK Interact", "<Keyboard>/e", "<Gamepad>/buttonWest"); }
        }

        public static InputAction Pause
        {
            get { return Button(ref s_Pause, "DK Pause", "<Keyboard>/escape", "<Gamepad>/start"); }
        }

        public static InputAction TeacherView
        {
            get { return Button(ref s_TeacherView, "DK Teacher View", "<Keyboard>/tab", "<Gamepad>/select"); }
        }

        /// <summary>Fire (blaster): left mouse button or F; gamepad right trigger.</summary>
        public static InputAction Fire
        {
            get
            {
                if (s_Fire == null)
                {
                    s_Fire = new InputAction("DK Fire", InputActionType.Button);
                    s_Fire.AddBinding("<Mouse>/leftButton");
                    s_Fire.AddBinding("<Keyboard>/f");
                    s_Fire.AddBinding("<Gamepad>/rightTrigger");
                    s_Fire.Enable();
                }

                return s_Fire;
            }
        }

        public static Vector2 MoveValue
        {
            get { return Move.ReadValue<Vector2>(); }
        }

        private static InputAction Button(ref InputAction field, string name, string key, string pad)
        {
            if (field == null)
            {
                field = new InputAction(name, InputActionType.Button);
                field.AddBinding(key);
                field.AddBinding(pad);
                field.Enable();
            }

            return field;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            DisposeAction(ref s_Move);
            DisposeAction(ref s_Jump);
            DisposeAction(ref s_Interact);
            DisposeAction(ref s_Pause);
            DisposeAction(ref s_TeacherView);
            DisposeAction(ref s_Fire);
        }

        private static void DisposeAction(ref InputAction action)
        {
            if (action != null)
            {
                action.Disable();
                action.Dispose();
                action = null;
            }
        }
    }
}
