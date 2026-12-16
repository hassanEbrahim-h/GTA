using UnityEngine;
using UnityEngine.InputSystem;
using GTAPrototype.Vehicle;
using GTAPrototype.Utils;

namespace GTAPrototype.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [SerializeField] private float interactionRange = 2f;
        [SerializeField] private LayerMask interactionLayer;

        private VehicleController nearbyVehicle;
        private VehicleController currentVehicle;
        private bool isInVehicle;
        private InputHandler inputHandler;

        private void Awake()
        {
            inputHandler = FindObjectOfType<InputHandler>();
        }

        private void Update()
        {
            if (isInVehicle) return;

            CheckForVehicle();
        }

        private void CheckForVehicle()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRange, interactionLayer);
            
            nearbyVehicle = null;
            foreach (Collider col in colliders)
            {
                VehicleController vehicle = col.GetComponent<VehicleController>();
                if (vehicle != null && !vehicle.IsOccupied)
                {
                    nearbyVehicle = vehicle;
                    break;
                }
            }
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (!context.performed) return;

            if (isInVehicle)
            {
                ExitVehicle();
            }
            else if (nearbyVehicle != null)
            {
                EnterVehicle(nearbyVehicle);
            }
        }

        private void EnterVehicle(VehicleController vehicle)
        {
            isInVehicle = true;
            currentVehicle = vehicle;
            vehicle.EnterVehicle(transform);
            
            // Disable player controller
            GetComponent<ThirdPersonController>().enabled = false;
            GetComponent<CharacterController>().enabled = false;
            
            // Hide player model
            if (transform.childCount > 0)
                transform.GetChild(0).gameObject.SetActive(false);
            
            // Switch to vehicle input
            if (inputHandler != null)
                inputHandler.EnableVehicleInput(vehicle);
            
            // Notify GameManager for camera switch
            if (GameManager.Instance != null)
                GameManager.Instance.OnPlayerEnterVehicle(vehicle);
        }

        private void ExitVehicle()
        {
            if (currentVehicle != null && currentVehicle.IsOccupied)
            {
                currentVehicle.ExitVehicle();
                
                // Position player next to vehicle
                Vector3 exitPosition = currentVehicle.transform.position + currentVehicle.transform.right * 2f;
                transform.position = exitPosition;
                
                // Enable player controller
                GetComponent<ThirdPersonController>().enabled = true;
                GetComponent<CharacterController>().enabled = true;
                
                // Show player model
                if (transform.childCount > 0)
                    transform.GetChild(0).gameObject.SetActive(true);
                
                currentVehicle = null;
            }
            
            isInVehicle = false;
            
            // Switch back to player input
            if (inputHandler != null)
                inputHandler.EnablePlayerInput();
            
            // Notify GameManager for camera switch
            if (GameManager.Instance != null)
                GameManager.Instance.OnPlayerExitVehicle();
        }

        public bool IsInVehicle => isInVehicle;
        public bool CanInteractWithVehicle => nearbyVehicle != null && !isInVehicle;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}

