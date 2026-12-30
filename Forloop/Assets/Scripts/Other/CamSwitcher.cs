using UnityEngine;
using UnityEngine.InputSystem;

public class CamSwitcher : MonoBehaviour
{
    public static CamSwitcher instance;

    [SerializeField] private InputAction _moveCam;
    private Animator _animator;
    private bool _isOverview;

    public static void SwitchToBoardView()
    {
        if (instance == null || instance._animator == null) return;
        instance._isOverview = false;
        instance._animator.Play("BoardView");
    }

    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        _animator = GetComponent<Animator>();
        if (_moveCam != null)
        {
            _moveCam.Enable();
            _moveCam.performed += OnMoveCamPerformed;
        }
    }

    private void OnDisable()
    {
        if (_moveCam != null)
        {
            _moveCam.performed -= OnMoveCamPerformed;
            _moveCam.Disable();
        }
    }

    private void Update()
    {
        if (_animator == null || QuickGuideUI.IsGuideOpen || QuickGuideUI.IsVictory || QuickGuideUI.IsDefeat)
            return;

        // Disable top-down switching while inside a 2D fight
        if (LocationManager.instance != null)
            return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            _isOverview = false;
            _animator.Play("BoardView");
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            _isOverview = true;
            _animator.Play("Overview");
        }
        else if (Input.GetKeyDown(KeyCode.V) || Input.GetKeyDown(KeyCode.Tab))
        {
            _isOverview = !_isOverview;
            _animator.Play(_isOverview ? "Overview" : "BoardView");
        }
    }

    private void OnMoveCamPerformed(InputAction.CallbackContext ctx)
    {
        if (LocationManager.instance != null || QuickGuideUI.IsGuideOpen)
            return;
        MoveCam(ctx.ReadValue<Vector2>());
    }

    private void MoveCam(Vector2 direction)
    {
        if (_animator == null) return;
        if (direction.y > .5f)
        {
            _isOverview = false;
            _animator.Play("BoardView");
        }
        else if (direction.y < -.5f)
        {
            _isOverview = true;
            _animator.Play("Overview");
        }
    }
}
