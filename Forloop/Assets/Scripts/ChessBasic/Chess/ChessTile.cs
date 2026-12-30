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
    private bool _isTurningOn, _deltaSelected;
    private Vector3 _standartPos;
    private Coroutine _dissolveCoroutine;
    private Coroutine _moveCoroutine;
    private LerpingDirection _curDir;
    private GameObject _dangerMarker;
    private GameObject _goalMarker;

    public void SetGoal(bool goal)
    {
        if (goal && _goalMarker == null)
        {
            _goalMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _goalMarker.name = "GoalMarker";
            Destroy(_goalMarker.GetComponent<Collider>());
            _goalMarker.transform.position = _standartPos + Vector3.up * 0.008f;
            _goalMarker.transform.localScale = new Vector3(0.036f, 0.003f, 0.036f);
            _goalMarker.transform.SetParent(transform, true);

            var rend = _goalMarker.GetComponent<Renderer>();
            if (rend != null)
            {
                Shader s = Shader.Find("Sprites/Default");
                if (s == null) s = Shader.Find("Standard");
                Material m = new Material(s);
                m.color = new Color(0.2f, 0.95f, 0.55f, 0.55f);
                rend.material = m;
            }
        }

        if (_goalMarker != null)
            _goalMarker.SetActive(goal);
    }

    public void SetDanger(bool danger)
    {
        if (danger && _dangerMarker == null)
        {
            _dangerMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _dangerMarker.name = "DangerMarker";
            Destroy(_dangerMarker.GetComponent<Collider>());
            _dangerMarker.transform.position = _standartPos + Vector3.up * 0.012f;
            _dangerMarker.transform.localScale = new Vector3(0.016f, 0.004f, 0.016f);
            _dangerMarker.transform.SetParent(transform, true);

            var rend = _dangerMarker.GetComponent<Renderer>();
            if (rend != null)
            {
                Shader s = Shader.Find("Sprites/Default");
                if (s == null) s = Shader.Find("Standard");
                Material m = new Material(s);
                m.color = new Color(1f, 0.22f, 0.22f, 0.85f);
                rend.material = m;
            }
        }

        if (_dangerMarker != null)
            _dangerMarker.SetActive(danger);
    }

    public void Turn(bool on)
    {
        if (on)
        {
            transform.position = _standartPos;
        }

        if (isSelected)
        {
            OnMouseSelected.Invoke(this);
        }

        material.SetFloat("Dissolve", on ? .2f : .7f);
        if (_dissolveCoroutine != null) StopCoroutine(_dissolveCoroutine);
        _dissolveCoroutine = StartCoroutine(Dissolve(on));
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

        OnMouseSelected.Invoke(this);
    }

    public void DeSelect()
    {
        OnMouseDeSelected.Invoke(this);

        isSelected = false;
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

        ChessSystem.instance.tiles.Add(this);
        if (pos.y == 7)
            SetGoal(true);

        if (ChessSystem.instance.tiles.Count >= 64)
        {
            ChessSystem.isReadyToUse = true;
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
