using UnityEngine;

namespace GTAPrototype.World
{
    public class StreetLightController : MonoBehaviour
    {
        [Header("Light Settings")]
        [SerializeField] private Light[] streetLights;
        [SerializeField] private bool autoFindLights = true;
        [SerializeField] private float lightIntensity = 2f;
        [SerializeField] private Color lightColor = Color.yellow;

        [Header("Day/Night Cycle")]
        [SerializeField] private DayNightCycle dayNightCycle;
        [SerializeField] private float turnOnTime = 18f; // 6 PM
        [SerializeField] private float turnOffTime = 6f; // 6 AM

        private void Start()
        {
            if (autoFindLights)
            {
                streetLights = GetComponentsInChildren<Light>();
            }

            if (dayNightCycle == null)
            {
                dayNightCycle = FindObjectOfType<DayNightCycle>();
            }

            UpdateLights();
        }

        private void Update()
        {
            if (dayNightCycle != null)
            {
                UpdateLights();
            }
        }

        private void UpdateLights()
        {
            if (dayNightCycle == null || streetLights == null) return;

            float currentTime = dayNightCycle.GetCurrentTime();
            bool shouldBeOn = IsNightTime(currentTime);

            foreach (Light light in streetLights)
            {
                if (light != null)
                {
                    light.enabled = shouldBeOn;
                    if (shouldBeOn)
                    {
                        light.intensity = lightIntensity;
                        light.color = lightColor;
                    }
                }
            }
        }

        private bool IsNightTime(float time)
        {
            return time >= turnOnTime || time < turnOffTime;
        }

        public void SetLightsEnabled(bool enabled)
        {
            foreach (Light light in streetLights)
            {
                if (light != null)
                {
                    light.enabled = enabled;
                }
            }
        }
    }
}

