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
        if (!Application.IsPlaying(gameObject))
        {
            TileSize[] childrenTileSize = GetComponentsInChildren<TileSize>();
            center = myCollider.bounds.center;
            size = myCollider.bounds.size;
            min = myCollider.bounds.min;
            max = myCollider.bounds.max;
            movingPlatform = GetComponent<MovingPlatform>();
            if (movingPlatform != null)
            {
                min = min + movingPlatform.getLowPos();
                max = max + movingPlatform.getHighPos();
            }
            if (childrenTileSize.Length > 0)
            {
                for (int i = 0; i < childrenTileSize.Length; i++)
                {
                    min.x = Mathf.Min(min.x, childrenTileSize[i].min.x);
                    min.y = Mathf.Min(min.y, childrenTileSize[i].min.y);
                    min.z = Mathf.Min(min.z, childrenTileSize[i].min.z );
                    max.x = Mathf.Max(max.x, childrenTileSize[i].max.x);
                    max.y = Mathf.Max(max.y, childrenTileSize[i].max.y);
                    max.z = Mathf.Max(max.z, childrenTileSize[i].max.z);
                }
            }
            size.x = Mathf.Abs(max.x - min.x);
            size.y = Mathf.Abs(max.y - min.y);
            size.z = Mathf.Abs(max.z - min.z);


        }
    }
}
