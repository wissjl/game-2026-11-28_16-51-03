using UnityEngine;
using UnityEngine.UI;

public class HeartsUI : MonoBehaviour
{
    public Image[] hearts;

    [Header("Sprites")]
    public Sprite fullHeart;
    public Sprite emptyHeart;   // optional: if empty, the full heart is tinted instead

    [Header("Colors")]
    public Color fullColor = Color.white;
    public Color emptyColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    void Start()
    {
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnHealthChanged += Refresh;
            Refresh(PlayerHealth.Instance.CurrentHealth, PlayerHealth.Instance.maxHealth);
        }
    }

    void OnDestroy()
    {
        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnHealthChanged -= Refresh;
    }

    void Refresh(int current, int max)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            bool isFull = i < current;

            if (fullHeart != null)
            {
                if (isFull)
                {
                    hearts[i].sprite = fullHeart;
                    hearts[i].color = fullColor;
                }
                else if (emptyHeart != null)
                {
                    hearts[i].sprite = emptyHeart;
                    hearts[i].color = fullColor;
                }
                else
                {
                    hearts[i].sprite = fullHeart;
                    hearts[i].color = emptyColor;
                }
            }
            else
            {
                hearts[i].color = isFull ? Color.red : emptyColor;
            }
        }
    }
}