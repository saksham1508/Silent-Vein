using UnityEngine;
using UnityEngine.AI;
using SilentVein.Systems.Enemies;

namespace SilentVein.Gameplay.AI
{
    // Minimal FSM stub for prototype
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAgent : MonoBehaviour
    {
        public EnemyDefinition def;

        private NavMeshAgent agent;
        private Transform target; // player ref injected at runtime

        private enum State { Idle, Patrol, Investigate, Chase, Attack }
        private State state = State.Idle;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (def != null)
            {
                agent.speed = def.moveSpeed;
            }
        }

        private void Update()
        {
            switch (state)
            {
                case State.Idle:
                    // TODO: idle behavior
                    break;
                case State.Investigate:
                    // TODO: move to last noise pos
                    break;
                case State.Chase:
                    if (target) agent.SetDestination(target.position);
                    break;
                case State.Attack:
                    // TODO: attack animation/damage
                    break;
            }
        }

        public void SetTarget(Transform t) => target = t;

        // Called by noise system
        public void OnNoiseHeard(Vector3 pos, float intensity)
        {
            // TODO: transition to Investigate
            state = State.Investigate;
            agent.SetDestination(pos);
        }
    }
}