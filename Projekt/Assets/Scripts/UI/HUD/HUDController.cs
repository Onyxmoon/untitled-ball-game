using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    private float _health = 1.0f, _energy = 1.0f;
    private float _currentHealth = 1.0f, _currentEnergy = 1.0f;
    private Image _healthBar, _energyBar;
    private TextMeshProUGUI _bitCounter;
    private GameManager _gameManager;

    private void OnEnable()
    {
        _healthBar = GameObject.Find("Health/HealthBarImage").GetComponent<Image>();
        _energyBar = GameObject.Find("Energy/EnergyBarImage").GetComponent<Image>();
        _bitCounter = GameObject.Find("Bits/BitsLabel (TMP)/Text (TMP)").GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
        RegisterListenersOnGameManager();
    }
    
    private void RegisterListenersOnGameManager()
    {
        UnityEventTools.AddPersistentListener(_gameManager.onHealthDeltaChanged, OnHealthChanged);
        UnityEventTools.AddPersistentListener(_gameManager.onEnergyDeltaChanged, OnEnergyChanged);
        UnityEventTools.AddPersistentListener(_gameManager.onBitsDeltaChanged, OnBitsChanged);
    }

    private void LateUpdate()
    {
        if (Math.Abs(_health - _currentHealth) > 0.001f)
        {
            _currentHealth = Mathf.MoveTowards(_currentHealth, _health, Time.deltaTime);
            _healthBar.fillAmount = _currentHealth;
        }
        else if (Math.Abs(_energy - _currentEnergy) > 0.001f)
        {
            _currentEnergy = Mathf.MoveTowards(_currentEnergy, _energy, Time.deltaTime);
            _energyBar.fillAmount = _currentEnergy;
        }
    }
    
    public void OnHealthChanged(float healthInPercentile)
    {
        _health = healthInPercentile;
    }
    
    public void OnEnergyChanged(float energyInPercentile)
    {
        _energy = energyInPercentile;
    }
    
    public void OnBitsChanged(int currentBits)
    {
        _bitCounter.text = currentBits.ToString();
    }
    
    
}
