using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AudioDataBroadcast
{
    public static event Action<AudioData> OnAudioDataBroadcast;

    public static void BroadCastAudioData(AudioData audioData) { 
        OnAudioDataBroadcast?.Invoke(audioData);
    }
}
