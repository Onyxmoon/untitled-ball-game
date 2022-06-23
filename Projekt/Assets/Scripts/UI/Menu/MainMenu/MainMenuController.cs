using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class MainMenuController : MonoBehaviour
{

    private UIDocument _uiDocument;
    private Button _buttonStartGame, _buttonSelectLevel, _buttonSettings, _buttonCredits, _buttonQuit;
    private SceneController _sceneController;

    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;

    public GameObject creditsPopup;
    public GameObject settingsMenu;
    public GameObject levelMenu;
    
    #region Prepare menu

    private void OnEnable()
    {
        // Get scene controller
        _sceneController = SceneController.Instance;
        
        // Get ui document
        _uiDocument = GetComponent<UIDocument>();

        // Bind ui elements
        _buttonStartGame = _uiDocument.rootVisualElement.Q<Button>("Button_StartGame");
        _buttonSelectLevel = _uiDocument.rootVisualElement.Q<Button>("Button_SelectLevel");
        _buttonSettings = _uiDocument.rootVisualElement.Q<Button>("Button_Settings");
        _buttonCredits = _uiDocument.rootVisualElement.Q<Button>("Button_Credits");
        _buttonQuit = _uiDocument.rootVisualElement.Q<Button>("Button_Quit");

        PrepareMenuItems();
        HookUpMenuEvents();
    }

    private void PrepareMenuItems()
    {
        var allMenuButtons = _uiDocument.rootVisualElement.Query<Button>();
        // Set sound
        allMenuButtons.ForEach(button =>
        {
            button.RegisterCallback<MouseEnterEvent>(evt =>
            {
                soundAudioSource.PlayOneShot(audioClipButtonHoverSound);
            });
            
            // Set click sound
            button.clicked += delegate
            {
                soundAudioSource.PlayOneShot(audioClipButtonClickSound);
            };
        });

    }

    private void HookUpMenuEvents()
    {
        _buttonStartGame.clicked += ButtonStartGameOnclicked;
        _buttonSelectLevel.clicked += ButtonSelectLevelOnclicked;
        _buttonSettings.clicked += ButtonSettingsOnclicked;
        _buttonCredits.clicked += ButtonCreditsOnclicked;
        _buttonQuit.clicked += ButtonQuitOnclicked;
    }

    #endregion

    #region Button events

    private void ButtonQuitOnclicked()
    {
        Application.Quit();
    }

    private void ButtonCreditsOnclicked()
    {
        var controller = Instantiate(creditsPopup, gameObject.transform.parent);
        controller.GetComponent<CreditsPopupController>().soundAudioSource = soundAudioSource;
    }

    private void ButtonSettingsOnclicked()
    {
        var controller = Instantiate(settingsMenu, gameObject.transform.parent);
        controller.GetComponent<SettingsMenuController>().soundAudioSource = soundAudioSource;
    }

    private void ButtonSelectLevelOnclicked()
    {
        var controller = Instantiate(levelMenu, gameObject.transform.parent);
        controller.GetComponent<LevelMenuController>().soundAudioSource = soundAudioSource;
    }

    private void ButtonStartGameOnclicked()
    {
        StartCoroutine(LoadScene(0, LoadSceneMode.Single));
    }

    private IEnumerator LoadScene(int sceneId, LoadSceneMode mode)
    {
        yield return new WaitWhile(() => soundAudioSource.isPlaying);
        _sceneController.NextScene();
    }

    #endregion
}
