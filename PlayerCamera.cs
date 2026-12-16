using UnityEngine;

namespace GTAPrototype.Player
{
    public class PlayerCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 2, -5);
        [SerializeField] private float followSpeed = 10f;
        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float mouseSensitivity = 2f;

        [Header("Camera Limits")]
        [SerializeField] private float minVerticalAngle = -30f;
        [SerializeField] private float maxVerticalAngle = 60f;

        private float currentX = 0f;
        private float currentY = 0f;
        private Vector3 velocity;

        private void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }

            Cursor.lockState = CursorLockMode.Locked;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Get mouse input
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            currentX += mouseX;
            currentY -= mouseY;
            currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);

            // Calculate rotation
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

            // Calculate position
            Vector3 desiredPosition = target.position + rotation * offset;

            // Smooth follow
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                1f / followSpeed
            );

            // Look at target
            transform.LookAt(target.position + Vector3.up * 1.5f);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}

