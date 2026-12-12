using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private BoardTile[] boardTiles;

    public BoardTile[] BoardTiles => boardTiles;
    public int TileCount => boardTiles != null ? boardTiles.Length : 0;
    public float TileSpacing { get; private set; } = 4f;
    
    public BoardTile GetTile(int index)
    {
        return boardTiles[index];
    }

    public Transform GetCell(int index)
    {
        return boardTiles[index].transform;
    }

    public int FindFirst(TileType type)
    {
        for (int i = 0; i < TileCount; i++)
        {
            if (boardTiles[i] != null && boardTiles[i].Type == type)
            {
                return i;
            }
        }

        return -1;
    }

    public int IndexOf(BoardTile tile)
    {
        return System.Array.IndexOf(boardTiles, tile);
    }

    public int NearestTile(Vector3 point, float maxDistance)
    {
        int nearestIndex = -1;
        float nearestDistance = maxDistance;
        Vector2 target = new Vector2(point.x, point.z);

        for (int i = 0; i < TileCount; i++)
        {
            Vector3 position = boardTiles[i].transform.position;
            Vector2 tilePosition = new Vector2(position.x, position.z);

            float distance = Vector2.Distance(tilePosition, target);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        return nearestIndex;
    }

    public void ClearAllHighlights()
    {
        SetTileHighlights(false);
    }

    public void HighlightTiles()
    {
        SetTileHighlights(true);
    }

    private void SetTileHighlights(bool highlighted)
    {
        foreach (BoardTile tile in boardTiles)
        {
            if (tile != null)
            {
                tile.SetHighLight(highlighted);
            }
        }
    }
}