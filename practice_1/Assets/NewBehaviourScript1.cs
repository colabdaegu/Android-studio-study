using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript1 : MonoBehaviour
{
    float rotSpeed = 0;
    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            this.rotSpeed = -10;

        }
        if (Input.GetMouseButton(2))
        {
            this.rotSpeed = 0;
        }

        transform.Rotate(0, 0, this.rotSpeed);
        //this.rotSpeed *= 0.96f;


    }
}
