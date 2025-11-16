using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ContextualCaptions : MonoBehaviour
{
    [SerializeField] private Transform _playerPosition;

    public event EventHandler<OnDataRecievedEventArgs> OnDataRecieved;

    public class OnDataRecievedEventArgs : EventArgs {
        public string SoundName { get; private set; }
        public SoundDistance SoundDistance { get; private set; }
        public SoundDirection SoundDirection { get; private set; }

        public OnDataRecievedEventArgs(string soundName, SoundDistance soundDistance, SoundDirection soundDirection) {
            SoundName = soundName;
            SoundDistance = soundDistance;
            SoundDirection = soundDirection;
        }
    }

    private const float VERY_CLOSE_THERSHOLD = 5f;
    private const float CLOSE_THRESHOLD = 10f;
    private const float FAR_THRESHOLD = 25f;

    private void Start() {
        AudioDataBroadcast.OnAudioDataBroadcast += OnAudioDataBroadcast;
    }

    private void OnAudioDataBroadcast(AudioData data) {
        Debug.Log("The sound: " + data.Name + " Was played at: " + data.Position);
        string soundName = data.Name;
        SoundDistance soundDistance = GetSoundDistance(data.Position);
        SoundDirection soundDirection = GetSoundDirection(data.Position, true);

        OnDataRecieved?.Invoke(this, new OnDataRecievedEventArgs(soundName,soundDistance,soundDirection));
    }

    private void OnDestroy() {
        AudioDataBroadcast.OnAudioDataBroadcast -= OnAudioDataBroadcast;
    }
    
    private SoundDirection GetSoundDirection(Vector3 soundPosition,bool isSound3D) {
        Vector3 axis = Vector3.forward;
        if (isSound3D)
            axis = Vector3.up;
        
        float angle = Vector3.SignedAngle(_playerPosition.transform.forward, soundPosition,axis);
        SoundDirection direction = angle switch {
            > -45f and <= 45f => SoundDirection.Forward,
            > 45f and <= 135f => SoundDirection.Right,
            < -45 and >= -135 => SoundDirection.Left,
            _ => SoundDirection.Back,
        };

        return direction;
    }

    private SoundDistance GetSoundDistance(Vector3 soundPosition){ 
        float distance = Vector3.Distance(_playerPosition.position, soundPosition);
        SoundDistance soundDistance = distance switch {
            <= VERY_CLOSE_THERSHOLD => SoundDistance.VeryClose,
            > VERY_CLOSE_THERSHOLD and <= CLOSE_THRESHOLD => SoundDistance.Close,
            > CLOSE_THRESHOLD and <= FAR_THRESHOLD => SoundDistance.Far,
            _ => SoundDistance.VeryFar
        };
        return soundDistance;
    }
   
}
