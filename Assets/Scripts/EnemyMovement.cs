using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player; // Arrastraremos al jugador aquí en el Inspector
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player != null)
        {    
            // Le decimos al agente que su destino es la posición del jugador
            navMeshAgent.SetDestination(player.position);
        }
    }
}