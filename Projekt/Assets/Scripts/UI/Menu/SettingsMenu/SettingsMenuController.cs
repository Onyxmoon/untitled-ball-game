using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using UnityEngine.Audio;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class SettingsMenuController : MonoBehaviour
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

    // Video section
    private DropdownField _graphicsResolution, _graphicsWindow, _graphicsFrameLimit, _graphicsVSync, _graphicsQuality;
    // Sound section
    private Slider _soundVolume, _soundMusic, _soundEffects;
    // Game section
    private DropdownField _gameCameraMode, _gameCameraFlip;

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
        _graphicsResolution = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Graphics_Resolution");
        _graphicsWindow = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Graphics_WindowMode");
        _graphicsFrameLimit = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Graphics_FrameLimit");
        _graphicsVSync = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Graphics_VSync");
        _graphicsQuality = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Graphics_Quality");;
        _soundVolume = _uiDocument.rootVisualElement.Q<Slider>("S_Sound_General");
        _soundMusic = _uiDocument.rootVisualElement.Q<Slider>("S_Sound_Music");
        _soundEffects = _uiDocument.rootVisualElement.Q<Slider>("S_Sound_Effects");
        _gameCameraMode = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Game_CameraMode");
        _gameCameraFlip = _uiDocument.rootVisualElement.Q<DropdownField>("DD_Game_Flip-Y");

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
        
        // Hydrate settings
        _graphicsResolution.choices = GetResolutionsAsStrings().ToList();
        _graphicsResolution.value = GetCurrentResolution();
        _graphicsWindow.choices = GetFullScreenModesAsStrings().ToList();
        _graphicsWindow.value = GetCurrentFullScreenMode().ToString();
        _graphicsQuality.choices = QualitySettings.names.ToList();
        _graphicsQuality.index = GetCurrentQualityLevel();
        _soundVolume.SetValueWithoutNotify(GetCurrentAudioVolumeGeneral());
        _soundMusic.SetValueWithoutNotify(GetCurrentAudioVolumeMusic());
        _soundEffects.SetValueWithoutNotify(GetCurrentAudioVolumeEffects());
        _gameCameraMode.choices = GetGameCameraModesAsStrings().ToList();
        _gameCameraMode.value = GetCurrentGameCameraMode();
    }

    private void HookUpMenuEvents()
    {
        _buttonClose.clicked += ButtonCloseOnClicked;
        _graphicsResolution.RegisterValueChangedCallback(evt => SetResolutionFromString(evt.newValue));
        _graphicsWindow.RegisterValueChangedCallback(evt => SetFullScreenModeFromString(evt.newValue));
        _graphicsQuality.RegisterValueChangedCallback(evt => SetQualityLevelFromIndex(_graphicsQuality.index));
        _soundVolume.RegisterValueChangedCallback(evt => SetAudioVolumeGeneral(evt.newValue));
        _soundMusic.RegisterValueChangedCallback(evt => SetAudioVolumeMusic(evt.newValue));
        _soundEffects.RegisterValueChangedCallback(evt => SetAudioVolumeEffects(evt.newValue));
        _gameCameraMode.RegisterValueChangedCallback(evt => SetGameCameraModeFromString(evt.newValue));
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

    #region Load and save

    private static string GetCurrentResolution()
    {
        return
            $"{Screen.currentResolution.width}x{Screen.currentResolution.height}@{Screen.currentResolution.refreshRate}";
    }

    private static void SetResolutionFromString(string resolution)
    {
        var tokens = resolution.Split('x', '@');
        
        Screen.SetResolution(int.Parse(tokens[0]), 
            int.Parse(tokens[1]), 
            GetCurrentFullScreenMode(), 
            int.Parse(tokens[2]));
        
        PlayerPrefs.SetString("Settings_Graphics_CurrentResolution", resolution);
    }
    
    private static FullScreenMode GetCurrentFullScreenMode()
    {
        return Enum.TryParse<FullScreenMode>(PlayerPrefs.GetString("Settings_Graphics_FullScreenMode")
            , out var mode) ? mode : Screen.fullScreenMode;
    }

    private static void SetFullScreenModeFromString(string fullscreenMode)
    {
        PlayerPrefs.SetString("Settings_Graphics_FullScreenMode", fullscreenMode);
        SetResolutionFromString(GetCurrentResolution());
    }
    
    private static int GetCurrentQualityLevel()
    {
        return QualitySettings.GetQualityLevel();
    }

    private static void SetQualityLevelFromIndex(int index)
    {
        PlayerPrefs.SetInt("Settings_Graphics_QualityLevel", index);
        QualitySettings.SetQualityLevel(index);
    }
    
    private float GetCurrentAudioVolumeGeneral()
    {
        audioMixer.GetFloat("VolumeMaster", out var volume);
        return volume;
    }

    private void SetAudioVolumeGeneral(float volume)
    {
        PlayerPrefs.SetFloat("Settings_Audio_VolumeGeneral", volume);
        audioMixer.SetFloat("VolumeMaster", volume);
    }
    
    private float GetCurrentAudioVolumeMusic()
    {
        audioMixer.GetFloat("VolumeMusic", out var volume);
        return volume;
    }

    private void SetAudioVolumeMusic(float volume)
    {
        PlayerPrefs.SetFloat("Settings_Audio_VolumeMusic", volume);
        audioMixer.SetFloat("VolumeMusic", volume);
    }
    
    private float GetCurrentAudioVolumeEffects()
    {
        audioMixer.GetFloat("VolumeEffects", out var volume);
        return volume;
    }

    private void SetAudioVolumeEffects(float volume)
    {
        PlayerPrefs.SetFloat("Settings_Audio_VolumeEffects", volume);
        audioMixer.SetFloat("VolumeEffects", volume);
    }

    private String GetCurrentGameCameraMode()
    {
        return PlayerPrefs.GetString("Settings_Game_CameraMode", PlayerCameraControl.Mode.Static.ToString());
    }

    private void SetGameCameraModeFromString(string cameraMode)
    {
        PlayerPrefs.SetString("Settings_Game_CameraMode", cameraMode);
    }

    #endregion

    #region Utilities

    private IEnumerable<string> GetFullScreenModesAsStrings()
    {
        return Enum.GetValues(typeof(FullScreenMode)).Cast<FullScreenMode>().Select(mode => mode.ToString());
    }

    private static IEnumerable<string> GetResolutionsAsStrings()
    {
        return Screen.resolutions
            .Select(resolution => $"{resolution.width}x{resolution.height}@{resolution.refreshRate}");
    }

    private static IEnumerable<string> GetGameCameraModesAsStrings()
    {
        return Enum.GetValues(typeof(PlayerCameraControl.Mode)).Cast<PlayerCameraControl.Mode>().Select(mode => mode.ToString());
    }

    #endregion
}
