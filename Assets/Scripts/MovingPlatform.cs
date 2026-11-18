using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float m_Speed = 2f;
    public Transform[] m_Points;

private int m_PointIndex;

    void Start()
    {
        transform.position = m_Points[0].position;
    }

   void Update()
    {
        if (Vector2.Distance(transform.position, m_Points[m_PointIndex].position) < 0.01f)
        {
            m_PointIndex++;

            if (m_PointIndex == m_Points.Length)
            {
                m_PointIndex = 0;
            }
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            m_Points[m_PointIndex].position,
            m_Speed * Time.deltaTime
        );
    }

     private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
       if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}

