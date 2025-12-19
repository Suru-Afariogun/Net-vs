using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    public int maxHP = 10;
    public bool isPlayer;

    private int currentHP;
    private SpriteRenderer sprite;
    public HealthBar healthBar;

    private bool flashing;
    private bool dead;

    void Awake()
{
    currentHP = maxHP;
    sprite = GetComponent<SpriteRenderer>();

    if (healthBar != null)
        healthBar.Initialize(maxHP);
}


   public void TakeDamage(int amount)
{
    if (dead) return;

    currentHP -= amount;
    currentHP = Mathf.Max(currentHP, 0);

    if (healthBar != null)
        healthBar.SetHP(currentHP);

    if (currentHP <= 0)
    {
        Die();
        return;
    }

    if (!flashing)
        StartCoroutine(Flash());
}


    void Die()
    {
        dead = true;

        if (isPlayer)
            GameManager.Instance.PlayerDied();
        else
            GameManager.Instance.EnemyDied();

        Destroy(gameObject);
    }

    IEnumerator Flash()
    {
        flashing = true;

        for (int i = 0; i < 6; i++)
        {
            sprite.enabled = false;
            yield return new WaitForSeconds(0.08f);
            sprite.enabled = true;
            yield return new WaitForSeconds(0.08f);
        }

        flashing = false;
    }
}
