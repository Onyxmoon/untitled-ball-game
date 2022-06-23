using System;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class Player : MonoBehaviour
{

    private GameManager _gameManager;
    private PlayerInput _playerInput;

    private void Start()
    {
        _gameManager = GameManager.Instance;
        _playerInput = GetComponent<PlayerInput>();
        
        RegisterListenersOnGameManager();
    }

    private void RegisterListenersOnGameManager()
    {
        #if UNITY_EDITOR
        UnityEventTools.AddPersistentListener(_gameManager.onLevelFailed, OnLevelFailed);
        UnityEventTools.AddPersistentListener(_gameManager.onLevelFinished, OnLevelFinished);
        #else
        _gameManager.onLevelFailed.AddListener(OnLevelFailed);
        _gameManager.onLevelFinished.AddListener(OnLevelFinished);
        #endif
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Finish"))
        {
            GameManager.Instance.LevelFinish();
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            _gameManager.HealthDeltaChanged(-1.0f);
        }
    }

    public void OnLevelFailed(PlayerData playerData)
    {
        _playerInput.DeactivateInput();
    }

    public void OnLevelFinished(PlayerData playerData)
    {
        _playerInput.DeactivateInput();
    }



}
