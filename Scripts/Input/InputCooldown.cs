using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;


public class InputCooldown : MonoBehaviour
{
    [SerializeField] private bool _isEnabled;

    private float _blockTime;
    private float _blockDuration = 0.5f;
    private bool _isBlocked = false;

    private void OnEnable() {
        InputSystem.onEvent += OnInputEvent;
    }

    public void BlockInput() {
        _blockTime = Time.realtimeSinceStartup + _blockDuration;
    }

    void OnInputEvent(UnityEngine.InputSystem.LowLevel.InputEventPtr ptr, InputDevice device) {
        if (Time.realtimeSinceStartup >= _blockTime) {
            return;
        }

    }

    private void OnDisable() {
        InputSystem.onEvent -= OnInputEvent;
    }

    private void OnDestroy() {
        InputSystem.onEvent -= OnInputEvent;
    }
}
