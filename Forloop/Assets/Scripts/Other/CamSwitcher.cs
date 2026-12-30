using UnityEngine;

public class CamSwitcher : MonoBehaviour
{
    public static CamSwitcher instance;

    private Animator _animator;
    private bool _isOverview;

    public static void SwitchToBoardView()
    {
        if (instance == null || instance._animator == null) return;
        instance._isOverview = false;
        instance._animator.Play("BoardView", 0, 1f);
    }

    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        _animator = GetComponent<Animator>();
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
}
