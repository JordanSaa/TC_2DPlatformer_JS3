using UnityEngine;

public class JumpPad : MonoBehaviour
{

    public float m_BounceForce = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // reset y
            rb.AddForce(Vector2.up * m_BounceForce, ForceMode2D.Impulse);
           
        }
    }

}