using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBar : MonoBehaviour
{
    public BossHealth boss;
    public Slider slider;
    public TMP_Text nameText;
    public string bossName = "DRAGON";

    void Start()
    {
        if (nameText != null) nameText.text = bossName;
        if (boss == null) return;

        boss.OnHealthChanged += Refresh;
        Refresh(boss.CurrentHealth, boss.maxHealth);
    }

    void OnDestroy()
    {
        if (boss != null) boss.OnHealthChanged -= Refresh;
    }

    void Refresh(int current, int max)
    {
        if (slider != null)
            slider.value = (float)current / max;
    }
}