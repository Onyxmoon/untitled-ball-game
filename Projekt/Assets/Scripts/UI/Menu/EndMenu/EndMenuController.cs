using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class EndMenuController : MonoBehaviour
{

    private UIDocument _uiDocument;
    private Button _buttonMenu;
    private TextElement _textTime;
    private SceneController _sceneController;
    private HighscoreDatabase _highscoreDatabase;

    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;
    
    #region Prepare menu

    private void OnEnable()
    {
        // Get highscore database
        _highscoreDatabase = Resources.Load<HighscoreDatabase>("HighscoreDatabase");
        
        // Get scene controller
        _sceneController = SceneController.Instance;
        
        // Get ui document
        _uiDocument = GetComponent<UIDocument>();

        // Bind ui elements
        _buttonMenu = _uiDocument.rootVisualElement.Q<Button>("Button_Menu");
        _textTime = _uiDocument.rootVisualElement.Q<TextElement>("Time");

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


        // Complete time
        var t = new TimeSpan();
        _highscoreDatabase.GetHighscoreDatabase().ForEach(data => t = t.Add(data.neededTime));
        var timeHuman = $"{t.Hours:D2}h:{t.Minutes:D2}m:{t.Seconds:D2}s:{t.Milliseconds:D3}ms";
        _textTime.text = timeHuman;

    }

    private void HookUpMenuEvents()
    {
        _buttonMenu.clicked += ButtonMenuOnclicked;
    }

    #endregion

    #region Button events
    

    private void ButtonMenuOnclicked()
    {
        StartCoroutine(LoadScene(0, LoadSceneMode.Single));
    }

    private IEnumerator LoadScene(int sceneId, LoadSceneMode mode)
    {
        yield return new WaitWhile(() => soundAudioSource.isPlaying);
        _sceneController.LoadScene(0, LoadSceneMode.Single);
    }

    #endregion
}
