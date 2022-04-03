using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 speed = new Vector3(0, 0, 0);
    public Vector3 pathLength = new Vector3(0, 0, 0);
    // Start is called before the first frame update
    private Rigidbody rb;
    private Vector3 distanceMoved = new Vector3 (0,0,0);
    private Vector3 internalSpeed;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        internalSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        Vector3 currentPosition = transform.position;
        // X
        if (distanceMoved.x >= pathLength.x)
        {
            internalSpeed.x = -speed.x;
        }
        if (distanceMoved.x <= 0)
        {
            internalSpeed.x = speed.x;
        }
        // Y
        if (distanceMoved.y >= pathLength.y)
        {
            internalSpeed.y = -speed.y;
        }
        if (distanceMoved.y <= 0.01)
        {
            internalSpeed.y = speed.y;
        }
        // Z
        if (distanceMoved.z >= pathLength.z)
        {
            internalSpeed.z = -speed.z;
        }
        if (distanceMoved.z <= 0.01)
        {
            internalSpeed.z = speed.z;
        }
        distanceMoved += internalSpeed;
        rb.MovePosition(currentPosition + internalSpeed);
    }
}
