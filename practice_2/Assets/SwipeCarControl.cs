using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeCarControl : MonoBehaviour
{
    float speed = 0;
    Vector2 startPos;

    Vector3 start_loc;

    void Start()
    {
        Application.targetFrameRate = 60;
        start_loc = transform.position;
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            this.startPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0)) { 
            Vector2 endPos = Input.mousePosition;
            float swipeLength = endPos.x - this.startPos.x;

            this.speed = swipeLength / 500f;

            // 효과음을 재생
            GetComponent<AudioSource>().Play();
        } 
        else if (Input.GetMouseButton(1))
        {
            transform.position = start_loc;
            this.speed = 0;
        }

        transform.Translate(this.speed, 0, 0);
        this.speed *= 0.98f;
    }
}
