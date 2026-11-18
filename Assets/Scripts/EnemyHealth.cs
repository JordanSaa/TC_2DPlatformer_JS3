using System.Collections;
using UnityEngine;

// Enemy health, gives score when defeated
public class EnemyHealth : MonoBehaviour
{
public int m_MaxHealth = 50;
public int m_CurrentHealth;
public int m_ScoreValue = 20;   //score given on defeat

public Color m_HurtColor = Color.red;  // colour when hit
public float m_FlashTime = 0.15f;       // how long the red lasts
public float m_KnockbackDistance = 1f;  // how far the enemy gets pushed
public float m_KnockbackTime = 0.15f;   // how long the push takes

private bool m_IsDead = false;   // stops score being given twice

SpriteRenderer m_Sprite;
Color m_NormalColor;
Enemy m_Enemy;

    void Start()
    {
        m_CurrentHealth = m_MaxHealth;

        m_Sprite = GetComponentInChildren<SpriteRenderer>();
        m_NormalColor = m_Sprite.color;

        m_Enemy = GetComponent<Enemy>();
    }

    // Damage with no knockback
    public void TakeDamage(int amount)
    {
        if (m_IsDead)
            return;

        m_CurrentHealth -= amount;
        StartCoroutine(FlashRed());

        if (m_CurrentHealth <= 0)
        {
            Die();
        }
    }

    // Called by PlayerAttack when hit - pushes the enemy away from the player
    public void TakeDamage(int amount, Vector2 hitFrom)
    {
        TakeDamage(amount);

        if (!m_IsDead)
        {
            StartCoroutine(Knockback(hitFrom));
        }
    }

    IEnumerator FlashRed()
    {
        m_Sprite.color = m_HurtColor;
        yield return new WaitForSeconds(m_FlashTime);
        m_Sprite.color = m_NormalColor;
    }

    IEnumerator Knockback(Vector2 hitFrom)
    {
        SetPatrolEnabled(false);

        float direction = transform.position.x >= hitFrom.x ? 1f : -1f;
        Vector3 start = transform.position;
        Vector3 end = start + new Vector3(direction * m_KnockbackDistance, 0f, 0f);

        float t = 0f;
        while (t < m_KnockbackTime)
        {
            t += Time.deltaTime;
            float p = 1f - Mathf.Pow(1f - t / m_KnockbackTime, 2f); // fast then slow
            transform.position = Vector3.Lerp(start, end, p);
            yield return null;
        }

        SetPatrolEnabled(true);
    }

    void SetPatrolEnabled(bool on)
    {
        if (m_Enemy != null) m_Enemy.enabled = on;
    }

    void Die()
    {
        m_IsDead = true;

        // Find the ScoreManager and add points
        ScoreManager scoreManager = Object.FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            scoreManager.AddScore(m_ScoreValue);
        }

        // Stop it hurting the player, show the red flash, then remove it
        SetPatrolEnabled(false);
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        Destroy(gameObject, m_FlashTime);
    }
}
