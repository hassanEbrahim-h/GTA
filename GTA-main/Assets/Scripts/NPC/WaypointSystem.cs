using UnityEngine;

namespace GTAPrototype.NPC
{
    public class WaypointSystem : MonoBehaviour
    {
        [Header("Waypoint Settings")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop = true;
        [SerializeField] private Color waypointColor = Color.cyan;
        [SerializeField] private float waypointSize = 0.5f;

        public Transform[] Waypoints => waypoints;
        public bool Loop => loop;

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length < 2) return;

            Gizmos.color = waypointColor;

            // Draw waypoints
            foreach (Transform waypoint in waypoints)
            {
                if (waypoint != null)
                {
                    Gizmos.DrawSphere(waypoint.position, waypointSize);
                }
            }

            // Draw connections
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;

                int nextIndex = loop ? (i + 1) % waypoints.Length : i + 1;
                
                if (nextIndex < waypoints.Length && waypoints[nextIndex] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[nextIndex].position);
                }
            }
        }
    }
}

