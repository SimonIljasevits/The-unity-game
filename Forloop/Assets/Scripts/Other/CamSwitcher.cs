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
        _moveCam.Enable();
        _moveCam.performed += ctx => MoveCam(ctx.ReadValue<Vector2>());

        _animator = GetComponent<Animator>();
    }

    private void OnDisable()
    {
        _moveCam.Disable();
    }

    private void Update()
    {
        if (QuickGuideUI.IsGuideOpen || _animator == null)
            return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            _animator.Play("BoardView");
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) ||
                 Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            _animator.Play("Overview");
        }
    }

    private void MoveCam(Vector2 direction)
    {
        if(direction.y > .5f)
        {
            _animator.Play("BoardView");
        }
        else if (direction.y < -.5f)
        {
            _animator.Play("Overview");
        }
    }
}
