using System.Collections;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;     
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float hopHeight = 0.6f;
    [SerializeField] private float jumpHeight = 4f;

    public int playerId = -1;
    public int currentCell;
    public bool isMoving;

    private BoardManager board;
    private Vector3 offset;
    private float height;

    public void Init(BoardManager boardManager, int id, int startCell, Vector3 tileOffset, float heightAboveTile)
    {
        board = boardManager;
        playerId = id;
        offset = tileOffset;
        height = heightAboveTile;
        currentCell = startCell;

        transform.position = CellPosition(startCell);
        transform.rotation = board.GetCell(startCell).rotation;
    }

    private Vector3 CellPosition(int cell)
    {
        return board.GetCell(cell).position + offset + Vector3.up * height;
    }

    public IEnumerator WalkTo(int target, bool backwards)
    {
        if (board == null || target == currentCell) yield break;

        isMoving = true;
        int count = board.TileCount;
        int safety = count;

        while (currentCell != target && safety-- > 0)
        {
            int next = backwards ? (currentCell - 1 + count) % count : (currentCell + 1) % count;
            yield return StepTo(next, hopHeight);
            currentCell = next;
        }

        isMoving = false;
    }

    public IEnumerator JumpTo(int target)
    {
        if (board == null) yield break;

        isMoving = true;
        yield return StepTo(target, jumpHeight);
        currentCell = target;
        isMoving = false;
    }

    private IEnumerator StepTo(int cell, float arc)
    {
        Vector3 start = transform.position;
        Vector3 end = CellPosition(cell);
        Quaternion startRot = transform.rotation;
        Quaternion endRot = board.GetCell(cell).rotation;

        float distance = Vector3.Distance(start, end);
        float duration = Mathf.Max(0.08f, distance / Mathf.Max(0.01f, moveSpeed));
        float t = 0f;

        while (t < 1f)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / duration);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arc;
            transform.position = pos;
            transform.rotation = Quaternion.RotateTowards(startRot, endRot, rotationSpeed * t * duration);
            yield return null;
        }

        transform.position = end;
        transform.rotation = endRot;
    }
}
