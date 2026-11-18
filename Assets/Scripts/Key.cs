using UnityEngine;

public class Key : MonoBehaviour
{
public int m_Value = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only trigger if the player touches the Key
        if (collision.CompareTag("Player"))
        {
            // Find the KeyManager and add points
            KeyManager keyManager = Object.FindFirstObjectByType<KeyManager>();

            if (keyManager != null)
            {
                keyManager.AddKey(1);
            }

            // Destroy the Key when touched so it disappears
            Destroy(gameObject);

        }
    }
}