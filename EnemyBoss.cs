using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss : MonoBehaviour
{
    private Vector3 startPos;
    private Vector3 tempPos;

    
    void Start()
    {
        startPos = transform.position;
        tempPos = startPos;
    }
    void Update()
    {
       
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "PlayerArmature" && Korrse.GotKorrse)
        {
            Destroy(gameObject);
        }
        else if (other.name == "PlayerArmature")
        {
            PlayerInfo.Damage2();
        }
    }
}

