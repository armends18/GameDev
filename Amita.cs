using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Amita : MonoBehaviour
{
    public Vector3 RightDirection = new Vector3(0f, 1f, 0f);

    public void Rotate()
    {
        gameObject.transform.Rotate(RightDirection);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "PlayerArmature")
        {
            Destroy(gameObject);
        }
        if (other.name == "PlayerArmature")
        {
            ThirdPersonController.Speedie();
        }
    }
    void Update()
    {
        Rotate();

    }

}
