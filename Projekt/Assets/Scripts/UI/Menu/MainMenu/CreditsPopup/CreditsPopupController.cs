using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class CreditsPopupController : MonoBehaviour
{

    private UIDocument _uiDocument;
    private VisualElement _canvas;
    private Button _buttonBack;
    
    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;
    

    #region Prepare menu
    
    void OnEnable()
    {
        // Get components
        _uiDocument = GetComponent<UIDocument>();
        _canvas = _uiDocument.rootVisualElement.Q("Canvas");
        soundAudioSource = GetComponent<AudioSource>();
        
        // Set transition
        _uiDocument.rootVisualElement.style.opacity = 0.0f;
        _uiDocument.rootVisualElement.experimental.animation.Start(0.0f, 1.0f, 500, 
            (element, f) =>
        {
            element.style.opacity = f;
        });
        
        // Bind ui elements
        _buttonBack = _uiDocument.rootVisualElement.Q<Button>("Button_Back");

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
        _buttonBack.clicked += ButtonBackOnClicked;
    }

    private void Start()
    {
        _canvas.style.opacity = new StyleFloat(1.0f);
    }

    #endregion

    #region Actions

    private void ButtonBackOnClicked()
    {
        Destroy(gameObject);
    }

    #endregion

    
}
