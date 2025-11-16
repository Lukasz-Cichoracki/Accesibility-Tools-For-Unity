using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceNotifier : MonoBehaviour, ISoundNotifier
{
    public event Action<AudioData> OnSoundPlayed;

    public void DetectSound() {
        AudioData soundData = new AudioData("", Vector3.zero);
        OnSoundPlayed?.Invoke(soundData);
    }

    public void Register() {
        AudioSourceRegistry.Instance?.RegisterNotifier(this);
    }

    public void Unregister() {
        AudioSourceRegistry.Instance?.UnregisterNotifier(this);
    }

    private void OnEnable() {
        Register();
    }

    private void OnDisable() {
        Unregister();
    }

}
