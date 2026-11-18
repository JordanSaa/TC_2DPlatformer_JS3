using UnityEngine;
using UnityEngine.SceneManagement;

// Saves progress and loads the next level
public class SceneTransition : MonoBehaviour
{
public int m_SceneIndex = 2;   // scene to load

   private void OnTriggerEnter2D(Collider2D other)
  {
        if (other.CompareTag("Player"))
        {
            SaveData(other);
            SceneManager.LoadScene(m_SceneIndex);
        }
    }

    // Copies score, keys and sword into GameData
    void SaveData(Collider2D player)
    {
        // Save score
       ScoreManager scoreManager = Object.FindFirstObjectByType<ScoreManager>();
        if (scoreManager != null)
        {
            GameData.m_Score = scoreManager.GetScore();
        }

        // Save keys
        KeyManager keyManager = Object.FindFirstObjectByType<KeyManager>();
        if (keyManager != null)
        {
            GameData.m_Keys = keyManager.GetKeys();
        }

        // Save whether the player has the sword
        PlayerAttack playerAttack = player.GetComponent<PlayerAttack>();
        if (playerAttack != null)
        {
            GameData.m_HasSword = playerAttack.m_HasSword;
        }
    }
}
