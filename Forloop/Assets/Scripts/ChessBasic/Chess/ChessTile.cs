using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ChessTile : MonoBehaviour
{
    public TileSlot tileSlot;
    public bool isSelected;
    public Vector2 pos;
    public Material material;
    public UnityEvent<ChessTile> OnMouseDown, OnMouseSelected, OnMouseDeSelected 
        = new UnityEvent<ChessTile>();

    private MeshRenderer _meshRenderer;
    private float _dissolveSpeed = 14f;
    private float _lerpingSpeed = 14f;
    private float _minLerpingDistance = .005f;
    private bool _isTurningOn, _deltaSelected, _isActiveTurnTile;
    private Vector3 _standartPos;
    private Color _baseColor;
    private bool _hasBaseColor;
    private Coroutine _dissolveCoroutine;
    private Coroutine _moveCoroutine;
    private LerpingDirection _curDir;

    public void Turn(bool on)
    {
        _isActiveTurnTile = on;
        UpdateTileHighlight();

        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(LerpToPoint(on ? _standartPos + Vector3.up * 0.12f : _standartPos));

        if (isSelected)
        {
            OnMouseSelected.Invoke(this);
        }

        material.SetFloat("Dissolve", on ? .2f : .7f);
        if (_dissolveCoroutine != null) StopCoroutine(_dissolveCoroutine);
        _dissolveCoroutine = StartCoroutine(Dissolve(on));
    }

    void UpdateTileHighlight()
    {
        if (material == null) return;

        Color targetColor = _baseColor;
        Color emission = Color.black;

        if (_isActiveTurnTile && isSelected)
        {
            targetColor = new Color(0.25f, 1f, 0.55f, 1f);
            emission = new Color(0.15f, 0.9f, 0.45f, 1f) * 0.9f;
        }
        else if (_isActiveTurnTile)
        {
            targetColor = new Color(0.2f, 0.85f, 1f, 1f);
            emission = new Color(0.1f, 0.65f, 0.9f, 1f) * 0.6f;
        }

        if (_hasBaseColor)
        {
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", targetColor);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", targetColor);
        }

        if (material.HasProperty("_EmissionColor"))
        {
            if (emission != Color.black)
                material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
    }

    public void Select(bool isClicked)
    {
        if (isClicked)
        {
            OnMouseDown.Invoke(this);
        }

        _deltaSelected = true;

        if (isSelected)
            return;

        isSelected = true;
        UpdateTileHighlight();

        OnMouseSelected.Invoke(this);
    }

    public void DeSelect()
    {
        OnMouseDeSelected.Invoke(this);

        isSelected = false;
        UpdateTileHighlight();
    }

    private IEnumerator LerpToPoint(Vector3 point)
    {
        if(point == _standartPos)
        {
            _curDir = LerpingDirection.Down;
        }
        else
        {
            _curDir = LerpingDirection.Up;
        }

        float curSpeed = _lerpingSpeed * Time.fixedDeltaTime;
        var _oldDir = _curDir;

        while(Vector3.Distance(transform.position, point) > _minLerpingDistance &&
            _curDir == _oldDir)
        {
            transform.position = Vector3.Lerp(transform.position, point,
                curSpeed);

            yield return new WaitForFixedUpdate();
        }
    }

    private IEnumerator Dissolve(bool positive)
    {
        _isTurningOn = positive;
        float dissolveSpeed = positive ? _dissolveSpeed : -_dissolveSpeed;
        float target = positive ? 1f : -1f;

        while (_isTurningOn == positive)
        {
            float current = material.GetFloat("Dissolve");
            float next = Mathf.Clamp(current + dissolveSpeed * Time.fixedDeltaTime, -1f, 1f);
            material.SetFloat("Dissolve", next);

            if (Mathf.Approximately(next, target))
                break;

            yield return new WaitForFixedUpdate();
        }
    }

    private void Start()
    {
        _standartPos = transform.position;

        _meshRenderer = GetComponentInChildren<MeshRenderer>();

        material = _meshRenderer.material;
        material.SetFloat("Dissolve", 0);

        if (material.HasProperty("_BaseColor"))
        {
            _baseColor = material.GetColor("_BaseColor");
            _hasBaseColor = true;
        }
        else if (material.HasProperty("_Color"))
        {
            _baseColor = material.GetColor("_Color");
            _hasBaseColor = true;
        }

        ChessSystem.instance.tiles.Add(this);
        if (ChessSystem.instance.tiles.Count >= 64)
        {
            ChessSystem._onReadyToUse.Invoke();
        }
    }

    private void LateUpdate()
    {
        if (_deltaSelected)
        {
            _deltaSelected = false;
        }
        else
        {
            DeSelect();
        }
    }

    private enum LerpingDirection
    {
        None, Up, Down
    }
}
public enum TileSlot {  Player, Enemy, Wall, PlayerStep, Open}
