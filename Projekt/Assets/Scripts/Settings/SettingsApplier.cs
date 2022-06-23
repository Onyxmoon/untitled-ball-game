using System;
using UnityEngine;
using UnityEngine.Audio;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class SettingsApplier : MonoBehaviour
{
    public AudioMixer audioMixer;
    
    private void Start()
    {
        LoadAndApplySettings();
    }

    #region Setting groups

    private void LoadAndApplySettings()
    {
        LoadAndApplyVideoSettings();
        LoadAndApplySoundSettings();
        
    }

    private void LoadAndApplyVideoSettings()
    {
        LoadAndApplyFullscreenMode();
        LoadAndApplyResolution();
        LoadAndApplyQualityLevel();
    }

    private void LoadAndApplySoundSettings()
    {
        LoadAndApplyVolumeGeneral();
        LoadAndApplyVolumeMusic();
        LoadAndApplyVolumeEffects();
    }

    #endregion

    #region Video settings

    private static void LoadAndApplyFullscreenMode()
    {
        Screen.fullScreenMode = Enum
            .TryParse<FullScreenMode>(PlayerPrefs.GetString("Settings_Graphics_FullScreenMode")
            , out var mode) ? mode : Screen.fullScreenMode;
    }
    
    private static void LoadAndApplyResolution()
    {
        var resolution = PlayerPrefs.GetString("Settings_Graphics_CurrentResolution",
            $"{Screen.currentResolution.width}x{Screen.currentResolution.height}@{Screen.currentResolution.refreshRate}");
        
        var tokens = resolution.Split('x', '@');
        
        Screen.SetResolution(int.Parse(tokens[0]), 
            int.Parse(tokens[1]), 
            Screen.fullScreenMode, 
            int.Parse(tokens[2]));
    }

    private void LoadAndApplyQualityLevel()
    {
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("Settings_Graphics_QualityLevel",
            QualitySettings.GetQualityLevel()));
    }

    #endregion

    #region Sound settings

    private void LoadAndApplyVolumeGeneral()
    {
        audioMixer.GetFloat("VolumeMaster", out var volume);
        audioMixer.SetFloat("VolumeMaster", PlayerPrefs.GetFloat("Settings_Audio_VolumeGeneral", volume));
    }
    
    private void LoadAndApplyVolumeMusic()
    {
        audioMixer.GetFloat("VolumeMusic", out var volume);
        audioMixer.SetFloat("VolumeMusic", PlayerPrefs.GetFloat("Settings_Audio_VolumeMusic", volume));
    }
    
    private void LoadAndApplyVolumeEffects()
    {
        audioMixer.GetFloat("VolumeEffects", out var volume);
        audioMixer.SetFloat("VolumeEffects", PlayerPrefs.GetFloat("Settings_Audio_VolumeEffects", volume));
    }

    #endregion

    #region Game settings

    // Nothing to apply

    #endregion
}
