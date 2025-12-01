using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CaptionsVisual : MonoBehaviour
{
    //Temp
    [SerializeField] private CaptionsDataSender _captionsSystem;
    [SerializeField] private Image _backgroundImage;

    [SerializeField] private bool _areCaptionsEnabled;

    [SerializeField] private Position _position;
    [SerializeField] private float _offset;

    [SerializeField] private int _maxElements = 6;
    [SerializeField] private int _elementSpacing = 5;
    [SerializeField] private float _captionDuration = 5f;
    [SerializeField] private CaptionsPrefs _textElement;

    private RectTransform _rectTransform;
    private float _timer;

    private readonly Queue<TextMeshProUGUI> _allCaptions = new Queue<TextMeshProUGUI>();
    void Start() {
        if (_areCaptionsEnabled) {
            EnableCaptions();
        }
    }

    private void EnableCaptions() {
        _rectTransform = GetComponent<RectTransform>();
        SetCaptionsPosition(_position, _offset);
        _captionsSystem.OnDataSend += OnDataRecieved;
        UpdateLayout();
    }

    private void OnDataRecieved(object sender, CaptionsDataSender.OnDataSendEventArgs e) {
        AddCaption(e.SoundName, e.SoundDistance.ToString(), e.SoundDirection.ToString());
    }

    private void SetCaptionsPosition(Position position, float offset) {
        int xPos = 0;
        int yPos = 0;
        Vector2 offsetVector = Vector2.zero;
        Vector2 anchorVector;
        switch (position) {
            case Position.Upper_Left:
                xPos = 0;
                yPos = 1;
                offsetVector = new Vector2(offset, -offset);
                break;
            case Position.Upper_Right:
                xPos = 1;
                yPos = 1;
                offsetVector = new Vector2(-offset, -offset);
                break;
            case Position.Lower_Left:
                xPos = 0;
                yPos = 0;
                offsetVector = new Vector2(offset, offset);
                break;
            case Position.Lower_Right:
                xPos = 1;
                yPos = 0;
                offsetVector = new Vector2(-offset, offset);
                break;
        }

        anchorVector = new Vector2(xPos, yPos);

        _rectTransform.anchorMin = anchorVector;
        _rectTransform.anchorMax = anchorVector;
        _rectTransform.pivot = anchorVector;
        _rectTransform.anchoredPosition = offsetVector;

    }

    private void AddCaption(string name, string distance, string direction) {
        GameObject textObject = new GameObject("Caption");
        textObject.transform.SetParent(_rectTransform, false);

        TextMeshProUGUI textComponent = textObject.AddComponent<TextMeshProUGUI>();
        textComponent.text = $"{name} {distance} {direction}";
        textComponent.color = _textElement.TextColor;
        textComponent.fontSize = _textElement.FontSize;
        textComponent.font = _textElement.Font;
        textComponent.alignment = TextAlignmentOptions.Center;
        textComponent.enableWordWrapping = false;

        textComponent.rectTransform.pivot = new Vector2(0.5f, 1f);

        _allCaptions.Enqueue(textComponent);

        if (_allCaptions.Count > _maxElements) {
            DestroyCaption();
            return;
        }

        UpdateLayout();
    }

    private void UpdateLayout() {
        float totalHeight = 0f;
        float maxWidth = 0f;

        int count = _allCaptions.Count;
        int i = 0;

        foreach (TextMeshProUGUI t in _allCaptions) {
            t.ForceMeshUpdate();

            float h = _textElement.FontSize * 1.2f;
            float w = t.textBounds.size.x;

            RectTransform rect = t.rectTransform;

            int reverseIndex = count - 1 - i;
            rect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, reverseIndex * (h + _elementSpacing), h);

            rect.sizeDelta = new Vector2(w, h);

            totalHeight += h + _elementSpacing;
            if (w > maxWidth) maxWidth = w;

            i++;
        }

        _rectTransform.sizeDelta = new Vector2(maxWidth + 20f, totalHeight);
    }


    private void Update() {
        if (_allCaptions.Count > 0) {
            _timer += Time.deltaTime;
            float alpha = Mathf.Clamp01(_timer / _captionDuration);
            
            TextMeshProUGUI oldest = _allCaptions.Peek();
            oldest.alpha = 1f - alpha;

            if (_timer >= _captionDuration) {
                DestroyCaption();
            }
        }
    }

    private void DestroyCaption() {
        
        TextMeshProUGUI removed = _allCaptions.Dequeue();
        Destroy(removed.gameObject);

        UpdateLayout();

        _timer = 0;
    }
}
