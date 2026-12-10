using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Connects the UXML settings screen to SettingsData, switches between portrait
/// and landscape layouts, and keeps content out of notches and rounded corners.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class SettingsController : MonoBehaviour
{
    // Wider than 1.2 counts as landscape (same rule as Lost Luggage Clerk).
    const float LandscapeAspect = 1.2f;

    VisualElement screen;
    Slider masterSlider;
    Slider musicSlider;
    Slider sfxSlider;
    Toggle vibrationToggle;
    DropdownField qualityDropdown;
    Button backButton;
    Button resetButton;

    SettingsData settings;
    bool isDirty;

    Rect appliedSafeArea;
    Vector2Int appliedScreenSize;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        screen = root.Q<VisualElement>("screen");
        masterSlider = root.Q<Slider>("master-slider");
        musicSlider = root.Q<Slider>("music-slider");
        sfxSlider = root.Q<Slider>("sfx-slider");
        vibrationToggle = root.Q<Toggle>("vibration-toggle");
        qualityDropdown = root.Q<DropdownField>("quality-dropdown");
        backButton = root.Q<Button>("back-button");
        resetButton = root.Q<Button>("reset-button");

        settings = SettingsData.Load();
        qualityDropdown.choices = new List<string>(QualitySettings.names);
        ShowSettings();
        ApplyToGame();

        masterSlider.RegisterValueChangedCallback(OnMasterChanged);
        musicSlider.RegisterValueChangedCallback(OnMusicChanged);
        sfxSlider.RegisterValueChangedCallback(OnSfxChanged);
        vibrationToggle.RegisterValueChangedCallback(OnVibrationChanged);
        qualityDropdown.RegisterValueChangedCallback(OnQualityChanged);
        backButton.clicked += OnBackClicked;
        resetButton.clicked += OnResetClicked;
        screen.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
    }

    void OnDisable()
    {
        SaveIfDirty();

        if (screen == null)
        {
            return;
        }

        masterSlider.UnregisterValueChangedCallback(OnMasterChanged);
        musicSlider.UnregisterValueChangedCallback(OnMusicChanged);
        sfxSlider.UnregisterValueChangedCallback(OnSfxChanged);
        vibrationToggle.UnregisterValueChangedCallback(OnVibrationChanged);
        qualityDropdown.UnregisterValueChangedCallback(OnQualityChanged);
        backButton.clicked -= OnBackClicked;
        resetButton.clicked -= OnResetClicked;
        screen.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
    }

    void OnApplicationPause(bool paused)
    {
        // Phones can kill a backgrounded app without warning, so save when it is paused.
        if (paused)
        {
            SaveIfDirty();
        }
    }

    // ---------- Showing and applying values ----------

    void ShowSettings()
    {
        // SetValueWithoutNotify fills the controls without firing their change callbacks.
        masterSlider.SetValueWithoutNotify(settings.MasterVolume);
        musicSlider.SetValueWithoutNotify(settings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
        vibrationToggle.SetValueWithoutNotify(settings.Vibration);
        qualityDropdown.SetValueWithoutNotify(QualitySettings.names[settings.QualityLevel]);
    }

    void ApplyToGame()
    {
        AudioListener.volume = settings.MasterVolume;
        QualitySettings.SetQualityLevel(settings.QualityLevel, true);
    }

    void SaveIfDirty()
    {
        // Save once when leaving, not on every slider drag.
        if (!isDirty || settings == null)
        {
            return;
        }

        settings.Save();
        isDirty = false;
    }

    // ---------- Control callbacks ----------

    void OnMasterChanged(ChangeEvent<float> evt)
    {
        settings.MasterVolume = evt.newValue;
        AudioListener.volume = evt.newValue;
        isDirty = true;
    }

    void OnMusicChanged(ChangeEvent<float> evt)
    {
        settings.MusicVolume = evt.newValue;
        isDirty = true;
    }

    void OnSfxChanged(ChangeEvent<float> evt)
    {
        settings.SfxVolume = evt.newValue;
        isDirty = true;
    }

    void OnVibrationChanged(ChangeEvent<bool> evt)
    {
        settings.Vibration = evt.newValue;
        isDirty = true;

#if UNITY_ANDROID || UNITY_IOS
        // A short buzz so the player feels what they just turned on.
        if (evt.newValue)
        {
            Handheld.Vibrate();
        }
#endif
    }

    void OnQualityChanged(ChangeEvent<string> evt)
    {
        settings.QualityLevel = qualityDropdown.index;
        QualitySettings.SetQualityLevel(settings.QualityLevel, true);
        isDirty = true;
    }

    void OnBackClicked()
    {
        SaveIfDirty();
        Debug.Log("Settings closed");
    }

    void OnResetClicked()
    {
        settings = SettingsData.CreateDefault();
        ShowSettings();
        ApplyToGame();
        isDirty = true;
    }

    // ---------- Layout: orientation and safe area ----------

    void OnGeometryChanged(GeometryChangedEvent evt)
    {
        Rect size = evt.newRect;
        bool landscape = size.width > size.height * LandscapeAspect;
        screen.EnableInClassList("landscape", landscape);

        ApplySafeArea();
    }

    void ApplySafeArea()
    {
        Rect safe = Screen.safeArea;
        var screenSize = new Vector2Int(Screen.width, Screen.height);

        if (safe == appliedSafeArea && screenSize == appliedScreenSize)
        {
            return;
        }

        appliedSafeArea = safe;
        appliedScreenSize = screenSize;

        // Screen.safeArea is in device pixels with y = 0 at the bottom.
        // The panel uses scaled units with y = 0 at the top, so convert both.
        float pixelsToPanel = screen.panel.visualTree.layout.width / Screen.width;

        screen.style.paddingLeft = safe.xMin * pixelsToPanel;
        screen.style.paddingRight = (Screen.width - safe.xMax) * pixelsToPanel;
        screen.style.paddingTop = (Screen.height - safe.yMax) * pixelsToPanel;
        screen.style.paddingBottom = safe.yMin * pixelsToPanel;
    }
}
