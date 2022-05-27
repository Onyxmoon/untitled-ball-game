using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public float health = 1.0f, energy = 1.0f;
    private float currentHealth = 1.0f, currentEnergy = 1.0f;
    
    private Image healthBar, energyBar;
    
    void OnEnable()
    {
        healthBar = GameObject.Find("Health/HealthBarImage").GetComponent<Image>();
        energyBar = GameObject.Find("Energy/EnergyBarImage").GetComponent<Image>();
    }
    
    void LateUpdate()
    {
        if (Math.Abs(health - currentHealth) > 0.001f)
        {
            currentHealth = Mathf.MoveTowards(currentHealth, health, Time.deltaTime);
            healthBar.fillAmount = currentHealth;
        }
        else if (Math.Abs(energy - currentEnergy) > 0.001f)
        {
            currentEnergy = Mathf.MoveTowards(currentEnergy, energy, Time.deltaTime);
            energyBar.fillAmount = currentEnergy;
        }
    }
    
    public void OnHealthChanged(float healthInPercentile)
    {
        health = healthInPercentile;
    }
    
    public void OnEnergyChanged(float energyInPercentile)
    {
        energy = energyInPercentile;
    }
    
    
}
