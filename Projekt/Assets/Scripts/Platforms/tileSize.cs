using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(Collider))]
public class TileSize : MonoBehaviour
{
    Collider myCollider;
    MovingPlatform movingPlatform;
    public Vector3 center;
    public Vector3 size;
    public Vector3 min;
    public Vector3 max;
    
    void Start()
    {
    myCollider = GetComponent<Collider>();
    
    }

    
    void Update()
    {
        if(!Application.IsPlaying(gameObject))
        {
            center = myCollider.bounds.center;
            size = myCollider.bounds.size;
            min = myCollider.bounds.min;
            max = myCollider.bounds.max;
            movingPlatform = GetComponent<MovingPlatform>();
            if(movingPlatform != null)
            {
                min = min + movingPlatform.getLowPos();
                max = max + movingPlatform.getHighPos();
            }
        }
    }
}
