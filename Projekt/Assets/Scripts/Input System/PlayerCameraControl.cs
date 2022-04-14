using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraControl : MonoBehaviour
{
    public Camera playerCameraPrefab;
    private Camera playerCamera;

    public Vector3 cameraPosition;
    public Vector3 cameraRotation;
  

    private void Awake()
    {
        playerCamera = Instantiate(playerCameraPrefab,
            transform.position,
            Quaternion.identity);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         
    }

    private void LateUpdate()
    {
        playerCamera.transform.position = transform.position + cameraPosition;
        playerCamera.transform.LookAt(this.transform);
    }
}
