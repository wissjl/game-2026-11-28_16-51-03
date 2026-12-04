
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class PuzzlePiece : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Piece Information")]
    public int index;
    public bool isPlaced;

    public RectTransform Rect { get; private set; }

    private PuzzleManager manager;
    private Canvas canvas;

    private Vector2 previousMousePosition;

    private void Awake()
    {
        Rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void Initialize(PuzzleManager puzzleManager)
    {
        manager = puzzleManager;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        previousMousePosition = eventData.position;

        // Bring the selected piece to the front visually.
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (manager == null || canvas == null)
            return;

        Vector2 movement =
            (eventData.position - previousMousePosition)
            / canvas.scaleFactor;

        HashSet<PuzzlePiece> group = manager.FindGroup(this);

        if (group == null)
            return;

        // Move every piece in this connected group.
        foreach (PuzzlePiece piece in group)
        {
            piece.Rect.anchoredPosition += movement;
        }

        previousMousePosition = eventData.position;

        // The group is no longer correctly positioned while being dragged.
        foreach (PuzzlePiece piece in group)
        {
            piece.isPlaced = false;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (manager != null)
        {
            manager.TryPlace(this);
        }
    }
}
