using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceRegistry : MonoBehaviour
{
    public static AudioSourceRegistry Instance { get; private set; }

    private List<ISoundNotifier> _soundNotifiers = new();

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
        }
        Instance = this;
    }

    public void RegisterNotifier(ISoundNotifier notifier) {
        ISoundNotifier soundNotifier = notifier;
        
        if (_soundNotifiers.Contains(soundNotifier)) {
            return;
        }
        
        _soundNotifiers.Add(soundNotifier);
        soundNotifier.OnSoundPlayed += OnSoundPlayed;
    }

    public void UnregisterNotifier(ISoundNotifier notifier) {
        if (!_soundNotifiers.Contains(notifier)) {
            return;
        }

        notifier.OnSoundPlayed -= OnSoundPlayed;
        _soundNotifiers.Remove(notifier);
    }

    private void OnSoundPlayed(AudioData data) {
        AudioDataBroadcast.BroadCastAudioData(data);
    }
}
