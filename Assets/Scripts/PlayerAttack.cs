using System.Collections;
using UnityEngine;

// Lets the player attack enemies once they have the sword
public class PlayerAttack : MonoBehaviour
{
public bool m_HasSword = false;       // set to true by Sword.cs

public int m_Damage = 25;             // damage per hit
public float m_AttackRange = 1.0f;    // radius of the hit circle
public float m_AttackCooldown = 0.5f; // wait before the next attack
public float m_HitDelay = 0.15f;      // wait so the hit lands mid-swing
public Transform m_AttackPoint;       // centre of the hit circle

public bool m_RandomAttack = false;   // false = take turns, true = random
public float m_ComboResetTime = 1.0f; // time before the combo goes back to Attack 1

private bool m_CanAttack = true;        // stops attack spamming
private bool m_UseSecondAttack = false; // which attack plays next
private float m_LastAttackTime;         // time of the last swing

public AudioClip[] m_SwingSounds;     // Sword Attack 1-3
public AudioClip[] m_HitSounds;       // Sword Impact Hit 1-3

Animator m_Animator;
AudioSource m_Audio;

    void Start()
    {
        m_Animator = GetComponent<Animator>();
        m_Audio = GetComponent<AudioSource>();

        // Keep the sword from an earlier scene
        if (GameData.m_HasSword)
        {
            m_HasSword = true;
        }
    }

    void Update()
    {
        // No sword = no attacking
        if (!m_HasSword)
            return;

        // Attack with Left Mouse
        if (Input.GetMouseButtonDown(0) && m_CanAttack)
            {
            StartCoroutine(Attack());
        }
    }

    // Called by Sword.cs on pickup
    public void PickUpSword()
    {
        m_HasSword = true;
    }

    IEnumerator Attack()
    {
        m_CanAttack = false;

        // Choose which attack animation to play
        if (m_RandomAttack)
        {
            m_UseSecondAttack = Random.Range(0, 2) == 1; // coin flip
        }
        else if (Time.time - m_LastAttackTime > m_ComboResetTime)
        {
            m_UseSecondAttack = false; // too slow, restart the combo
        }

        m_Animator.SetTrigger(m_UseSecondAttack ? "Attack2" : "Attack");

        // Play a random swing sound
        PlayRandomSound(m_SwingSounds);

        // Next swing uses the other attack
        m_UseSecondAttack = !m_UseSecondAttack;
        m_LastAttackTime = Time.time;

        yield return new WaitForSeconds(m_HitDelay);

        // Find everything inside the attack circle
        Collider2D[] hits = Physics2D.OverlapCircleAll(m_AttackPoint.position, m_AttackRange);

        // Damage only things with EnemyHealth
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(m_Damage, transform.position);
                PlayRandomSound(m_HitSounds);
            }
        }

        yield return new WaitForSeconds(m_AttackCooldown);

        m_CanAttack = true;
    }

    // Skips the sound if it hasn't been set in the Inspector
    void PlayRandomSound(AudioClip[] clips)
    {
        if (m_Audio == null || clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null)
            m_Audio.PlayOneShot(clip);
    }

    // Draws the attack range in the Scene view
    private void OnDrawGizmosSelected()
    {
        if (m_AttackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(m_AttackPoint.position, m_AttackRange);
    }
}
