using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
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

    #region Events

    public UnityEvent<float> onHealthChanged = new();
    public UnityEvent<float> onProgressChanged = new();
    public UnityEvent<int> onBitsDeltaChanged = new();
    public UnityEvent<PlayerData> onLevelFailed = new();
    public UnityEvent<PlayerData> onLevelFinished = new();
    public UnityEvent onLevelPaused = new();
    public UnityEvent onLevelUnpaused = new();
    public UnityEvent<float[]> onMusicSpectrumChanged = new();

    #endregion

    #region Attributes

    private SceneController _sceneController;
    
    private PlayerData _playerData;
    private MusicMode _musicMode = MusicMode.Background;
    
    private Camera _camera;
    
    private AudioAnalyzer _analyzer;
    private AudioSource _audioSource;
    
    private HighscoreDatabase _highscoreDatabase;

    private int _levelProgressUnits;

    #endregion

    #region Properties

    public bool IsLevelPaused { get; private set; } = false;

    #endregion
    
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
            _playerData.Bits = 0;
        }
            
    }

    private void Start()
    {
        _sceneController = SceneController.Instance;
        _highscoreDatabase = Resources.Load<HighscoreDatabase>("HighscoreDatabase");
        #if !UNITY_EDITOR
            if (SaveGame.PersistedObjectExists("HighscoreDatabase"))
            {
                _highscoreDatabase = SaveGame.LoadObject<HighscoreDatabase>("HighscoreDatabase");
            }
        #endif
        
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
        onHealthChanged.Invoke(_playerData.Health);
        
        if (_playerData.Health <= 0)
        {
            LevelFailed();
        }
    }
    
    public void BitsDeltaChanged(int delta)
    {
        _playerData.Bits = _playerData.Bits + delta >= 0 ? _playerData.Bits + delta : 0;
        onBitsDeltaChanged.Invoke(_playerData.Bits);
    }
    
    public void ProgressDeltaChanged(int progressUnits)
    {
        _playerData.ProgressUnits = Math.Clamp(_playerData.ProgressUnits + progressUnits, 0, _levelProgressUnits);
        onProgressChanged.Invoke((float)_playerData.ProgressUnits / _levelProgressUnits);
    }

    #endregion
    
    #region Collectible control

    public bool CollectObject(CollectibleType type)
    {
        switch (type)
        {
            case CollectibleType.Bit:
                BitsDeltaChanged(1);
                MakeProgress(CollectibleType.Bit);
                return true;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }
    
    #endregion

    #region Progress control

    public void RegisterForLevelProgress(int progressUnits)
    {
        _levelProgressUnits += progressUnits;
        onProgressChanged.Invoke((float)_playerData.ProgressUnits / _levelProgressUnits);
    }
    
    public void RegisterForLevelProgress(CollectibleType collectibleType)
    {
        RegisterForLevelProgress(collectibleType switch
        {
            CollectibleType.Bit => 1,
            _ => 0
        });
    }

    private void MakeProgress(CollectibleType collectibleType)
    {
        ProgressDeltaChanged(collectibleType switch
        {
            CollectibleType.Bit => 1,
            _ => 0
        });
        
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
            Time.timeSinceLevelLoad, 
            _levelProgressUnits == 0 ? 0 : (float)_playerData.ProgressUnits / _levelProgressUnits, 
            _playerData.Bits);
        #if !UNITY_EDITOR
            SaveGame.PersistObject(_highscoreDatabase, "HighscoreDatabase");
        #endif
        Time.timeScale = 0;
    }

    public void LevelPaused()
    {
        Time.timeScale = 0;
        IsLevelPaused = true;
        onLevelPaused.Invoke();
    }

    public void LevelUnpaused()
    {
        Time.timeScale = 1;
        IsLevelPaused = false;
        onLevelUnpaused.Invoke();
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
