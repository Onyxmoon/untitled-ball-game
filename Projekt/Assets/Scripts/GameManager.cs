using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    // Singleton
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("GameManager was not created");
            }

            return _instance;
        }
    }
    
    public UnityEvent<float> onHealthDeltaChanged = new UnityEvent<float>();
    public UnityEvent<float> onEnergyDeltaChanged = new UnityEvent<float>();
    public UnityEvent<int> onBitsDeltaChanged = new UnityEvent<int>();
    public UnityEvent onLevelFailed = new UnityEvent();
    public UnityEvent onLevelSucceed = new UnityEvent();

    private PlayerData _playerData = new PlayerData();


    private void Awake()
    {
        if (_instance)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            _playerData.Name = "Player";
            _playerData.Health = 1.0f;
            _playerData.Energy = 1.0f;
            _playerData.Bits = 0;
        }
            
    }

    public void OnFinished()
    {
        Debug.Log("Do something");
    }

    public void OnHealthDeltaChanged(float delta)
    {
        _playerData.Health = Mathf.Clamp01(_playerData.Health + delta);
        onHealthDeltaChanged.Invoke(_playerData.Health);
    }
    
    public void OnEnergyDeltaChanged(float delta)
    {
        _playerData.Energy = Mathf.Clamp01(_playerData.Energy + delta);
        onEnergyDeltaChanged.Invoke(_playerData.Energy);
    }
    
    public void OnBitsDeltaChanged(int delta)
    {
        _playerData.Bits = _playerData.Bits + delta >= 0 ? _playerData.Bits + delta : 0;
        onBitsDeltaChanged.Invoke(_playerData.Bits);
    }

    public void OnLevelFailed()
    {
        onLevelFailed.Invoke();
    }

    public void OnLevelSuccess()
    {
        onLevelSucceed.Invoke();
    }
    
}
