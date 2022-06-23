using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class LevelFailedPopup : MonoBehaviour
{
    public Button buttonRestart, buttonClose;
    public TextMeshProUGUI textTime;
    
    private GameManager _gameManager;
    private CanvasGroup _canvasGroup;
    private float desiredAlpha = 0.0f;
    
    // Start is called before the first frame update
    void Start()
    {
        // Register listeners in game manager
        _gameManager = GameManager.Instance;
        #if UNITY_EDITOR
            UnityEventTools.AddPersistentListener(_gameManager.onLevelFailed, OnLevelFailed);
        #else 
            _gameManager.onLevelFailed.AddListener(OnLevelFailed);
        #endif
        
        // Wire and setup ui
        buttonClose.onClick.AddListener(OnButtonClose);
        buttonRestart.onClick.AddListener(OnButtonRestart);
        _canvasGroup = GetComponent<Canvas>().GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0.0f;
        HidePopup();
    }

    #region Event listeners

    private void OnButtonClose()
    {
        GameManager.Instance.ReturnToMenu();
    }
    
    private void OnButtonRestart()
    {
        GameManager.Instance.ReloadLevel();
    }

    public void OnLevelFailed(PlayerData playerData)
    {
        ShowPopup();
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
        
        var t = TimeSpan.FromSeconds(Time.timeSinceLevelLoad);
        var timeHuman = $"{t.Hours:D2}h:{t.Minutes:D2}m:{t.Seconds:D2}s:{t.Milliseconds:D3}ms";
        textTime.text = timeHuman;
    }
    
    private void HidePopup()
    {
        desiredAlpha = 0.0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    #endregion
}
