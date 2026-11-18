
using UnityEngine;

public class ChestInteraction : MonoBehaviour
{
public KeyManager m_KeyManager;
public MathsQuizManager m_MathsQuizManager;

private bool m_PlayerNearby = false;
private bool m_ChestCompleted = false;

    void Update()
    {
        if (m_PlayerNearby &&
           !m_ChestCompleted &&
           Input.GetKeyDown(KeyCode.E))
        {
           if (m_MathsQuizManager.IsQuizOpen())
                return;

            if (m_KeyManager.HasKey())
            {
                m_MathsQuizManager.OpenQuiz(this);
            }
           else
            {
                Debug.Log("You need a key!");
            }
        }
    }

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            m_PlayerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            m_PlayerNearby = false;
        }
    }

    public void CompleteChest()
    {
        if (m_ChestCompleted)
            return;

        m_ChestCompleted = true;
        m_KeyManager.UseKey();

        Debug.Log("Chest unlocked!");
    }
}
