using UnityEngine;
using UnityEngine.UI;

namespace GTAPrototype.UI
{
    public class Minimap : MonoBehaviour
    {
        [Header("Minimap Settings")]
        [SerializeField] private RectTransform minimapRect;
        [SerializeField] private RectTransform playerIcon;
        [SerializeField] private Camera minimapCamera;
        [SerializeField] private float mapScale = 50f;
        [SerializeField] private bool rotateWithPlayer = true;

        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private LayerMask minimapLayer;

        private void Start()
        {
            if (player == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                    player = playerObj.transform;
            }

            if (minimapCamera != null)
            {
                minimapCamera.orthographicSize = mapScale;
                minimapCamera.cullingMask = minimapLayer;
            }
        }

        private void LateUpdate()
        {
            if (player == null || minimapCamera == null) return;

            // Update camera position
            Vector3 cameraPos = player.position;
            cameraPos.y = minimapCamera.transform.position.y;
            minimapCamera.transform.position = cameraPos;

            // Rotate camera with player if enabled
            if (rotateWithPlayer)
            {
                minimapCamera.transform.rotation = Quaternion.Euler(90, player.eulerAngles.y, 0);
            }
            else
            {
                minimapCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
            }

            // Update player icon rotation
            if (playerIcon != null)
            {
                if (rotateWithPlayer)
                {
                    playerIcon.rotation = Quaternion.identity;
                }
                else
                {
                    playerIcon.rotation = Quaternion.Euler(0, 0, -player.eulerAngles.y);
                }
            }
        }

        public void SetPlayer(Transform playerTransform)
        {
            player = playerTransform;
        }

        public void SetMapScale(float scale)
        {
            mapScale = scale;
            if (minimapCamera != null)
            {
                minimapCamera.orthographicSize = mapScale;
            }
        }
    }
}

