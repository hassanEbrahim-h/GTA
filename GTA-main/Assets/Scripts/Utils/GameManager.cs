using UnityEngine;
using GTAPrototype.Player;
using GTAPrototype.Vehicle;
using GTAPrototype.World;
using GTAPrototype.UI;

namespace GTAPrototype.Utils
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ThirdPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private Minimap minimap;

        [Header("Camera Management")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private VehicleCamera vehicleCamera;

        private static GameManager instance;
        public static GameManager Instance => instance;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            InitializeReferences();
        }

        private void InitializeReferences()
        {
            if (playerController == null)
                playerController = FindObjectOfType<ThirdPersonController>();

            if (playerInteraction == null)
                playerInteraction = FindObjectOfType<PlayerInteraction>();

            if (dayNightCycle == null)
                dayNightCycle = FindObjectOfType<DayNightCycle>();

            if (minimap == null)
                minimap = FindObjectOfType<Minimap>();

            if (playerCamera == null)
                playerCamera = Camera.main;

            if (vehicleCamera == null)
                vehicleCamera = FindObjectOfType<VehicleCamera>();
        }

        public void OnPlayerEnterVehicle(VehicleController vehicle)
        {
            if (playerCamera != null)
                playerCamera.enabled = false;

            if (vehicleCamera != null)
            {
                vehicleCamera.SetTarget(vehicle.transform);
                vehicleCamera.enabled = true;
            }
        }

        public void OnPlayerExitVehicle()
        {
            if (playerCamera != null)
                playerCamera.enabled = true;

            if (vehicleCamera != null)
                vehicleCamera.enabled = false;
        }

        public DayNightCycle GetDayNightCycle() => dayNightCycle;
        public Minimap GetMinimap() => minimap;
    }
}

