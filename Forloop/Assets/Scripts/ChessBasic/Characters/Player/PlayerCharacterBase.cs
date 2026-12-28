using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerCharacterBase : CharacterBase
{
    public static PlayerCharacterBase _currentPlayer;
    public GameObject _playerFightCharacter;
    protected ChessTile[] _currentTiles;
    bool _isPlayerTurn;

    public bool IsPlayerTurn => _isPlayerTurn;

    public override void OnYourStep()
    {
        _currentTiles = ChessSystem.OverlapBox(boardPos, true);
        _isPlayerTurn = true;

        foreach(ChessTile tile in _currentTiles)
        {
            tile.OnMouseSelected.AddListener(OnMouseTileSelect);
            tile.OnMouseDown.AddListener(OnMouseTileDown);

            tile.Turn(true);
        }
    }

    private void Awake()
    {
        _currentPlayer = this;
    }

    private void Update()
    {
        if (!_isPlayerTurn || _currentTiles == null || _currentTiles.Length == 0)
            return;

        if (QuickGuideUI.IsGuideOpen)
            return;

        float h = 0f;
        float v = 0f;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) v = 1f;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) v = -1f;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) h = 1f;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) h = -1f;

        if (h == 0f && v == 0f)
            return;

        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;
        if (Camera.main != null)
        {
            camForward = Camera.main.transform.forward;
            camForward.y = 0f;
            if (camForward.sqrMagnitude > 0.001f) camForward.Normalize();
            else camForward = Vector3.forward;

            camRight = Camera.main.transform.right;
            camRight.y = 0f;
            if (camRight.sqrMagnitude > 0.001f) camRight.Normalize();
            else camRight = Vector3.right;
        }

        Vector3 wishDir = (camForward * v + camRight * h).normalized;
        ChessTile bestTile = null;
        float bestDot = 0.45f;

        foreach (ChessTile tile in _currentTiles)
        {
            if (tile == null) continue;
            Vector3 toTile = tile.transform.position - transform.position;
            toTile.y = 0f;
            if (toTile.sqrMagnitude < 0.001f) continue;

            float dot = Vector3.Dot(toTile.normalized, wishDir);
            if (dot > bestDot)
            {
                bestDot = dot;
                bestTile = tile;
            }
        }

        if (bestTile != null)
        {
            ExecuteMove(bestTile);
        }
    }

    private void OnMouseTileSelect(ChessTile tile)
    {
        if (!_isPlayerTurn || QuickGuideUI.IsGuideOpen) return;
        RotateToTile(tile.pos);
    }

    private void OnMouseTileDown(ChessTile tile)
    {
        if (!_isPlayerTurn || QuickGuideUI.IsGuideOpen) return;
        ExecuteMove(tile);
    }

    private void ExecuteMove(ChessTile tile)
    {
        _isPlayerTurn = false;
        MoveToPoint(tile.pos);

        foreach (ChessTile stile in _currentTiles)
        {
            stile.Turn(false);

            stile.OnMouseSelected.RemoveAllListeners();
            stile.OnMouseDown.RemoveAllListeners();
        }
        _currentTiles = Array.Empty<ChessTile>();

        _OnMoveComplete.RemoveAllListeners();
        _OnMoveComplete.AddListener(() => ChessSystem.NextHalfStep());
    }
}
