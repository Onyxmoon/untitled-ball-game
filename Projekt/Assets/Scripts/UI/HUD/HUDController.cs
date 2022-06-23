using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class HUDController : MonoBehaviour
{
    private float _health = 1.0f, _progress;
    private float _currentHealth = 1.0f, _currentProgress;
    private Image _healthBar, _progressBar;
    private TextMeshProUGUI _bitCounter;
    private GameManager _gameManager;

    private void OnEnable()
    {
        _healthBar = GameObject.Find("Health/HealthBarImage").GetComponent<Image>();
        _progressBar = GameObject.Find("Progress/ProgressBarImage").GetComponent<Image>();
        _bitCounter = GameObject.Find("Bits/BitsLabel (TMP)/Text (TMP)").GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
        RegisterListenersOnGameManager();
    }

    private void RegisterListenersOnGameManager()
    {
        #if UNITY_EDITOR
            UnityEventTools.AddPersistentListener(_gameManager.onHealthChanged, OnHealthChanged);
            UnityEventTools.AddPersistentListener(_gameManager.onProgressChanged, OnProgressChanged);
            UnityEventTools.AddPersistentListener(_gameManager.onBitsDeltaChanged, OnBitsChanged);
        #else
            _gameManager.onHealthChanged.AddListener(OnHealthChanged);
            _gameManager.onProgressChanged.AddListener(OnProgressChanged);
            _gameManager.onBitsDeltaChanged.AddListener(OnBitsChanged);
        #endif
    }

    private void LateUpdate()
    {
        if (Math.Abs(_health - _currentHealth) > 0.001f)
        {
            _currentHealth = Mathf.MoveTowards(_currentHealth, _health, Time.unscaledDeltaTime);
            _healthBar.fillAmount = _currentHealth;
        }
        else if (Math.Abs(_progress - _currentProgress) > 0.001f)
        {
            _currentProgress = Mathf.MoveTowards(_currentProgress, _progress, Time.unscaledDeltaTime);
            _progressBar.fillAmount = _currentProgress;
        }
    }

    public void OnHealthChanged(float healthInPercentile)
    {
        _health = healthInPercentile;
    }

    public void OnProgressChanged(float progressInPercentile)
    {
        _progress = progressInPercentile;
    }

    public void OnBitsChanged(int currentBits)
    {
        _bitCounter.text = currentBits.ToString();
    }
}