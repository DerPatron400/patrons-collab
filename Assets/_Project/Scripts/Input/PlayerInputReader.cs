using UnityEngine;
using UnityEngine.InputSystem;

namespace PatronsCollab.Input
{
    /// <summary>
    /// Reads gameplay input from the shared Input Actions asset.
    /// Attach alongside movement scripts on the player root.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] InputActionAsset inputActions;
        [SerializeField] string actionMapName = "Gameplay";

        InputActionMap gameplayMap;
        InputAction moveAction;
        InputAction lookAction;
        InputAction jumpAction;
        InputAction sprintAction;

        public Vector2 Move => moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
        public Vector2 Look => lookAction?.ReadValue<Vector2>() ?? Vector2.zero;
        public bool JumpPressed => jumpAction?.WasPressedThisFrame() ?? false;
        public bool SprintHeld => sprintAction?.IsPressed() ?? false;

        void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogError($"{nameof(PlayerInputReader)} requires an InputActionAsset.", this);
                enabled = false;
                return;
            }

            gameplayMap = inputActions.FindActionMap(actionMapName, true);
            moveAction = gameplayMap.FindAction("Move", true);
            lookAction = gameplayMap.FindAction("Look", true);
            jumpAction = gameplayMap.FindAction("Jump", true);
            sprintAction = gameplayMap.FindAction("Sprint", true);
        }

        void OnEnable() => gameplayMap?.Enable();
        void OnDisable() => gameplayMap?.Disable();
    }
}
