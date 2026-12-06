
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DynamicHammerSlider : MonoBehaviour
{
    [Header("Slider")]
    public RectTransform backgroundBar;
    public RectTransform successZone;
    public RectTransform movingMarker;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text progressText;
    public TMP_Text messageText;

    [Header("Settings")]
    public float roundDuration = 4f;
    public int requiredHits = 3;
    public float minZoneWidth = 0.12f;
    public float maxZoneWidth = 0.22f;

    private float elapsed;
    private int successes;
    private float zoneStart;
    private float zoneEnd;
    private bool running;
    private bool finished;
    private bool isHoldingSpace;

    public camera cam;




    void Update()
    {
        if (!running || finished)
            return;

        // Start the timer when Space is pressed.
        if (Input.GetKeyDown(KeyCode.Space) && !isHoldingSpace)
        {
            isHoldingSpace = true;
            elapsed = 0f;
        }

        // Timer only increases while Space is held.
        if (isHoldingSpace)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / roundDuration);

            // Move marker from left to right.
            float x = progress * backgroundBar.rect.width;

            movingMarker.anchoredPosition =
                new Vector2(x, movingMarker.anchoredPosition.y);

            timerText.text = elapsed.ToString("F2") + "s";

            // Fail if the player holds Space for too long.
            if (elapsed >= roundDuration)
            {
                isHoldingSpace = false;
                Fail();
                return;
            }
        }

        // Check the result when Space is released.
        if (Input.GetKeyUp(KeyCode.Space) && isHoldingSpace)
        {
            isHoldingSpace = false;

            float progress = elapsed / roundDuration;

            CheckHit(progress);
        }
    }

    public void StartGame()
    {
        gameObject.SetActive(true);
        successes = 0;
        finished = false;
        running = true;

        StartRound();
    }

    void StartRound()
    {
        elapsed = 0f;
        isHoldingSpace = false;

        float zoneWidth = Random.Range(minZoneWidth, maxZoneWidth);

        zoneStart = Random.Range(0.1f, 0.9f - zoneWidth);
        zoneEnd = zoneStart + zoneWidth;

        successZone.anchorMin = new Vector2(zoneStart, 0);
        successZone.anchorMax = new Vector2(zoneEnd, 1);

        successZone.offsetMin = Vector2.zero;
        successZone.offsetMax = Vector2.zero;

        movingMarker.anchoredPosition = Vector2.zero;

        progressText.text = successes + "/" + requiredHits;
        messageText.text = "Hold SPACE and release in the green zone!";
        timerText.text = "0.00s";
    }
    void CheckHit(float progress)
    {
        if (progress >= zoneStart && progress <= zoneEnd)
        {
            successes++;

            if (successes >= requiredHits)
            {
                Win();
            }
            else
            {
                StartRound();
                messageText.text = "Perfect! Next hit!";
            }
        }
        else
        {
            Fail();
        }
    }

    void Fail()
    {
        running = false;
        successes = 0;

        progressText.text = "0/" + requiredHits;
        messageText.text = "Missed! Try again.";

        Invoke(nameof(StartGame), 1.5f);
    }

    void Win()
    {
        running = false;
        finished = true;

        progressText.text = successes + "/" + requiredHits;
        messageText.text = "Sword shaped successfully!";

        cam.EnablePlayerMovement();
        Invoke(nameof(HideGame), 1.5f);
        
    }
    void HideGame()
    {
        gameObject.SetActive(false);
    }
}
