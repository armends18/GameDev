using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    void Update()
    {
       
    }

    void OnTriggerEnter(Collider other){
        if (other.name == "PlayerArmature" && Pinca.GotPinca)
        {
           
            Destroy(gameObject);
        }
        if (other.name== "PlayerArmature" )
        {
            PlayerInfo.Damage();
        }
        
    }
}

