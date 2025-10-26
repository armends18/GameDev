using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavNPC_Animated : MonoBehaviour
{
    public List<Transform> positionsNAV = new List<Transform>();
    NavMeshAgent NPC_NAV;
    int i = 0;

    Animator anim;

    void Start()
    {
        NPC_NAV = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, positionsNAV[i].position) < 3f)
        {
            i++;
            anim.SetBool("walk",false);
            if (i >= positionsNAV.Count)
            {
                i = 0;
            }
        }
        else
        {
            anim.SetBool("walk",true);
            NPC_NAV.destination = positionsNAV[i].position;
        }
    }
}
