using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioData
{
    public string Name;
    public Vector3 Position; 

    public AudioData(string name, Vector3 position) {
        this.Name = name;
        this.Position = position;
    }
}
