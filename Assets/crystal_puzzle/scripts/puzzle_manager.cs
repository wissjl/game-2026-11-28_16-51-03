
using UnityEngine;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public RectTransform board;
    public PuzzlePiece[] pieces;
    public GameObject puzzleWindow;

    public float snapDistance = 35f;

    private List<HashSet<PuzzlePiece>> groups =
        new List<HashSet<PuzzlePiece>>();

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

    // Calculates the correct center position of a piece.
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

    // Returns the group containing a particular piece.
    public HashSet<PuzzlePiece> FindGroup(PuzzlePiece piece)
    {
        foreach (HashSet<PuzzlePiece> group in groups)
        {
            if (group.Contains(piece))
                return group;
        }

        return null;
    }

    // Called when the player releases a piece.
    public void TryPlace(PuzzlePiece piece)
    {
        HashSet<PuzzlePiece> currentGroup = FindGroup(piece);

        if (currentGroup == null)
            return;

        Vector2 target = GetTargetPosition(piece.index);

        float distance = Vector2.Distance(
            piece.Rect.anchoredPosition,
            target
        );

        // Is the dragged piece close enough to its correct position?
        if (distance > snapDistance)
            return;

        // Move the entire group by the same amount.
        Vector2 difference = target - piece.Rect.anchoredPosition;

        foreach (PuzzlePiece member in currentGroup)
        {
            member.Rect.anchoredPosition += difference;
            member.isPlaced = true;
        }

        // Look for neighboring groups that can connect.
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

            // Find a group containing a correct neighboring piece.
            foreach (PuzzlePiece member in  new List<PuzzlePiece>(currentGroup))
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
                            // Add every piece from the other group.
                            foreach (PuzzlePiece item in otherGroup)
                            {
                                currentGroup.Add(item);
                            }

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

    // Checks whether two pieces are neighbors in the original image.
    private bool AreNeighbors(PuzzlePiece a, PuzzlePiece b)
    {
        int rowA = a.index / 3;
        int colA = a.index % 3;

        int rowB = b.index / 3;
        int colB = b.index % 3;

        int rowDifference = Mathf.Abs(rowA - rowB);
        int colDifference = Mathf.Abs(colA - colB);

        return rowDifference + colDifference == 1;
    }

    private void CheckVictory()
    {
        if (groups.Count == 1 && groups[0].Count == 9)
        {
            Debug.Log("THE RUNE IS COMPLETE!");
            Invoke(nameof(HidePuzzleWindow), 1f);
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
