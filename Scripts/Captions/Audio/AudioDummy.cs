using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioDummy : MonoBehaviour, ISoundNotifier
{
    public event Action<AudioData> OnSoundPlayed;

    private float timer = 0;
    [SerializeField] float maxTime = 10f;

    public void DetectSound() {
        int rand = UnityEngine.Random.Range(0, 5);
        switch (rand) {
            case 0:
                OnSoundPlayed?.Invoke(new AudioData("Footsteps", new Vector3(-1f, -1f, -1f)));
                break;
            case 1:
                OnSoundPlayed?.Invoke(new AudioData("Breaking Glass", new Vector3(25f, 1f, 5f)));
                break;
            case 2:
                OnSoundPlayed?.Invoke(new AudioData("Very Long Noise Testeeeeeee", new Vector3(100f, 1f, 5f)));
                break;
            case 3:
                OnSoundPlayed?.Invoke(new AudioData("Back Noise", new Vector3(0f, 0f, -45f)));
                break;
            default:
                OnSoundPlayed?.Invoke(new AudioData("Zombie Groans", new Vector3(-100f, -100f, -100f)));
                break;
        }


    }

    private void OnEnable() {
        Register();
    }

    private void OnDisable() {
        Unregister();
    }

    public void Register() {
        AudioSourceRegistry.Instance?.RegisterNotifier(this);
    }

    public void Unregister() {
        AudioSourceRegistry.Instance?.UnregisterNotifier(this);
    }

    void Start() {
        Register();
        timer = maxTime;
    }

    private void Update() {
        if (timer > 0) {
            timer -= Time.deltaTime;
            return;
        }
        timer = maxTime;
        DetectSound();
    }

    private void OnDestroy() {
        Unregister();
    }
}
