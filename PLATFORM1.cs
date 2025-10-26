using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLATFORM1 : MonoBehaviour
{
    private Vector3 startPos;
    private Vector3 tempPos;
    private float i = 0f;
    public bool isRight = false;
    public float distance = 1f;
    public float speed = 0.1f;
    void Start()
    {
        startPos = transform.position;
        tempPos = startPos;
    }
    void Update()
    {
        i += speed;
        if (!isRight)
        {
            tempPos.y  = startPos.y + (Mathf.Sin(i) * distance);
        }
        else
        {
            tempPos.z = startPos.z + (Mathf.Sin(i) * distance);
        }
        transform.position = tempPos;
        
    }
}
