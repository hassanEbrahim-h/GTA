using UnityEngine;
using UnityEngine.InputSystem;
using GTAPrototype.Player;
using GTAPrototype.Vehicle;

namespace GTAPrototype.Utils
{
    public class InputHandler : MonoBehaviour
    {
        [Header("Input Actions")]
        [SerializeField] private InputActionAsset inputActions;

        private InputActionMap playerMap;
        private InputActionMap vehicleMap;

        private ThirdPersonController playerController;
        private PlayerInteraction playerInteraction;
        private CarController currentVehicle;

        private void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogError("Input Actions asset not assigned!");
                return;
            }

            playerMap = inputActions.FindActionMap("Player");
            vehicleMap = inputActions.FindActionMap("Vehicle");

            playerController = FindObjectOfType<ThirdPersonController>();
            playerInteraction = FindObjectOfType<PlayerInteraction>();
        }

        private void OnEnable()
        {
            EnablePlayerInput();
        }

        private void OnDisable()
        {
            DisableAllInput();
        }

        public void EnablePlayerInput()
        {
            DisableAllInput();
            
            if (playerMap != null)
            {
                playerMap.Enable();
                
                // Bind player actions
                if (playerController != null)
                {
                    playerMap["Move"].performed += playerController.OnMove;
                    playerMap["Move"].canceled += playerController.OnMove;
                    playerMap["Run"].performed += playerController.OnRun;
                    playerMap["Run"].canceled += playerController.OnRun;
                    playerMap["Jump"].performed += playerController.OnJump;
                }

                if (playerInteraction != null)
                {
                    playerMap["Interact"].performed += playerInteraction.OnInteract;
                }
            }
        }

        public void EnableVehicleInput(CarController vehicle)
        {
            DisableAllInput();
            currentVehicle = vehicle;

            if (vehicleMap != null)
            {
                vehicleMap.Enable();

                // Bind vehicle actions
                if (vehicle != null)
                {
                    vehicleMap["Accelerate"].performed += vehicle.OnAccelerate;
                    vehicleMap["Accelerate"].canceled += vehicle.OnAccelerate;
                    vehicleMap["Steer"].performed += vehicle.OnSteer;
                    vehicleMap["Steer"].canceled += vehicle.OnSteer;
                    vehicleMap["Brake"].performed += vehicle.OnBrake;
                    vehicleMap["Brake"].canceled += vehicle.OnBrake;
                    vehicleMap["Exit"].performed += vehicle.OnExit;
                }

                if (playerInteraction != null)
                {
                    vehicleMap["Exit"].performed += ctx => playerInteraction.OnInteract(ctx);
                }
            }
        }

        private void DisableAllInput()
        {
            if (playerMap != null)
            {
                if (playerController != null)
                {
                    playerMap["Move"].performed -= playerController.OnMove;
                    playerMap["Move"].canceled -= playerController.OnMove;
                    playerMap["Run"].performed -= playerController.OnRun;
                    playerMap["Run"].canceled -= playerController.OnRun;
                    playerMap["Jump"].performed -= playerController.OnJump;
                }

                if (playerInteraction != null)
                {
                    playerMap["Interact"].performed -= playerInteraction.OnInteract;
                }

                playerMap.Disable();
            }

            if (vehicleMap != null)
            {
                if (currentVehicle != null)
                {
                    vehicleMap["Accelerate"].performed -= currentVehicle.OnAccelerate;
                    vehicleMap["Accelerate"].canceled -= currentVehicle.OnAccelerate;
                    vehicleMap["Steer"].performed -= currentVehicle.OnSteer;
                    vehicleMap["Steer"].canceled -= currentVehicle.OnSteer;
                    vehicleMap["Brake"].performed -= currentVehicle.OnBrake;
                    vehicleMap["Brake"].canceled -= currentVehicle.OnBrake;
                    vehicleMap["Exit"].performed -= currentVehicle.OnExit;
                }

                vehicleMap.Disable();
            }
        }
    }
}

