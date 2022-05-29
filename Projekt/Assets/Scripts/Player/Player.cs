using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    private GameManager _gameManager;

    private void Start()
    {
        _gameManager = GameManager.Instance;
        _gameManager.onLevelFailed.AddListener(OnLevelFailed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Finish"))
        {
            GameManager.Instance.OnLevelFinish();
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            _gameManager.OnHealthDeltaChanged(-1.0f);
        }
    }

    public void OnLevelFailed(PlayerData playerData)
    {
        Debug.Log("DEATH");
    }



}
