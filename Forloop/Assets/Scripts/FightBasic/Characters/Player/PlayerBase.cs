using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(ActorBody))]
public class PlayerBase : MonoBehaviour, IDamagable
{
    public static PlayerBase instance;

    public bool canBeDamaged = true;

    [SerializeField] protected float _maxMoveSpeed, _maxHealth;
    [SerializeField] protected float _jumpSpeed = 10.5f;
    [SerializeField] protected float _gravity = -24f;
    [SerializeField] protected InputActionReference _action;
    protected ActorBody _actorBody;
    protected bool _canBeDamaged = true;
    protected float _horizontal, _verticalVelocity, _groundY, _jumpTimer, _fallTimer, _currentHealth;
    protected float _afterDamageCooldown = 1f;
    protected Vector2 _velocity;
    bool _jumpBuffered;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;

    public void Damage(int damage)
    {
        if (!_canBeDamaged || !canBeDamaged) return;

        _currentHealth -= damage;
        GameAudio.PlayHit();
        if (LocationManager.instance != null)
            GameAudio.ShakeCamera(LocationManager.instance.GetComponentInChildren<Camera>(), 0.18f, 0.16f);

        if(_currentHealth <= 0)
        {
            Death();
            return;
        }

        StartCoroutine(AfterDamageCooldown());
    }

    public void Heal(int amount)
    {
        _currentHealth += amount;
        _currentHealth = Mathf.Min(_currentHealth, _maxHealth);
    }

    protected IEnumerator AfterDamageAnimation()
    {
        bool alpha = true;

        var sprites = GetComponentsInChildren<SpriteRenderer>();

        while (!_canBeDamaged)
        {
            if (alpha)
            {
                foreach (SpriteRenderer sprite in sprites)
                {
                    var newColor = sprite.color;
                    newColor.a = .5f;

                    sprite.color = newColor;
                }
            }
            else
            {
                foreach (SpriteRenderer sprite in sprites)
                {
                    var newColor = sprite.color;
                    newColor.a = 1;

                    sprite.color = newColor;
                }
            }

            alpha = !alpha;

            yield return new WaitForSeconds(.2f);
        }

        foreach (SpriteRenderer sprite in sprites)
        {
            var newColor = sprite.color;
            newColor.a = 1;

            sprite.color = newColor;
        }
    }

    protected IEnumerator AfterDamageCooldown()
    {
        _canBeDamaged = false;

        StartCoroutine(AfterDamageAnimation());

        yield return new WaitForSeconds(_afterDamageCooldown);

        _canBeDamaged = true;
    }

    protected void Death()
    {
        QuickGuideUI.ShowDefeat();
        gameObject.SetActive(false);
    }

    protected virtual void Awake()
    {
        instance = this;

        _currentHealth = _maxHealth;
    }

    protected virtual void Start()
    {
        _actorBody = GetComponent<ActorBody>();
        _groundY = transform.position.y;
    }

    protected virtual void OnEnable()
    {
        if (_action != null && _action.action != null)
        {
            _action.action.Enable();
            _action.action.performed += OnInputActionMove;
            _action.action.canceled += OnInputActionCancel;
        }
    }

    void OnInputActionMove(InputAction.CallbackContext ctx)
    {
        Move(ctx.ReadValue<float>());
    }

    void OnInputActionCancel(InputAction.CallbackContext ctx)
    {
        _horizontal = 0;
    }

    protected virtual void Move(float horizontal)
    {
        _horizontal = horizontal;
    }

    protected virtual void OnDisable()
    {
        if (_action != null && _action.action != null)
        {
            _action.action.performed -= OnInputActionMove;
            _action.action.canceled -= OnInputActionCancel;
            _action.action.Disable();
        }
    }

    protected virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            _jumpBuffered = true;
    }

    protected virtual void FixedUpdate()
    {
        float inputX = _horizontal;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) inputX = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) inputX = 1f;

        if (Mathf.Abs(inputX) > .1f)
            _velocity.x = Mathf.Sign(inputX) * _maxMoveSpeed * Time.fixedDeltaTime;
        else
            _velocity.x = 0f;

        bool isGrounded = _actorBody.collisions.below || transform.position.y <= _groundY + 0.01f;

        if (isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = 0f;
        if (_actorBody.collisions.above && _verticalVelocity > 0f)
            _verticalVelocity = 0f;

        if (_jumpBuffered && isGrounded)
        {
            _verticalVelocity = _jumpSpeed;
            _jumpBuffered = false;
        }
        else if (_jumpBuffered && !isGrounded)
        {
            _jumpBuffered = false;
        }

        if ((Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) && !isGrounded)
            _verticalVelocity = Mathf.Min(_verticalVelocity, -12f);

        if (!isGrounded || _verticalVelocity > 0f)
            _verticalVelocity += _gravity * Time.fixedDeltaTime;

        _velocity.y = _verticalVelocity * Time.fixedDeltaTime;

        _actorBody.Move(_velocity);
        _velocity = Vector2.zero;

        if (transform.position.y < _groundY)
        {
            Vector3 clamped = transform.position;
            clamped.y = _groundY;
            transform.position = clamped;
            _verticalVelocity = 0f;
        }
    }
}
