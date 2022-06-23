using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class LevelPausedPopup : MonoBehaviour
{
    public Button buttonContinue, buttonExit;

    private GameManager _gameManager;
    private CanvasGroup _canvasGroup;
    private float desiredAlpha = 0.0f;
    
    // Start is called before the first frame update
    void Start()
    {
        // Register listeners in game manager
        _gameManager = GameManager.Instance;
        #if UNITY_EDITOR
            UnityEventTools.AddPersistentListener(_gameManager.onLevelPaused, OnLevelPaused);
            UnityEventTools.AddPersistentListener(_gameManager.onLevelUnpaused, OnLevelUnpaused);
        #else
            _gameManager.onLevelPaused.AddListener(OnLevelPaused); 
            _gameManager.onLevelUnpaused.AddListener(OnLevelUnpaused);  
        #endif

        // Wire and setup ui
        buttonContinue.onClick.AddListener(ActionButtonContinue);
        buttonExit.onClick.AddListener(ActionButtonExit);
        _canvasGroup = GetComponent<Canvas>().GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0.0f;
        HidePopup();
    }

    #region Event listeners

    private void ActionButtonContinue()
    {
        HidePopup();
        _gameManager.LevelUnpaused();
    }
    
    private void ActionButtonExit()
    {
        _gameManager.ReturnToMenu();
    }

    private void OnLevelPaused()
    {
        ShowPopup();
    }
    
    private void OnLevelUnpaused()
    {
        HidePopup();
    }

    #endregion


    // Update is called once per frame
    void Update()
    {
        _canvasGroup.alpha = Mathf.MoveTowards( _canvasGroup.alpha, desiredAlpha, 2.0f * Time.unscaledDeltaTime);
    }

    #region UI methods

    private void ShowPopup()
    {
        desiredAlpha = 1.0f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }
    
    private void HidePopup()
    {
        desiredAlpha = 0.0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    #endregion
}
