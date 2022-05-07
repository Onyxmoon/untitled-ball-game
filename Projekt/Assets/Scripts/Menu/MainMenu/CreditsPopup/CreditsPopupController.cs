using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CreditsPopupController : MonoBehaviour
{

    private UIDocument _uiDocument;
    private Button _buttonBack;
    
    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;
    

    #region Prepare menu
    
    void OnEnable()
    {
        // Get components
        _uiDocument = GetComponent<UIDocument>();
        soundAudioSource = GetComponent<AudioSource>();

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
    
    
    
    #endregion

    #region Actions

    private void ButtonBackOnClicked()
    {
        Destroy(gameObject);
    }

    #endregion

    
}
