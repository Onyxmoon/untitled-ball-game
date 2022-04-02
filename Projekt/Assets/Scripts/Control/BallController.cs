using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Range(0.0f, 1.0f)]
    public float force = 1;
    
    // Start is called before the first frame update
    void Start()
    {
        

    }
    

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            GetComponent<Rigidbody>().AddForce(force,0,0,ForceMode.Acceleration);
        } else if (Input.GetKey(KeyCode.DownArrow))
        {
            GetComponent<Rigidbody>().AddForce(-force,0,0,ForceMode.Acceleration);
        } else if (Input.GetKey(KeyCode.LeftArrow))
        {
            GetComponent<Rigidbody>().AddForce(0,0,force,ForceMode.Acceleration);
        } else if (Input.GetKey(KeyCode.RightArrow))
        {
            GetComponent<Rigidbody>().AddForce(0,0,-force,ForceMode.Acceleration);
        }else if (Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Rigidbody>().AddForce(0,10,0,ForceMode.Impulse);
        }
    }
}
