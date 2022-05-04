using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            Debug.Log("Leider VERLOREN");
            SceneManager.LoadScene(0);
        }
    }



}
