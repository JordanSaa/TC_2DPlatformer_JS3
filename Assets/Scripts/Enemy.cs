using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float m_Speed = 2f;
    public Transform[] m_Points;

private int m_PointIndex;
private SpriteRenderer m_SpriteRenderer;

    void Start()
    {
         m_SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Vector2.Distance(transform.position, m_Points[m_PointIndex].position) < 0.25f)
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

        m_SpriteRenderer.flipX = (transform.position.x - m_Points[m_PointIndex].position.x) < 0f;
    }
}

