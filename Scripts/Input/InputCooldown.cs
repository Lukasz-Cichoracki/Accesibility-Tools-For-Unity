using System.Collections.Generic;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;


public class InputCooldown : InputProcessor<float>
{
    public static float Cooldown = 0.5f;
    private Dictionary<string, float> keyBlockTimers = new Dictionary<string, float>();

    public override float Process(float value, InputControl control) {

        ButtonControl button = control as ButtonControl;
        if (button != null) {
            return value;
        }

        if (value > 0f) {
            if (keyBlockTimers.TryGetValue(control.name, out float timer)) {
                if (Time.time < timer) {
                    return 0;
                }
            }
        }

        if (button.wasReleasedThisFrame && value > 0f) {
            keyBlockTimers[control.name] = Time.time + Cooldown;
        }

        return value;
    }
}
