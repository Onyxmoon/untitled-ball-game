using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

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
    public UnityEvent<PlayerData> onLevelFailed = new UnityEvent<PlayerData>();
    public UnityEvent<PlayerData> onLevelFinished = new UnityEvent<PlayerData>();

    private PlayerData _playerData = new PlayerData();
    private MusicMode _musicMode = MusicMode.Background;
    private SceneController _sceneController;
    private HighscoreDatabase _highscoreDatabase;
    private AudioSource _audioSource;
    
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

    private void Start()
    {
        _sceneController = SceneController.Instance;
        _highscoreDatabase = Resources.Load<HighscoreDatabase>("HighscoreDatabase");
        Debug.Log(_highscoreDatabase);
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = 0.2f;
    }

    private void Update()
    {
        if (!_audioSource.isPlaying)
        {
            PlayRandomMusic();
        }
    }

    public void OnHealthDeltaChanged(float delta)
    {
        _playerData.Health = Mathf.Clamp01(_playerData.Health + delta);
        onHealthDeltaChanged.Invoke(_playerData.Health);
        
        if (_playerData.Health <= 0)
        {
            onLevelFailed.Invoke(_playerData);
        }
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
        onLevelFailed.Invoke(_playerData);
    }

    public void OnLevelFinish()
    {
        onLevelFinished.Invoke(_playerData);
        _highscoreDatabase.SaveHighscoreForLevel(_sceneController.GetSceneInformation().buildIndex, 
            TimeSpan.FromSeconds(Time.timeSinceLevelLoad));
    }

    public void ReturnToMenu()
    {
        _sceneController.LoadScene(0, LoadSceneMode.Single);
    }

    public void ReloadLevel()
    {
        _sceneController.ReloadScene();
    }
    
    public void NextLevel()
    {
        _sceneController.NextScene();
    }

    private void PlayRandomMusic()
    {
        List<AudioClip> clips;
        switch (_musicMode)
        {
            case MusicMode.Background: clips = _sceneController.GetBackgroundMusic(); break;
            case MusicMode.Battle: clips = _sceneController.GetBattleMusic(); break;
            default:
                clips = new List<AudioClip>(); break;
        }

        if (clips is {Count: >= 1})
        {
            _audioSource.clip = clips[Random.Range(0, clips.Count)];
            _audioSource.Play();
        }
    }
    
}

enum MusicMode
{
    Background,
    Battle
}
