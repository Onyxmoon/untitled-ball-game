using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{

    public UnityEvent OnFinished = new UnityEvent();

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collided");
        if (collision.collider.CompareTag("Finish"))
        {
            Debug.Log("Triggered");
            OnFinished.Invoke();
        }
    }


}
