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
        ChessSystem.RefreshDangerMarkers(true);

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
        GameAudio.PlayTileClick();
        ChessSystem.RefreshDangerMarkers(false);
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
