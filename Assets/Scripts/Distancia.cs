using UnityEngine;
using UnityEngine.AI;

public class Distancia : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    public float rangoCerca = 3.0f;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= rangoCerca)
            {
                navMeshAgent.SetDestination(player.position);
                navMeshAgent.isStopped = false;
                Debug.Log("Jugador cerca ");
            }
            else
            {
                navMeshAgent.isStopped = true;
                Debug.Log("Jugador lejos");
            }
        }
    }
}