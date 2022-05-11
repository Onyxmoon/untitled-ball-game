using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct PlayerData
{
    private string _name;
    private float _health;
    private float _energy;
    private int _bits;

    public string Name
    {
        get => _name;
        set => _name = value;
    }

    public float Health
    {
        get => _health;
        set => _health = value;
    }

    public float Energy
    {
        get => _energy;
        set => _energy = value;
    }

    public int Bits
    {
        get => _bits;
        set => _bits = value;
    }
}
