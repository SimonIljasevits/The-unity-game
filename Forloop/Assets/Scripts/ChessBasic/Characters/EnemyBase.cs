using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyBase : CharacterBase
{
    [SerializeField] protected int _instantiateOnStep;
    [SerializeField] protected GameObject _fightEnemy;
    [SerializeField] protected float _lightMaxIntensity, _lightTurnSpeed;
    [SerializeField] public Vector2[] _path;
    public bool loopPath = true;
    public bool isHunter = false;
    protected int _currentPathNum;
    protected MeshRenderer _meshRenderer;
    protected BoxCollider _collider;
    protected List<Light> _eyes = new List<Light>();
    protected UnityEvent _onEyeTurnedRed = new UnityEvent();

    private UnityAction _setupAction;

    public void Remove()
    {
        QuickGuideUI.EnemiesDefeated++;
        ChessSystem.ConvertCordinates(boardPos).tileSlot =
            TileSlot.Open;
        ChessSystem.instance.characters.Remove(this);
        Destroy(gameObject);
    }

    public bool TryGetNextMove(out Vector2 nextPos)
    {
        if (_meshRenderer != null && _meshRenderer.enabled)
        {
            if (isHunter && TryPickHunterTile(out nextPos))
                return true;

            if (_path != null && _path.Length > 0)
            {
                int idx = _currentPathNum < _path.Length ? _currentPathNum : (loopPath ? 0 : -1);
                if (idx >= 0)
                {
                    nextPos = _path[idx];
                    return true;
                }
            }
        }
        nextPos = boardPos;
        return false;
    }

    bool TryPickHunterTile(out Vector2 bestPos)
    {
        bestPos = boardPos;
        if (PlayerCharacterBase._currentPlayer == null) return false;

        Vector2 playerPos = PlayerCharacterBase._currentPlayer.boardPos;
        float bestDist = Vector2.Distance(boardPos, playerPos);
        bool found = false;

        foreach (ChessTile tile in ChessSystem.OverlapBox(boardPos, true))
        {
            float d = Vector2.Distance(tile.pos, playerPos);
            if (d < bestDist)
            {
                bestDist = d;
                bestPos = tile.pos;
                found = true;
            }
        }
        return found;
    }

    public override void OnYourStep()
    {
        if (!_meshRenderer.enabled)
        {
            ChessSystem.NextHalfStep(0);
            return;
        }

        // If already adjacent to player, engage immediately
        foreach (ChessTile adj in ChessSystem.OverlapBox(boardPos, false))
        {
            if (adj.tileSlot == TileSlot.Player)
            {
                TryStartFight();
                return;
            }
        }

        if (isHunter && TryPickHunterTile(out Vector2 huntPos))
        {
            _OnMoveComplete.RemoveAllListeners();
            _OnMoveComplete.AddListener(() => StartFight());
            MoveToPoint(huntPos);
            return;
        }

        if (_path != null && _path.Length > 0)
        {
            if (_currentPathNum >= _path.Length)
            {
                if (loopPath) _currentPathNum = 0;
                else { TryStartFight(); return; }
            }

            Vector2 nextPos = _path[_currentPathNum];
            _currentPathNum++;
            ChessTile target = ChessSystem.ConvertCordinates(nextPos);
            if (target != null && target.tileSlot == TileSlot.Open)
            {
                _OnMoveComplete.RemoveAllListeners();
                _OnMoveComplete.AddListener(() => StartFight());
                MoveToPoint(nextPos);
                return;
            }
        }

        TryStartFight();
    }

    protected override void Start()
    {
        base.Start();

        _meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (isHunter && _meshRenderer != null)
        {
            _meshRenderer.material.color = new Color(0.9f, 0.25f, 0.25f, 1f);
        }

        _collider = GetComponent<BoxCollider>();
        _collider.isTrigger = true;

        foreach(Transform child in transform)
        {
            if(child.TryGetComponent(out Light eyeLight))
            {
                _eyes.Add(eyeLight);
            }
        }
    }

    protected override IEnumerator Setup()
    {
        _meshRenderer.enabled = false;

        if(_instantiateOnStep != ChessSystem.currentStep)
        {
            _setupAction = () => StartCoroutine(Setup());
            ChessSystem.onNextStep.AddListener(_setupAction);
        }
        else
        {
            try
            {
                ChessSystem.onNextStep.RemoveListener(_setupAction);
            }
            catch {}

            _collider.isTrigger = false;

            _meshRenderer.enabled = true;

            yield return StartCoroutine(base.Setup());
        }
    }

    protected virtual IEnumerator EyeLightTurning(bool on)
    {
        float newIntensity = on ? _lightMaxIntensity : 0;

        while (Mathf.DeltaAngle(_eyes[0].intensity, newIntensity) > .01f)
        {
            yield return new WaitForFixedUpdate();

            float delta = Time.fixedDeltaTime * _lightTurnSpeed;

            foreach (Light eye in _eyes)
            {
                eye.intensity = Mathf.Lerp(eye.intensity, newIntensity, delta);
            }
        }

        _onEyeTurnedRed.Invoke();
        _onEyeTurnedRed.RemoveAllListeners();
    }

    protected virtual void TryStartFight()
    {
        bool playerFinded = false;

        foreach (ChessTile tile in ChessSystem.OverlapBox(boardPos, false))
        {
            if (tile.tileSlot == TileSlot.Player)
            {
                playerFinded = true;

                _OnRotationComplete.AddListener(() =>
                FightManager.StartFight
                (ChessSystem.instance.location,
                PlayerCharacterBase._currentPlayer._playerFightCharacter,
                _fightEnemy,
                this));
                RotateToTile(tile.pos);

                break;
            }
        }

        if (!playerFinded)
        {
            ChessSystem.NextHalfStep(0);
        }
    }

    protected virtual void StartFight()
    {
        bool playerFinded = false;

        foreach (ChessTile tile in ChessSystem.OverlapBox(boardPos, false))
        {
            if (tile.tileSlot == TileSlot.Player)
            {
                playerFinded = true;

                _OnRotationComplete.AddListener(() =>
                FightManager.StartFight
                (ChessSystem.instance.location,
                PlayerCharacterBase._currentPlayer._playerFightCharacter,
                _fightEnemy,
                this));
                RotateToTile(tile.pos);

                break;
            }
        }

        if (!playerFinded)
        {
            ChessSystem.NextHalfStep();
        }
    }
}
