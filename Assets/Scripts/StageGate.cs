
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class StageGate : MonoBehaviour
{
    [Header("Required amounts")]
    public int woodNeeded = 3;
    public int ironNeeded = 2;
    public int crystalNeeded = 3;

    [Header("Next stage")]
    public string nextSceneName = "level2";

    [Header("Message")]
    public TMP_Text messageText;
    public float messageDuration = 3f;

    [Header("Optional visuals")]
    public Sprite closedSprite;
    public Sprite openSprite;

    [Header("Transition")]
    public float transitionDelay = 1f;

    private SpriteRenderer sr;
    private Coroutine messageRoutine;
    private bool isLoading = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnItemChanged += OnInventoryChanged;

        UpdateVisual();
    }

    void OnDestroy()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnItemChanged -= OnInventoryChanged;
    }

    void OnInventoryChanged(ItemType type, int count)
    {
        UpdateVisual();
    }

    bool IsComplete()
    {
        if (Inventory.Instance == null)
            return false;

        return Inventory.Instance.Has(ItemType.Wood, woodNeeded)
            && Inventory.Instance.Has(ItemType.Iron, ironNeeded)
            && Inventory.Instance.Has(ItemType.Crystal, crystalNeeded);
    }

    void UpdateVisual()
    {
        if (sr == null || closedSprite == null || openSprite == null)
            return;

        sr.sprite = IsComplete() ? openSprite : closedSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || isLoading)
            return;

        if (IsComplete())
        {
            isLoading = true;

            ShowMessage("Stage complete!");

            Debug.Log("Gate opened. All materials collected.");

            StartCoroutine(LoadNextScene());
        }
        else
        {
            ShowMessage(BuildMissingMessage());
        }
    }

    IEnumerator LoadNextScene()
    {
        Debug.Log("Preparing to load Level 2...");

        // Wait even if the game is paused.
        yield return new WaitForSecondsRealtime(1f);

        Debug.Log("Loading Level 2 at Build Index 1");

        SceneManager.LoadScene(1);
    }

    string BuildMissingMessage()
    {
        if (Inventory.Instance == null)
            return "Inventory not available!";

        int w = Mathf.Max(
            0,
            woodNeeded - Inventory.Instance.Get(ItemType.Wood)
        );

        int i = Mathf.Max(
            0,
            ironNeeded - Inventory.Instance.Get(ItemType.Iron)
        );

        int c = Mathf.Max(
            0,
            crystalNeeded - Inventory.Instance.Get(ItemType.Crystal)
        );

        string msg = "You still need:";

        if (w > 0) msg += "\n" + w + " Wood";
        if (i > 0) msg += "\n" + i + " Iron";
        if (c > 0) msg += "\n" + c + " Crystal";

        return msg;
    }

    void ShowMessage(string text)
    {
        if (messageText == null)
            return;

        if (messageRoutine != null)
            StopCoroutine(messageRoutine);

        messageRoutine = StartCoroutine(MessageRoutine(text));
    }

    IEnumerator MessageRoutine(string text)
    {
        messageText.text = text;

        yield return new WaitForSeconds(messageDuration);

        messageText.text = "";
        messageRoutine = null;
    }
}
