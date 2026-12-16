using UnityEngine;
using UnityEngine.Rendering;

namespace GTAPrototype.World
{
    public class DayNightCycle : MonoBehaviour
    {
        [Header("Time Settings")]
        [SerializeField] private float dayDurationMinutes = 24f;
        [SerializeField] private float startTime = 12f; // 12:00 PM
        [SerializeField] private bool autoStart = true;

        [Header("Sun Settings")]
        [SerializeField] private Light sun;
        [SerializeField] private Light moon;
        [SerializeField] private Gradient sunColor;
        [SerializeField] private Gradient ambientColor;
        [SerializeField] private AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0, 0, 0.5f, 1);

        [Header("Skybox")]
        [SerializeField] private Material skyboxMaterial;
        [SerializeField] private Gradient skyboxTint;

        private float currentTime;
        private bool isRunning;

        private void Start()
        {
            currentTime = startTime;
            isRunning = autoStart;

            if (sun == null)
                sun = RenderSettings.sun;

            if (moon == null)
            {
                GameObject moonObj = new GameObject("Moon");
                moon = moonObj.AddComponent<Light>();
                moon.type = LightType.Directional;
                moon.color = Color.cyan;
                moon.intensity = 0f;
                moon.transform.rotation = Quaternion.Euler(-90, 0, 0);
            }
        }

        private void Update()
        {
            if (!isRunning) return;

            // Advance time
            float timeStep = (24f / dayDurationMinutes) * Time.deltaTime / 60f;
            currentTime += timeStep;

            if (currentTime >= 24f)
                currentTime -= 24f;

            UpdateSunRotation();
            UpdateLighting();
        }

        private void UpdateSunRotation()
        {
            float sunAngle = (currentTime / 24f) * 360f - 90f;
            
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(sunAngle, 0, 0);
            }
        }

        private void UpdateLighting()
        {
            float normalizedTime = currentTime / 24f;

            // Update sun
            if (sun != null)
            {
                float intensity = sunIntensity.Evaluate(normalizedTime);
                sun.intensity = intensity;
                sun.color = sunColor.Evaluate(normalizedTime);
                sun.enabled = intensity > 0.01f;
            }

            // Update moon
            if (moon != null)
            {
                float moonIntensity = 1f - sunIntensity.Evaluate(normalizedTime);
                moon.intensity = moonIntensity * 0.3f;
                moon.enabled = moonIntensity > 0.01f;
            }

            // Update ambient
            RenderSettings.ambientLight = ambientColor.Evaluate(normalizedTime);
            RenderSettings.ambientIntensity = Mathf.Lerp(0.3f, 1f, sunIntensity.Evaluate(normalizedTime));

            // Update skybox
            if (skyboxMaterial != null)
            {
                skyboxMaterial.SetColor("_Tint", skyboxTint.Evaluate(normalizedTime));
            }
        }

        public float GetCurrentTime() => currentTime;
        public bool IsNightTime() => currentTime < 6f || currentTime > 18f;
        public void SetTime(float time) => currentTime = Mathf.Clamp(time, 0f, 24f);
        public void SetRunning(bool running) => isRunning = running;

        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                UpdateSunRotation();
                UpdateLighting();
            }
        }
    }
}

