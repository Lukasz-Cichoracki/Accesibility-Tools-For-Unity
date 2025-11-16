using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

public static class CaptionsPrefsManager
{
    private const string DEFAULT_FONT = "LiberationSans SDF";
    public static void SaveCaptionsSettings(CaptionsPrefs captionsPrefs) {
        string prefsToJson = JsonUtility.ToJson(captionsPrefs);
        captionsPrefs.FontName = captionsPrefs.Font.name;
        try {
            File.WriteAllText(Application.persistentDataPath + "/captionssettings.json", prefsToJson);
        }
        catch (Exception e) { 
            Debug.LogError(e.Message);
        }   
    }

    public static void LoadCaptionsSettings(CaptionsPrefs captionsPrefs) {
        string filepath = Application.persistentDataPath + "/captionsettings.json";
        if (File.Exists(filepath)) { 
            string json = File.ReadAllText(filepath);
            CaptionsPrefs loadedPrefs = JsonUtility.FromJson<CaptionsPrefs>(json);

            captionsPrefs.BackgroundColor = loadedPrefs.BackgroundColor;
            captionsPrefs.TextColor = loadedPrefs.TextColor;
            captionsPrefs.FontSize = loadedPrefs.FontSize;
            captionsPrefs.FontName = loadedPrefs.FontName;

            captionsPrefs.Font = Resources.Load<TMP_FontAsset>(loadedPrefs.FontName);
            if(captionsPrefs.Font == null) {
                captionsPrefs.Font = Resources.Load<TMP_FontAsset>(DEFAULT_FONT);
            }
        }
    }
}

