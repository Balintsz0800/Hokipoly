using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Finder : MonoBehaviour
{
    private BoardManager boardManager;
    private Camera mainCamera;
    private Func<int, bool> canPick;
    private Action<int> onPicked;

    private int hoveredIndex = -1;
    private bool isActive;

    public bool IsActive => isActive;

    public void Activate(BoardManager manager, Func<int, bool> canPickTile, Action<int> picked)
    {
        boardManager = manager;
        canPick = canPickTile;
        onPicked = picked;
        mainCamera = Camera.main;
        isActive = boardManager != null && mainCamera != null;
    }

    public void Cancel()
    {
        isActive = false;
        ClearHover();
    }

    private void Update()
    {
        if (!isActive) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            ClearHover();
            return;
        }

        int index = TileUnderMouse();

        if (index >= 0 && canPick != null && !canPick(index))
        {
            index = -1;
        }

        if (index != hoveredIndex)
        {
            ClearHover();
            hoveredIndex = index;
            if (hoveredIndex >= 0) boardManager.GetTile(hoveredIndex).SetHighLight(true);
        }

        if (hoveredIndex >= 0 && Input.GetMouseButtonDown(0))
        {
            int picked = hoveredIndex;
            Cancel();
            onPicked?.Invoke(picked);
        }
    }

    private int TileUnderMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, boardManager.GetCell(0).position);

        if (!plane.Raycast(ray, out float distance)) return -1;

        return boardManager.NearestTile(ray.GetPoint(distance), boardManager.TileSpacing * 0.6f);
    }

    private void ClearHover()
    {
        if (hoveredIndex >= 0 && boardManager != null)
        {
            boardManager.GetTile(hoveredIndex).SetHighLight(false);
        }
        hoveredIndex = -1;
    }
}
