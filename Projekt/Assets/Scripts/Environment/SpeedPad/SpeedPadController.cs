using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPadController : MonoBehaviour
{
    public float boostSpeed = 2;
    
    private PlayerControl _control;
    private float _oldSpeed;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        if (other.CompareTag("Player"))
        {
            _control = other.GetComponent<PlayerControl>();
            _oldSpeed = _control.speedFactor;
            _control.speedFactor = _oldSpeed * boostSpeed;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<PlayerControl>() == _control)
        {
            StartCoroutine(ContinuousSlowdown(_control, _oldSpeed));
        }
    }

    private static IEnumerator ContinuousSlowdown(PlayerControl control, float oldSpeed)
    {
        while (control.speedFactor > oldSpeed)
        {
            control.speedFactor = Mathf.MoveTowards(control.speedFactor, oldSpeed, 0.05f);
            yield return null;
        }

        control.speedFactor = oldSpeed;
        Debug.Log("Finished");
    }
}
