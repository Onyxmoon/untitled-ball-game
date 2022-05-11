using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelFailedPopup : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    private float desiredAlpha = 0.0f;
    public Button buttonRestart, buttonClose;
    public TextMeshProUGUI textTime;
    

    // Start is called before the first frame update
    void Start()
    {
        buttonClose.onClick.AddListener(OnButtonClose);
        buttonRestart.onClick.AddListener(OnButtonRestart);
        _canvasGroup = GetComponent<Canvas>().GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0.0f;
        hidePopup();
    }
    
    private void OnButtonClose()
    {
        GameManager.Instance.ReturnToMenu();
    }
    
    private void OnButtonRestart()
    {
        GameManager.Instance.ReloadLevel();
    }

    public void OnLevelFailed()
    {
        showPopup();
    }


    // Update is called once per frame
    void Update()
    {
        _canvasGroup.alpha = Mathf.MoveTowards( _canvasGroup.alpha, desiredAlpha, 2.0f * Time.deltaTime);
    }

    private void showPopup()
    {
        desiredAlpha = 1.0f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
        
        var t = TimeSpan.FromSeconds(Time.timeSinceLevelLoad);
        var timeHuman = $"{t.Hours:D2}h:{t.Minutes:D2}m:{t.Seconds:D2}s:{t.Milliseconds:D3}ms";
        textTime.text = timeHuman;
    }
    
    private void hidePopup()
    {
        desiredAlpha = 0.0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }
}
