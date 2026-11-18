using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
public TextMeshProUGUI m_ScoreText;
private int m_Score;

    void Start()
    {
        // Load the score carried over from the last scene
        m_Score = GameData.m_Score;
        UpdateScoreUI();
    }

    void Update()
    {

    }

    public void AddScore(int amount)
    {
        m_Score += amount;
        UpdateScoreUI();
    }

    // Lets other scripts read the score
    public int GetScore()
    {
        return m_Score;
    }

    void UpdateScoreUI()
    {
        m_ScoreText.text = " " + m_Score;
    }
}