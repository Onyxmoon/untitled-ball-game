using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSounds : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
{

    public AudioClip onPressed, onHover;
    private AudioSource _audioSource;

    private void Start()
    {
        _audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void OnPointerEnter( PointerEventData ped ) {
        _audioSource.PlayOneShot(onHover);
    }
 
    public void OnPointerDown( PointerEventData ped ) {
        _audioSource.PlayOneShot(onPressed);
    }    
}
