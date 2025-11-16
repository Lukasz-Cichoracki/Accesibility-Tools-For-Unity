using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioListener))]
public class StereoToMono : MonoBehaviour
{
    [SerializeField] private bool _isEnabled;

    private void OnAudioFilterRead(float[] data, int channels) {
        if (channels == 2 && _isEnabled) {
            for (int i = 0; i < data.Length; i += 2) {
                float mono = (data[i] + data[i + 1]) * 0.5f;
                data[i] = mono;
                data[i+1] = mono;
            }
        }
    }
}
