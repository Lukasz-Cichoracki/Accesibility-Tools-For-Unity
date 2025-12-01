using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioDummy : MonoBehaviour, ISoundNotifier
{
    public event Action<AudioData> OnSoundPlayed;

    private float timer = 0;
    [SerializeField] float maxTime = 10f;

    public void DetectSound(AudioData data) {
        OnSoundPlayed?.Invoke(data);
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

        int rand = UnityEngine.Random.Range(0, 5);
        AudioData data;
        switch (rand) {
            case 0:
                data = new AudioData("Footsteps", new Vector3(-1f, -1f, -1f));
                break;
            case 1:
                data = new AudioData("Door opened", new Vector3(-100f, -1f, -1f));
                break;
            case 2:
                data = new AudioData("Breaking glass", new Vector3(25f, 5f, -1f));
                break;
            case 3:
                data = new AudioData("Entering beehive", new Vector3(5f, 2f, 1f));
                break;
            default:
                data = new AudioData("Drinking", new Vector3(100f, 100f, 100f));
                break;
        }
        DetectSound(data);
    }

    private void OnDestroy() {
        Unregister();
    }
}
