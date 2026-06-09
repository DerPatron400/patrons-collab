using PatronsCollab.Input;
using UnityEngine;

namespace PatronsCollab.Player
{
    /// <summary>
    /// Physics-based third-person locomotion for a humanoid CharacterController.
    /// Camera yaw drives movement direction when using a gamepad.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float walkSpeed = 4f;
        [SerializeField] float sprintSpeed = 7f;
        [SerializeField] float rotationSmoothing = 12f;
        [SerializeField] float gravity = -20f;
        [SerializeField] float jumpHeight = 1.2f;

        [Header("Camera")]
        [SerializeField] Transform cameraPivot;
        [SerializeField] float lookSensitivity = 120f;
        [SerializeField] float minPitch = -35f;
        [SerializeField] float maxPitch = 70f;

        CharacterController controller;
        PlayerInputReader input;
        float verticalVelocity;
        float cameraYaw;
        float cameraPitch;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();

            if (cameraPivot == null)
            {
                var pivot = new GameObject("CameraPivot").transform;
                pivot.SetParent(transform);
                pivot.localPosition = new Vector3(0f, 1.6f, 0f);
                cameraPivot = pivot;
            }

            cameraYaw = transform.eulerAngles.y;
        }

        void Update()
        {
            ApplyLook();
            ApplyMovement();
        }

        void ApplyLook()
        {
            var look = input.Look;
            if (look.sqrMagnitude < 0.0001f)
                return;

            cameraYaw += look.x * lookSensitivity * Time.deltaTime;
            cameraPitch -= look.y * lookSensitivity * Time.deltaTime;
            cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);

            transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
            cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        void ApplyMovement()
        {
            var moveInput = input.Move;
            var speed = input.SprintHeld ? sprintSpeed : walkSpeed;

            var moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
            if (moveDirection.sqrMagnitude > 1f)
                moveDirection.Normalize();

            // Move relative to camera facing on the horizontal plane.
            var cameraForward = Quaternion.Euler(0f, cameraYaw, 0f) * Vector3.forward;
            var cameraRight = Quaternion.Euler(0f, cameraYaw, 0f) * Vector3.right;
            var worldMove = cameraRight * moveDirection.x + cameraForward * moveDirection.z;

            if (worldMove.sqrMagnitude > 0.0001f)
            {
                var targetRotation = Quaternion.LookRotation(worldMove);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSmoothing * Time.deltaTime);
            }

            if (controller.isGrounded)
            {
                verticalVelocity = -2f;

                if (input.JumpPressed)
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            var velocity = worldMove * speed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        public Transform CameraPivot => cameraPivot;
    }
}
