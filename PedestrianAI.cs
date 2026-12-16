using UnityEngine;
using UnityEngine.AI;

namespace GTAPrototype.NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Animator))]
    public class PedestrianAI : MonoBehaviour
    {
        [Header("AI Settings")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float detectionRadius = 5f;
        [SerializeField] private float avoidanceRadius = 3f;
        [SerializeField] private LayerMask avoidanceLayers;

        [Header("Waypoints")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float waypointReachDistance = 1f;
        [SerializeField] private float idleTime = 2f;

        private NavMeshAgent agent;
        private Animator animator;
        private int currentWaypointIndex = 0;
        private float idleTimer = 0f;
        private bool isIdle = false;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            agent.speed = walkSpeed;
        }

        private void Start()
        {
            if (waypoints != null && waypoints.Length > 0)
            {
                SetDestination(waypoints[0].position);
            }
        }

        private void Update()
        {
            if (isIdle)
            {
                HandleIdle();
                return;
            }

            AvoidObstacles();
            CheckWaypointReached();
            UpdateAnimations();
        }

        private void AvoidObstacles()
        {
            Collider[] obstacles = Physics.OverlapSphere(transform.position, avoidanceRadius, avoidanceLayers);
            
            if (obstacles.Length > 0)
            {
                Vector3 avoidanceDirection = Vector3.zero;
                int validObstacles = 0;

                foreach (Collider obstacle in obstacles)
                {
                    Vector3 direction = transform.position - obstacle.transform.position;
                    float distance = direction.magnitude;
                    
                    if (distance > 0.1f)
                    {
                        avoidanceDirection += direction.normalized / distance;
                        validObstacles++;
                    }
                }

                if (validObstacles > 0)
                {
                    avoidanceDirection /= validObstacles;
                    Vector3 newDestination = transform.position + avoidanceDirection * avoidanceRadius;
                    
                    if (NavMesh.SamplePosition(newDestination, out NavMeshHit hit, avoidanceRadius, NavMesh.AllAreas))
                    {
                        agent.SetDestination(hit.position);
                    }
                }
            }
        }

        private void CheckWaypointReached()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            if (!agent.pathPending && agent.remainingDistance < waypointReachDistance)
            {
                StartIdle();
                MoveToNextWaypoint();
            }
        }

        private void MoveToNextWaypoint()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            SetDestination(waypoints[currentWaypointIndex].position);
        }

        private void SetDestination(Vector3 destination)
        {
            if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                isIdle = false;
                idleTimer = 0f;
            }
        }

        private void StartIdle()
        {
            isIdle = true;
            idleTimer = 0f;
            agent.isStopped = true;
        }

        private void HandleIdle()
        {
            idleTimer += Time.deltaTime;
            
            if (idleTimer >= idleTime)
            {
                isIdle = false;
                agent.isStopped = false;
            }
        }

        private void UpdateAnimations()
        {
            if (animator == null) return;

            float speed = agent.velocity.magnitude;
            animator.SetFloat("Speed", speed);
            animator.SetBool("IsIdle", isIdle);
        }

        public void SetWaypoints(Transform[] newWaypoints)
        {
            waypoints = newWaypoints;
            currentWaypointIndex = 0;
            if (waypoints != null && waypoints.Length > 0)
            {
                SetDestination(waypoints[0].position);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
        }
    }
}

