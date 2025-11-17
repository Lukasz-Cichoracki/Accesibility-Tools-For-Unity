using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputCooldownManager : MonoBehaviour
{
    [SerializeField] private bool _isEnabled;

    private void Awake() {
        if (_isEnabled) {
            EnableInputCooldown();
        }
    }

    private void EnableInputCooldown() {
        InputSystem.RegisterProcessor<InputCooldown>();
    }
}
