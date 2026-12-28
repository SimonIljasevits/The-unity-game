using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class CharacterBase : MonoBehaviour, IComparer
{
    public static CharacterBase instance;
    public Vector2 boardPos;
    public TileSlot characterType;

    protected Rigidbody _rigidbody;
    protected float _spawnUpperPos = .08f;
    protected UnityEvent _OnRotationComplete = new UnityEvent();
    protected UnityEvent _OnMoveComplete = new UnityEvent();
    protected Coroutine _rotationInstance;

    private readonly float _minRotationLerpingStopDistance = 2.5f;
    private readonly float _rotationSpeed = 32f;
    private readonly float _moveDuration = 0.14f;


    public int Compare(object x, object y)
    {
        CharacterBase character = (CharacterBase)x;
        CharacterBase character2 = (CharacterBase)y;

        if ((int)character.characterType == (int)character2.characterType)
        {
            return 0;
        }

        return (int)character.characterType > (int)character2.characterType
            ? 1 : -1;
    }

    public virtual void OnYourStep()
    {
        // Some realization
        ChessSystem.NextHalfStep();
    }

    public void MoveToPoint(Vector2 boardPos)
    {
        ChessSystem.ConvertCordinates(boardPos).tileSlot = characterType;

        _OnRotationComplete.AddListener(() => StartCoroutine(MoveToPos(boardPos)));
        RotateToTile(boardPos);
    }

    private void Awake()
    {
        instance = this;
    }

    protected virtual void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();

        if (ChessSystem.isReadyToUse)
        {
            StartCoroutine(Setup());
        }
        else
        {
            ChessSystem._onReadyToUse.AddListener(() => StartCoroutine(Setup()));
        }
    }

    protected virtual IEnumerator Setup()
    {
        if (characterType == TileSlot.Player)
        {
            yield return new WaitForSeconds(.12f);
        }
        else if (characterType == TileSlot.Enemy)
        {
            yield return new WaitForSeconds(Random.Range(.16f, .24f));
        }
        else if (characterType == TileSlot.Wall)
        {
            yield return new WaitForSeconds(Random.Range(.2f, .32f));
        }

        ChessTile tile = ChessSystem.ConvertCordinates(boardPos);
        tile.tileSlot = characterType;

        transform.position = new Vector3(
            tile.transform.position.x,
            tile.transform.position.y + _spawnUpperPos,
            tile.transform.position.z);
    }

    protected void RotateToTile(Vector2 tilePos)
    {
        if (tilePos.x > boardPos.x)
        {
            if(_rotationInstance != null)
            {
                StopCoroutine(_rotationInstance);
            }

            _rotationInstance = 
                StartCoroutine(RotateToRotation(Quaternion.Euler(0, -90, 0)
                ));
        }
        else if (tilePos.x < boardPos.x)
        {
            if (_rotationInstance != null)
            {
                StopCoroutine(_rotationInstance);
            }

            _rotationInstance =
            StartCoroutine(RotateToRotation(Quaternion.Euler(0, 90, 0)
                ));
        }
        else if (tilePos.y > boardPos.y)
        {
            if (_rotationInstance != null)
            {
                StopCoroutine(_rotationInstance);
            }

            _rotationInstance =
            StartCoroutine(RotateToRotation(Quaternion.Euler(0, 180, 0) 
                ));
        }
        else if (tilePos.y < boardPos.y)
        {
            if (_rotationInstance != null)
            {
                StopCoroutine(_rotationInstance);
            }

            _rotationInstance =
            StartCoroutine(RotateToRotation(Quaternion.Euler(0, 0, 0)
                ));
        }
    }

    protected IEnumerator MoveToPos(Vector2 boardPos)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = ChessSystem.ConvertCordinates(boardPos).transform.position;
        endPos.y = startPos.y;

        float elapsed = 0f;
        while (elapsed < _moveDuration)
        {
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / _moveDuration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            Vector3 nextPos = Vector3.Lerp(startPos, endPos, ease);

            _rigidbody.MovePosition(nextPos);
            yield return new WaitForFixedUpdate();
        }

        _rigidbody.MovePosition(endPos);
        transform.position = endPos;
         
        ChessSystem.ConvertCordinates(boardPos).tileSlot = characterType;
        ChessSystem.ConvertCordinates(this.boardPos).tileSlot = TileSlot.Open;

        this.boardPos = boardPos;

        if (characterType == TileSlot.Player && boardPos.y == 7)
        {
            print("bounds");
            // TODO: Another chess starts here
            yield break;
        }

        _OnMoveComplete.Invoke();
        _OnMoveComplete.RemoveAllListeners();
    }

    protected IEnumerator RotateToRotation(Quaternion rotation)
    {
        while (Mathf.Abs(Quaternion.Angle(transform.rotation, rotation)) >
                _minRotationLerpingStopDistance)
        {
            _rigidbody.MoveRotation(Quaternion.Slerp(transform.rotation,
                rotation, 1f - Mathf.Exp(-_rotationSpeed * Time.fixedDeltaTime)));

            yield return new WaitForFixedUpdate();
        }

        _rigidbody.MoveRotation(rotation);
        transform.rotation = rotation;
        _rotationInstance = null;

        _OnRotationComplete.Invoke();
        _OnRotationComplete.RemoveAllListeners();
    }
}
