using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISoundNotifier
{
    event Action<AudioData> OnSoundPlayed;

    void DetectSound(AudioData data);
    void Register();
    void Unregister();
}
