using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class EnemyController : MonoBehaviour
{

    public Transform player;
    public NavMeshAgent navMeshAgent;
    // Update is called once per frame
    void Update()
    {
        if(player !=null)
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
}
