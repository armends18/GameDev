using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyScript : MonoBehaviour
{
    public static bool GotKey = false;
    public Vector3 rotationDirection = new Vector3(0f,1f,0f);
    public Text gotKey;
   

    public void RotateObject(){
        gameObject.transform.Rotate(rotationDirection);
    }
    void OnTriggerEnter(Collider other){
        if(other.name=="PlayerArmature"){
            GotKey = true;
            gotKey.text = "The Holy Vase has been Obtained";
            Destroy(gameObject);
        }
    }
    void Update()
    {
        RotateObject();
    }
}
