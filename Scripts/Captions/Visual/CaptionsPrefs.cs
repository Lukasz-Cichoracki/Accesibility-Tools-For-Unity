using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
[Serializable]
public class CaptionsPrefs : MonoBehaviour
{
    [SerializeField] private Color _backgroundColor = Color.black;

    public Color BackgroundColor {
        get { return _backgroundColor; }
        set { _backgroundColor = value; }
    }

    [SerializeField] private Color _textColor = Color.white;

    public Color TextColor {
        get { return _textColor; }
        set { _textColor = value; }
    }

    [SerializeField] private int _fontSize = 16;

    public int FontSize {
        get { return _fontSize; }
        set { _fontSize = value; }
    }

    [SerializeField] private string _fontName;

    public string FontName {
        get { return _fontName; }
        set { _fontName = value; }
    }
    [field: SerializeField] public TMP_FontAsset Font { get; set; }

    private void Start() {
        CaptionsPrefsManager.LoadCaptionsSettings(this);
    }
}
