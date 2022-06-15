using System;
using System.Linq;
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

    public UnityEvent<float> onHealthDeltaChanged = new();
    public UnityEvent<float> onEnergyDeltaChanged = new();
    public UnityEvent<int> onBitsDeltaChanged = new();
    public UnityEvent<PlayerData> onLevelFailed = new();
    public UnityEvent<PlayerData> onLevelFinished = new();
    public UnityEvent<float[]> onMusicSpectrumChanged = new();

    private PlayerData _playerData = new PlayerData();
    private MusicMode _musicMode = MusicMode.Background;
    private AudioAnalyzer _analyzer;
    private SceneController _sceneController;
    private HighscoreDatabase _highscoreDatabase;
    private AudioSource _audioSource;
    private Camera _camera;

    #region Control flow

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
        _audioSource = GetComponent<AudioSource>();
        _analyzer = GetComponent<AudioAnalyzer>();
        _analyzer.onSpectrumChanged.AddListener(spectrum => onMusicSpectrumChanged.Invoke(spectrum));
        _audioSource.volume = 0.2f;
    }

    private void Update()
    {
        if (!_audioSource.isPlaying)
        {
            PlayRandomMusic();
        }
    }

    #endregion

    #region Player attribute change

    public void HealthDeltaChanged(float delta)
    {
        _playerData.Health = Mathf.Clamp01(_playerData.Health + delta);
        onHealthDeltaChanged.Invoke(_playerData.Health);
        
        if (_playerData.Health <= 0)
        {
            onLevelFailed.Invoke(_playerData);
        }
    }
    
    public void EnergyDeltaChanged(float delta)
    {
        _playerData.Energy = Mathf.Clamp01(_playerData.Energy + delta);
        onEnergyDeltaChanged.Invoke(_playerData.Energy);
    }
    
    public void BitsDeltaChanged(int delta)
    {
        _playerData.Bits = _playerData.Bits + delta >= 0 ? _playerData.Bits + delta : 0;
        onBitsDeltaChanged.Invoke(_playerData.Bits);
    }

    #endregion
    
    #region Collectible control

    public bool CollectObject(CollectibleType type)
    {
        switch (type)
        {
            case CollectibleType.Bit:
                BitsDeltaChanged(1);
                return true;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }
    
    #endregion

    #region Scene and level control

    public void LevelFailed()
    {
        onLevelFailed.Invoke(_playerData);
        Time.timeScale = 0;
    }

    public void LevelFinish()
    {
        onLevelFinished.Invoke(_playerData);
        _highscoreDatabase.SaveHighscoreForLevel(_sceneController.GetSceneInformation().buildIndex, 
            TimeSpan.FromSeconds(Time.timeSinceLevelLoad));
        Time.timeScale = 0;
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1;
        _sceneController.LoadScene(0, LoadSceneMode.Single);
    }

    public void ReloadLevel()
    {
        Time.timeScale = 1;
        _sceneController.ReloadScene();
    }
    
    public void NextLevel()
    {
        Time.timeScale = 1;
        _sceneController.NextScene();
    }

    #endregion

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

internal enum MusicMode
{
    Background,
    Battle
}

public enum CollectibleType
{
    Bit
}
