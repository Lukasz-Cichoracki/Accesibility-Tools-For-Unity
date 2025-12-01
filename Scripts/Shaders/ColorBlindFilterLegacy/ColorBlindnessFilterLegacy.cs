using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ColorBlindnessFilterLegacy : MonoBehaviour
{

    [SerializeField] private Material _highContrastMaterial;

    [SerializeField] private float _contrastStrength;
        
    [SerializeField] private ColorBlindnessTypes _colorBlindnessType;

    [SerializeField] private Material _colorBlindnessFilterMaterial;

    private void Start() {
        SetColorBlindnessMode(_colorBlindnessType);
        SetContrastLevel(_contrastStrength);
    }

    private void SetContrastLevel(float strength) {
        if (_highContrastMaterial == null) {
            return;
        }

        strength = Mathf.Clamp(strength,0.8f,1.2f);
        _highContrastMaterial.SetFloat("_ContrastStrength", strength);
    }

    private void SetColorBlindnessMode(ColorBlindnessTypes type) {
        if (_colorBlindnessFilterMaterial == null) {
            return;
        }
        foreach (ColorBlindnessTypes t in Enum.GetValues(typeof(ColorBlindnessTypes))) {
            _colorBlindnessFilterMaterial.DisableKeyword(t.ToString());
        }
        _colorBlindnessFilterMaterial.EnableKeyword(type.ToString());
    } 

    private void OnRenderImage(RenderTexture source, RenderTexture destination) {

        RenderTexture tempRenderTexture = RenderTexture.GetTemporary(source.width, source.height);
        
        if(_colorBlindnessFilterMaterial != null && _colorBlindnessType != ColorBlindnessTypes.None) {
            Graphics.Blit(source, tempRenderTexture, _colorBlindnessFilterMaterial);
        }
        else {
            Graphics.Blit(source, tempRenderTexture);
        }

        if (_highContrastMaterial != null) { 
            Graphics.Blit(tempRenderTexture,destination,_highContrastMaterial);
        }
        else {
            Graphics.Blit(tempRenderTexture, destination);
        }

        RenderTexture.ReleaseTemporary(tempRenderTexture);

    }
}
