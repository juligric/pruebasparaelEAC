using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AI;

public class NavMesh : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] float damageDistance = 2f;
    [SerializeField] int damageAmount = 10;
    [SerializeField] Animator anim; // opcional

    RaycastSight sight;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        sight = GetComponentInChildren<RaycastSight>();
    }

    void Update()
    {
        if (sight.canSeePlayer)
        {
            // Persigue al jugador
            agent.destination = sight.player.position;

            // Si está cerca, da daño
            float distance = Vector3.Distance(transform.position, sight.player.position);
            if (distance <= damageDistance)
            {
                sight.player.GetComponent<player>().TakeDamage(damageAmount);
            }
        }
        else
        {
            // Patrulla o se queda quieto
            agent.destination = transform.position; // queda quieto si no ve al jugador
        }

        if (anim != null)
            anim.SetFloat("Speed", agent.velocity.magnitude);
    }
}



//

