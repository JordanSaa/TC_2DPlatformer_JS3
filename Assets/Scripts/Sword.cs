using UnityEngine;

// Sword pickup that lets the player attack
public class Sword : MonoBehaviour
{
public int m_ScoreValue = 50;   // score given if the player already has a sword

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only trigger if the player touches the Sword
        if (collision.CompareTag("Player"))
        {
            PlayerAttack playerAttack = collision.GetComponent<PlayerAttack>();

            if (playerAttack != null)
            {
                if (playerAttack.m_HasSword)
                {
                    // Already have one, so give score instead
                    ScoreManager scoreManager = Object.FindFirstObjectByType<ScoreManager>();
                    if (scoreManager != null)
                    {
                        scoreManager.AddScore(m_ScoreValue);
                    }
                }
                else
                {
                    // Give the player the ability to attack
                    playerAttack.PickUpSword();
                }
            }

            // Destroy the Sword when touched so it disappears
            Destroy(gameObject);
        }
    }
}
