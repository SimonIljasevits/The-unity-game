using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CamSwitcher : MonoBehaviour
{
    [SerializeField] private InputAction _moveCam;
    private Animator _animator;


    private void OnEnable()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnDisable()
    {
        if (_moveCam != null)
            _moveCam.Disable();
    }

    private void MoveCam(Vector2 direction)
    {
        // 3D camera movement is disabled during play mode
    }
}
