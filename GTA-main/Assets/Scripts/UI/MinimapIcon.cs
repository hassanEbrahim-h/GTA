using UnityEngine;
using UnityEngine.UI;

namespace GTAPrototype.UI
{
    public class MinimapIcon : MonoBehaviour
    {
        [Header("Icon Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private RectTransform minimapRect;
        [SerializeField] private Camera minimapCamera;
        [SerializeField] private float iconScale = 1f;
        [SerializeField] private bool rotateWithTarget = false;

        private RectTransform iconRect;
        private Image iconImage;

        private void Awake()
        {
            iconRect = GetComponent<RectTransform>();
            iconImage = GetComponent<Image>();
        }

        private void Start()
        {
            if (minimapRect == null)
            {
                Minimap minimap = FindObjectOfType<Minimap>();
                if (minimap != null)
                {
                    minimapRect = minimap.GetComponent<RectTransform>();
                }
            }

            if (minimapCamera == null)
            {
                minimapCamera = Camera.main;
            }
        }

        private void LateUpdate()
        {
            if (target == null || minimapRect == null || minimapCamera == null) return;

            UpdateIconPosition();
            UpdateIconRotation();
        }

        private void UpdateIconPosition()
        {
            Vector3 viewportPos = minimapCamera.WorldToViewportPoint(target.position);
            
            if (viewportPos.z < 0)
            {
                // Target is behind camera, hide icon
                if (iconImage != null)
                    iconImage.enabled = false;
                return;
            }

            if (iconImage != null)
                iconImage.enabled = true;

            Vector2 minimapSize = minimapRect.sizeDelta;
            Vector2 iconPos = new Vector2(
                (viewportPos.x - 0.5f) * minimapSize.x,
                (viewportPos.y - 0.5f) * minimapSize.y
            );

            iconRect.anchoredPosition = iconPos;
            iconRect.localScale = Vector3.one * iconScale;
        }

        private void UpdateIconRotation()
        {
            if (!rotateWithTarget || target == null) return;

            iconRect.rotation = Quaternion.Euler(0, 0, -target.eulerAngles.y);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetColor(Color color)
        {
            if (iconImage != null)
            {
                iconImage.color = color;
            }
        }
    }
}

