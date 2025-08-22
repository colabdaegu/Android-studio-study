using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    Rigidbody2D rbody;
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        rbody.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(2))
        {
            rbody.velocity = new Vector3(-10, 5, 0);
        }else if (Input.GetMouseButton(0))
        {
            rbody.velocity = new Vector3(10, 5, 0);
        }
        else
        {
        }
    }
}
