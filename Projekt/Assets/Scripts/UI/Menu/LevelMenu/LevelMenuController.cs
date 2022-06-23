using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using UnityEngine.SceneManagement;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class LevelMenuController : MonoBehaviour
{

    #region General properties

    private UIDocument _uiDocument;
    private SceneController _sceneController;

    public VisualTreeAsset levelListItem;
    public AudioSource soundAudioSource;
    public AudioClip audioClipButtonHoverSound;
    public AudioClip audioClipButtonClickSound;

    #endregion

    #region Visual Elements
    
    private Button _buttonClose;
    
    // Level list
    private ListView _levelListView;
    private List<SceneData> _levelList;
    private HighscoreDatabase _highscoreDatabase;

    #endregion
    
    #region Prepare menu
    
    void OnEnable()
    {
        // Get data sources
        _sceneController = SceneController.Instance;
        _highscoreDatabase = Resources.Load<HighscoreDatabase>("HighscoreDatabase");
        #if !UNITY_EDITOR
        if (SaveGame.PersistedObjectExists("HighscoreDatabase"))
        {
            _highscoreDatabase = SaveGame.LoadObject<HighscoreDatabase>("HighscoreDatabase");
        }
        #endif
        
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
        _levelListView = _uiDocument.rootVisualElement.Q<ListView>("LevelList");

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
        
        // Prepare level list
        _levelList = _sceneController.GetLevels().ToList();
        _levelListView.makeItem = MakeLevelListItem;
        _levelListView.bindItem = BindLevelListItem;
        _levelListView.itemsSource = _levelList;
    }
    
    private VisualElement MakeLevelListItem()
    {
        return levelListItem.CloneTree();
    }
    
    private void BindLevelListItem(VisualElement element, int index)
    {
        element.Q<Label>("Level").text = $"Level {_levelList[index].sceneBuildIndex}";

        if (IsLevelLocked(index))
        {
            if (_highscoreDatabase.GetHighscoreDatabase()
                .Exists(data => data.sceneBuildIndex == _levelList[index].sceneBuildIndex))
            {
                var highscore = _highscoreDatabase.GetHighscoreDatabase()
                    .Find(data => data.sceneBuildIndex == _levelList[index].sceneBuildIndex);

                var t = TimeSpan.FromSeconds(highscore.neededTime);
                element.Q<Label>("Time").text = $"Time: {t.Hours:D2}h:{t.Minutes:D2}m:{t.Seconds:D2}s:{t.Milliseconds:D3}ms";

                element.Q<Label>("Progress").text = $"Progress: {highscore.levelProgress * 100:F1}%";
            }
            else
            {
                element.Q<Label>("Time").text = "Time: –";

                element.Q<Label>("Progress").text = "Progress: –";
            }
        }
        else
        {
            element.SetEnabled(false);

            element.pickingMode = PickingMode.Ignore;

            element.Q<VisualElement>("LevelRow").pickingMode = PickingMode.Ignore;

            element.Q<VisualElement>("LevelRow").SetEnabled(false);
            
            element.Q<VisualElement>("LevelRow").AddToClassList("locked");
        }
    }

    private void HookUpMenuEvents()
    {
        _buttonClose.clicked += ButtonCloseOnClicked;
        _levelListView.onSelectionChange += LevelListViewOnSelectionChange;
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
    
    private void LevelListViewOnSelectionChange(IEnumerable<object> obj)
    {
        if (IsLevelLocked(_levelListView.selectedIndex))
        {
            _sceneController.LoadScene(((SceneData)obj.First()).sceneBuildIndex, LoadSceneMode.Single);
        }
    }

    #endregion

    #region Utilities

    private bool IsLevelLocked(int levelIndex)
    {
        
        return (_highscoreDatabase.GetHighscoreDatabase()
            .Exists(data => data.sceneBuildIndex == _levelList[levelIndex].sceneBuildIndex) 
               || (levelIndex - 1 >= 0 && _highscoreDatabase.GetHighscoreDatabase()
            .Exists(data => data.sceneBuildIndex == _levelList[levelIndex - 1].sceneBuildIndex))
               || levelIndex == 0);
    }

    #endregion
}
