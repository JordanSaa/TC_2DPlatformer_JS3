using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
public int m_MaxHealth = 100;
public int m_CurrentHealth;
public Image m_HealthFill;

public Vector3 m_RespawnPosition;
public float m_RespawnDelay = 1.5f;
public TextMeshProUGUI m_HealthText;

public Color m_HurtColor = Color.red;    // colour when hit
public float m_FlashTime = 0.15f;         // how long the red lasts
public float m_KnockbackForce = 8f;       // sideways push
public float m_KnockbackUpForce = 5f;     // upward pop
public float m_KnockbackTime = 0.2f;      // controls are locked for this long
public float m_InvincibleTime = 1f;       // can't be hurt again for this long after a hit
public float m_BlinkRate = 0.1f;          // how fast the sprite blinks while invincible

Rigidbody2D m_RB;
PlayerMovement m_PlayerMovement;
SpriteRenderer m_Sprite;
Color m_NormalColor;
bool m_IsDead = false;
bool m_IsInvincible = false;
  
    void Start()
    {
        m_CurrentHealth = m_MaxHealth;
        m_RB = GetComponent<Rigidbody2D>();
        m_PlayerMovement = GetComponent<PlayerMovement>();
        m_Sprite = GetComponentInChildren<SpriteRenderer>();
        m_NormalColor = m_Sprite.color;
        m_RespawnPosition = transform.position;
        UpdateHealthUI();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // Damage with no knockback (e.g. wrong quiz answer)
    public void TakeDamage(int amount)
    {
        if (m_IsDead)
            return;

        m_CurrentHealth -= amount;
        UpdateHealthUI();
        StartCoroutine(FlashRed());

        if(m_CurrentHealth <= 0)
        {
            m_IsDead = true;
            StartCoroutine(RespawnCoroutine());
        }
    }

    // Damage from enemies/hazards: pushes the player away, then gives invincibility frames
    public void TakeDamage(int amount, Vector2 hitFrom)
    {
        // Ignore hits while invincible or dashing
        if (m_IsInvincible || (m_PlayerMovement != null && m_PlayerMovement.IsDashing))
            return;

        TakeDamage(amount);

        if (!m_IsDead)
        {
            StartCoroutine(Knockback(hitFrom));
            StartCoroutine(Invincibility());
        }
    }

    IEnumerator Invincibility()
    {
        m_IsInvincible = true;

        // Blink the sprite on and off so the player can see they're invincible
        float timer = 0f;
        while (timer < m_InvincibleTime)
        {
            m_Sprite.enabled = !m_Sprite.enabled;
            yield return new WaitForSeconds(m_BlinkRate);
            timer += m_BlinkRate;
        }

        m_Sprite.enabled = true;
        m_IsInvincible = false;
    }

    IEnumerator FlashRed()
    {
        m_Sprite.color = m_HurtColor;
        yield return new WaitForSeconds(m_FlashTime);
        m_Sprite.color = m_NormalColor;
    }

    IEnumerator Knockback(Vector2 hitFrom)
    {
        if (m_RB == null)
            yield break;

        // Push left or right, away from the thing that hit us
        float direction = transform.position.x >= hitFrom.x ? 1f : -1f;

        if (m_PlayerMovement != null)
        {
            m_PlayerMovement.enabled = false;
        }

        m_RB.linearVelocity = new Vector2(direction * m_KnockbackForce, m_KnockbackUpForce);

        yield return new WaitForSeconds(m_KnockbackTime);

        // Don't give control back if we died during the knockback
        if (m_PlayerMovement != null && !m_IsDead)
        {
            m_PlayerMovement.enabled = true;
        }
    }

    public void Heal(int amount)
    {
        m_CurrentHealth = Mathf.Min(m_CurrentHealth + amount, m_MaxHealth);
        UpdateHealthUI();
    }
    public void SetRespawnPoisition(Vector3 newPos)
    {
        m_RespawnPosition = newPos;
    }
    

    IEnumerator RespawnCoroutine()
    {
        if(m_PlayerMovement != null)
        {
            m_PlayerMovement.enabled = false;
        }
        if(m_RB != null)
        {
            m_RB.linearVelocity = Vector2.zero;
        }

        yield return new WaitForSeconds(m_RespawnDelay);
        transform.position = m_RespawnPosition;
        m_CurrentHealth = m_MaxHealth;
        UpdateHealthUI();
        m_IsDead = false;

        if(m_PlayerMovement !=null)
        {
            m_PlayerMovement.enabled = true;
        }
    }

    void UpdateHealthUI()
    {
     if (m_HealthText != null)
        {
            m_HealthText.text = "Health: " + m_CurrentHealth;
        }

     if (m_HealthFill != null)
        {
     m_HealthFill.fillAmount = (float)m_CurrentHealth / m_MaxHealth;

            if (m_CurrentHealth > 60)
            {
                m_HealthFill.color = Color.green;
            }
            else if (m_CurrentHealth > 30)
            {
                m_HealthFill.color = Color.yellow;
            }
            else
            {
                m_HealthFill.color = Color.red;
            }
        }
    }
}
