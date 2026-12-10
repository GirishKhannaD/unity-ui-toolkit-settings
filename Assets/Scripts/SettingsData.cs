using UnityEngine;

/// <summary>
/// Player settings and their saved values. Knows nothing about the UI,
/// so a game scene can read these values without loading the settings screen.
/// </summary>
public class SettingsData
{
    const string MasterKey = "settings.masterVolume";
    const string MusicKey = "settings.musicVolume";
    const string SfxKey = "settings.sfxVolume";
    const string VibrationKey = "settings.vibration";
    const string QualityKey = "settings.quality";

    public float MasterVolume = 1f;
    public float MusicVolume = 0.8f;
    public float SfxVolume = 0.8f;
    public bool Vibration = true;
    public int QualityLevel;

    // Captured the first time it is read, before any saved quality level is applied,
    // so "Reset to defaults" returns to the project's own default.
    static int? projectDefaultQuality;
    static int ProjectDefaultQuality => projectDefaultQuality ??= QualitySettings.GetQualityLevel();

    public static SettingsData CreateDefault()
    {
        return new SettingsData { QualityLevel = ProjectDefaultQuality };
    }

    public static SettingsData Load()
    {
        SettingsData defaults = CreateDefault();
        int lastQuality = QualitySettings.names.Length - 1;

        return new SettingsData
        {
            MasterVolume = PlayerPrefs.GetFloat(MasterKey, defaults.MasterVolume),
            MusicVolume = PlayerPrefs.GetFloat(MusicKey, defaults.MusicVolume),
            SfxVolume = PlayerPrefs.GetFloat(SfxKey, defaults.SfxVolume),
            Vibration = PlayerPrefs.GetInt(VibrationKey, defaults.Vibration ? 1 : 0) == 1,
            // Clamp in case the project's quality levels changed since the value was saved.
            QualityLevel = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, defaults.QualityLevel), 0, lastQuality),
        };
    }

    public void Save()
    {
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
        PlayerPrefs.SetInt(VibrationKey, Vibration ? 1 : 0);
        PlayerPrefs.SetInt(QualityKey, QualityLevel);
        PlayerPrefs.Save();
    }
}
