using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using UnityEngine.Audio;

public class LevelMenuController : MonoBehaviour
{

    #region General properties

    private UIDocument _uiDocument;
    private Button _buttonClose;

    public AudioMixer audioMixer;
    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;

    #endregion

    #region Visual Elements

    // Level list
    private ListView _levelList;

    #endregion
    
    #region Prepare menu
    
    void OnEnable()
    {
        // Get components
        _uiDocument = GetComponent<UIDocument>();
        soundAudioSource = GetComponent<AudioSource>();
        
        // Set transition
        _uiDocument.rootVisualElement.style.opacity = 0.0f;
        _uiDocument.rootVisualElement.experimental.animation.Start(0.0f, 1.0f, 500, 
            (element, f) =>
            {
                element.style.opacity = f;
            });
        
        // Bind ui elements
        _buttonClose = _uiDocument.rootVisualElement.Q<Button>("Button_Close");
        _levelList = _uiDocument.rootVisualElement.Q<ListView>("LevelList");

        PrepareMenuItems();
        HookUpMenuEvents();
    }
    
    private void PrepareMenuItems()
    {
        var allMenuButtons = _uiDocument.rootVisualElement.Query<Button>();
        // Set sound
        allMenuButtons.ForEach(button =>
        {
            if (audioClipButtonHoverSound)
            {
                button.RegisterCallback<MouseEnterEvent>(delegate(MouseEnterEvent evt)
                {
                    soundAudioSource.PlayOneShot(audioClipButtonHoverSound);
                });
            }
            
            if (audioClipButtonClickSound)
            {
                button.clicked += delegate
                {
                    soundAudioSource.PlayOneShot(audioClipButtonClickSound);
                };
            }
        });
    }

    private void HookUpMenuEvents()
    {
        _buttonClose.clicked += ButtonCloseOnClicked;
    }

    #endregion

    #region Actions

    private void ButtonCloseOnClicked()
    {
        var durationMs = 500;
        _uiDocument.rootVisualElement.experimental.animation.Start(1.0f, 0.0f, durationMs, 
            (element, f) =>
            {
                element.style.opacity = f;
            });
        Destroy(gameObject, durationMs / 1000f);
    }

    #endregion
}
