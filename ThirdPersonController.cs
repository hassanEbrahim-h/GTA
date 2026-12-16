using UnityEngine;
using UnityEngine.InputSystem;

namespace GTAPrototype.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 3f;
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float groundCheckDistance = 0.1f;
        [SerializeField] private LayerMask groundLayer = 1;

        [Header("Camera")]
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private float currentSpeed;
        private float rotationVelocity;

        private Vector2 moveInput;
        private bool isRunning;
        private bool jumpPressed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTarget == null)
                cameraTarget = Camera.main?.transform;
        }

        private void Update()
        {
            CheckGrounded();
            HandleMovement();
            HandleGravity();
        }

        private void CheckGrounded()
        {
            isGrounded = Physics.Raycast(
                transform.position,
                Vector3.down,
                controller.height / 2 + groundCheckDistance,
                groundLayer
            );
        }

        private void HandleMovement()
        {
            if (moveInput.magnitude < 0.1f)
            {
                currentSpeed = 0f;
                return;
            }

            currentSpeed = isRunning ? runSpeed : walkSpeed;

            // Calculate movement direction relative to camera
            Vector3 forward = cameraTarget.forward;
            Vector3 right = cameraTarget.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;

            // Move character
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);

            // Rotate character to face movement direction
            if (moveDirection != Vector3.zero)
            {
                float targetRotation = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
                float rotation = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetRotation,
                    ref rotationVelocity,
                    rotationSmoothTime
                );
                transform.rotation = Quaternion.Euler(0f, rotation, 0f);
            }
        }

        private void HandleGravity()
        {
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            if (jumpPressed && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpPressed = false;
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }

        // Input System callbacks
        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            isRunning = context.performed;
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                jumpPressed = true;
            }
        }

        public bool IsMoving => moveInput.magnitude > 0.1f;
        public float CurrentSpeed => currentSpeed;
    }
}

