using System;
using JetBrains.Annotations;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public static class Extensions
{

    public static T Next<T>(this T src) where T : struct
    {
        if (!typeof(T).IsEnum) throw new ArgumentException($"Argument {typeof(T).FullName} is not an Enum");

        var arr = (T[])Enum.GetValues(src.GetType());
        var j = Array.IndexOf<T>(arr, src) + 1;
        return (arr.Length==j) ? arr[0] : arr[j];            
    }

    public static CollisionInformation GetCollisionInformation(this Collision collision)
    {
        var collisionInformation = new CollisionInformation
        {
            contactPoint = collision.contactCount > 0 ? collision.GetContact(0) : null,
            collider = collision.collider,
            rigidbody = collision.rigidbody
        };

        return collisionInformation;
    }

    public class CollisionInformation
    {
        public ContactPoint? contactPoint;
        public Collider collider;
        [CanBeNull] public Rigidbody rigidbody;
    }
}
