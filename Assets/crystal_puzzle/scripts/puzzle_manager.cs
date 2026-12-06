
using UnityEngine;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public RectTransform board;
    public PuzzlePiece[] pieces;
    public GameObject puzzleWindow;

    public float snapDistance = 35f;

    [Header("Crystal Reward")]
    public crystal_cam crystalCamera;

    private List<HashSet<PuzzlePiece>> groups =
        new List<HashSet<PuzzlePiece>>();

    private bool puzzleCompleted = false;

    private void Start()
    {
        groups.Clear();

        foreach (PuzzlePiece piece in pieces)
        {
            HashSet<PuzzlePiece> newGroup =
                new HashSet<PuzzlePiece>();

            newGroup.Add(piece);
            groups.Add(newGroup);

            piece.Initialize(this);
        }
    }

    public Vector2 GetTargetPosition(int index)
    {
        int row = index / 3;
        int column = index % 3;

        float cellWidth = board.rect.width / 3f;
        float cellHeight = board.rect.height / 3f;

        float x = -board.rect.width / 2f
                  + cellWidth * (column + 0.5f);

        float y = board.rect.height / 2f
                  - cellHeight * (row + 0.5f);

        return new Vector2(x, y);
    }

    public HashSet<PuzzlePiece> FindGroup(PuzzlePiece piece)
    {
        foreach (HashSet<PuzzlePiece> group in groups)
        {
            if (group.Contains(piece))
                return group;
        }

        return null;
    }

    public void TryPlace(PuzzlePiece piece)
    {
        if (puzzleCompleted)
            return;

        HashSet<PuzzlePiece> currentGroup = FindGroup(piece);

        if (currentGroup == null)
            return;

        Vector2 target = GetTargetPosition(piece.index);

        float distance = Vector2.Distance(
            piece.Rect.anchoredPosition,
            target
        );

        if (distance > snapDistance)
            return;

        Vector2 difference = target - piece.Rect.anchoredPosition;

        foreach (PuzzlePiece member in currentGroup)
        {
            member.Rect.anchoredPosition += difference;
            member.isPlaced = true;
        }

        MergeNeighborGroups(currentGroup);

        Debug.Log("Placed piece: " + piece.index);

        CheckVictory();
    }

    private void MergeNeighborGroups(HashSet<PuzzlePiece> currentGroup)
    {
        bool merged;

        do
        {
            merged = false;

            foreach (PuzzlePiece member in
                     new List<PuzzlePiece>(currentGroup))
            {
                foreach (HashSet<PuzzlePiece> otherGroup in
                         new List<HashSet<PuzzlePiece>>(groups))
                {
                    if (otherGroup == currentGroup)
                        continue;

                    foreach (PuzzlePiece other in otherGroup)
                    {
                        if (other.isPlaced && AreNeighbors(member, other))
                        {
                            foreach (PuzzlePiece item in otherGroup)
                                currentGroup.Add(item);

                            groups.Remove(otherGroup);

                            merged = true;
                            break;
                        }
                    }

                    if (merged)
                        break;
                }

                if (merged)
                    break;
            }

        } while (merged);
    }

    private bool AreNeighbors(PuzzlePiece a, PuzzlePiece b)
    {
        int rowA = a.index / 3;
        int colA = a.index % 3;

        int rowB = b.index / 3;
        int colB = b.index % 3;

        return Mathf.Abs(rowA - rowB) +
               Mathf.Abs(colA - colB) == 1;
    }

    private void CheckVictory()
    {
        if (!puzzleCompleted &&
            groups.Count == 1 &&
            groups[0].Count == 9)
        {
            puzzleCompleted = true;

            Debug.Log("THE RUNE IS COMPLETE!");

            Invoke(nameof(CompletePuzzle), 1f);
        }
    }

    private void CompletePuzzle()
    {
        HidePuzzleWindow();

        if (crystalCamera != null)
        {
            crystalCamera.TransformPlayer();
        }
        else
        {
            Debug.LogError("Crystal Camera is not assigned!");
        }
    }

    public void StartGame()
    {
        puzzleWindow.SetActive(true);
        Debug.Log("Crystal Temple puzzle started!");
    }

    public void HidePuzzleWindow()
    {
        puzzleWindow.SetActive(false);
    }
}
