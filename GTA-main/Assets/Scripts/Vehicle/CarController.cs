using UnityEngine;
using UnityEngine.InputSystem;

namespace GTAPrototype.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Vehicle Settings")]
        [SerializeField] private float motorTorque = 1500f;
        [SerializeField] private float brakeTorque = 3000f;
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float downForce = 100f;
        [SerializeField] private Transform centerOfMass;

        [Header("Wheels")]
        [SerializeField] private WheelCollider frontLeftWheel;
        [SerializeField] private WheelCollider frontRightWheel;
        [SerializeField] private WheelCollider rearLeftWheel;
        [SerializeField] private WheelCollider rearRightWheel;

        [SerializeField] private Transform frontLeftWheelMesh;
        [SerializeField] private Transform frontRightWheelMesh;
        [SerializeField] private Transform rearLeftWheelMesh;
        [SerializeField] private Transform rearRightWheelMesh;

        private Rigidbody rb;
        private float motorInput;
        private float steerInput;
        private bool brakeInput;

        private Transform playerTransform;
        private bool isOccupied;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (centerOfMass != null)
            {
                rb.centerOfMass = centerOfMass.localPosition;
            }
            else
            {
                rb.centerOfMass = new Vector3(0, -0.5f, 0);
            }
        }

        private void FixedUpdate()
        {
            if (!isOccupied) return;

            ApplyMotor();
            ApplySteering();
            ApplyBrakes();
            UpdateWheelMeshes();
            AddDownForce();
        }

        private void ApplyMotor()
        {
            float torque = motorInput * motorTorque;
            rearLeftWheel.motorTorque = torque;
            rearRightWheel.motorTorque = torque;
        }

        private void ApplySteering()
        {
            float steerAngle = steerInput * maxSteerAngle;
            frontLeftWheel.steerAngle = steerAngle;
            frontRightWheel.steerAngle = steerAngle;
        }

        private void ApplyBrakes()
        {
            float brake = brakeInput ? brakeTorque : 0f;
            frontLeftWheel.brakeTorque = brake;
            frontRightWheel.brakeTorque = brake;
            rearLeftWheel.brakeTorque = brake;
            rearRightWheel.brakeTorque = brake;
        }

        private void UpdateWheelMeshes()
        {
            UpdateWheelMesh(frontLeftWheel, frontLeftWheelMesh);
            UpdateWheelMesh(frontRightWheel, frontRightWheelMesh);
            UpdateWheelMesh(rearLeftWheel, rearLeftWheelMesh);
            UpdateWheelMesh(rearRightWheel, rearRightWheelMesh);
        }

        private void UpdateWheelMesh(WheelCollider wheelCollider, Transform wheelMesh)
        {
            if (wheelMesh == null) return;

            wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            wheelMesh.position = pos;
            wheelMesh.rotation = rot;
        }

        private void AddDownForce()
        {
            rb.AddForce(-transform.up * downForce * rb.velocity.magnitude);
        }

        // Input System callbacks
        public void OnAccelerate(InputAction.CallbackContext context)
        {
            if (context.performed)
                motorInput = 1f;
            else if (context.canceled)
                motorInput = 0f;
            else
                motorInput = context.ReadValue<float>();
        }

        public void OnSteer(InputAction.CallbackContext context)
        {
            steerInput = context.ReadValue<float>();
            // Clamp steering input to -1 to 1
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);
        }

        public void OnBrake(InputAction.CallbackContext context)
        {
            brakeInput = context.performed || context.ReadValue<float>() > 0.5f;
        }

        public void OnExit(InputAction.CallbackContext context)
        {
            // Exit is handled by PlayerInteraction
        }

        public void EnterVehicle(Transform player)
        {
            playerTransform = player;
            isOccupied = true;
            
            // Position player in driver seat
            if (player != null)
            {
                player.SetParent(transform);
                player.localPosition = Vector3.zero;
                player.localRotation = Quaternion.identity;
            }
        }

        public void ExitVehicle()
        {
            isOccupied = false;
            
            if (playerTransform != null)
            {
                playerTransform.SetParent(null);
                playerTransform = null;
            }
        }

        public bool IsOccupied => isOccupied;
    }
}

