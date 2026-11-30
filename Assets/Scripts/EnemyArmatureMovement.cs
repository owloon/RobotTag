using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts
{
    public class EnemyArmatureMovement : MonoBehaviour
    {
        public Transform player;

        private NavMeshAgent agent;
        private Animator animator;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();

            animator.SetBool("Grounded", true);
            animator.SetFloat("MotionSpeed", 1f);
        }

        void Update()
        {
            if (player == null || !agent.isOnNavMesh)
                return;

            agent.SetDestination(player.position);

            animator.SetFloat("Speed",
                agent.velocity.magnitude,
                0.1f,
                Time.deltaTime);
        }
    }
}