using UnityEngine;

namespace GTAPrototype.Vehicle
{
    public class VehicleCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);
        [SerializeField] private float followSpeed = 10f;
        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float lookAheadDistance = 5f;

        private Vector3 velocity;
        private VehicleController vehicleController;

        private void Start()
        {
            if (target == null)
            {
                target = transform.parent;
            }
            
            vehicleController = target?.GetComponent<VehicleController>();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Calculate desired position with look-ahead
            Vector3 lookAhead = target.forward * lookAheadDistance;
            Vector3 desiredPosition = target.position + target.TransformDirection(offset) + lookAhead;

            // Smooth follow
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                1f / followSpeed
            );

            // Look at target with offset
            Vector3 lookTarget = target.position + target.forward * lookAheadDistance;
            Quaternion targetRotation = Quaternion.LookRotation(lookTarget - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            vehicleController = target?.GetComponent<VehicleController>();
        }
    }
}

