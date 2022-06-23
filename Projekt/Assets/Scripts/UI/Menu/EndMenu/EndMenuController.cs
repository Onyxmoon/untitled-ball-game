using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class EndMenuController : MonoBehaviour
{

    private UIDocument _uiDocument;
    private Button _buttonMenu;
    private TextElement _textTime, _textProgress;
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
        #if !UNITY_EDITOR
        if (SaveGame.PersistedObjectExists("HighscoreDatabase"))
        {
            _highscoreDatabase = SaveGame.LoadObject<HighscoreDatabase>("HighscoreDatabase");
        }
        #endif
        
        // Get scene controller
        _sceneController = SceneController.Instance;
        
        // Get ui document
        _uiDocument = GetComponent<UIDocument>();

        // Bind ui elements
        _buttonMenu = _uiDocument.rootVisualElement.Q<Button>("Button_Menu");
        _textTime = _uiDocument.rootVisualElement.Q<TextElement>("Time");
        _textProgress = _uiDocument.rootVisualElement.Q<TextElement>("Progress");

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


        // Database
        var database = _highscoreDatabase.GetHighscoreDatabase();
        // Complete time
        var t = new TimeSpan();
        database.ForEach(data => t = t.Add(TimeSpan.FromSeconds(data.neededTime)));
        var timeHuman = $"{t.Hours:D2}h:{t.Minutes:D2}m:{t.Seconds:D2}s:{t.Milliseconds:D3}ms";
        _textTime.text = timeHuman;
        
        // Complete progress
        var p = database.Sum(data => data.levelProgress) / database.Count;
        var progressHuman = $"({p*100:F1}%)";
        _textProgress.text = progressHuman;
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
