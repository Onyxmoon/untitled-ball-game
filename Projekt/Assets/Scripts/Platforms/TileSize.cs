using System.Collections;
using System.Linq;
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
            RecalculateTileSize();
        }
    }
    public void RecalculateTileSize()
    {
        TileSize[] childrenTileSize = GetComponentsInChildren<TileSize>();
        if(myCollider != null)
        {
        center = myCollider.bounds.center;
        size = myCollider.bounds.size;
        min = myCollider.bounds.min;
        max = myCollider.bounds.max;
        }
        if (childrenTileSize.Length > 0)
        {
            min.x = Mathf.Min(childrenTileSize.Min(c => c.min.x), min.x);
            min.y = Mathf.Min(childrenTileSize.Min(c => c.min.y), min.y);
            min.z = Mathf.Min(childrenTileSize.Min(c => c.min.z), min.z);
            max.x = Mathf.Max(childrenTileSize.Max(c => c.max.x), max.x);
            max.y = Mathf.Max(childrenTileSize.Max(c => c.max.y), max.y);
            max.z = Mathf.Max(childrenTileSize.Max(c => c.max.z), max.z);
        }
        movingPlatform = GetComponent<MovingPlatform>();
        if (movingPlatform != null)
        {
            min = min + movingPlatform.getLowPos();
            max = max + movingPlatform.getHighPos();
        }
        size.x = Mathf.Abs(max.x - min.x);
        size.y = Mathf.Abs(max.y - min.y);
        size.z = Mathf.Abs(max.z - min.z);
    }
}
