using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(Collider))]
public class TileSize : MonoBehaviour
{
    Collider collider;
    MovingPlatform movingPlatform;
    public Vector3 center;
    public Vector3 size;
    public Vector3 min;
    public Vector3 max;
    
    void Start()
    {
    collider = GetComponent<Collider>();
    
    }

    
    void Update()
    {
        if(!Application.IsPlaying(gameObject))
        {
            center = collider.bounds.center;
            size = collider.bounds.size;
            min = collider.bounds.min;
            max = collider.bounds.max;
            movingPlatform = GetComponent<MovingPlatform>();
            if(movingPlatform != null)
            {
                min = min + movingPlatform.getLowPos();
                max = max + movingPlatform.getHighPos();
            }
        }
    }
}
