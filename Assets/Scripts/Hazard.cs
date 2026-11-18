using UnityEngine;

public class Hazard : MonoBehaviour
{

public int m_Damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if(playerHealth != null )
            {
                playerHealth.TakeDamage(m_Damage, transform.position);
            }
        }
    }
}