using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    private int maxHP;

    public void Initialize(int max)
    {
        maxHP = max;
        SetHP(max);
    }

    public void SetHP(int current)
    {
        fillImage.fillAmount = (float)current / maxHP;
    }
}
