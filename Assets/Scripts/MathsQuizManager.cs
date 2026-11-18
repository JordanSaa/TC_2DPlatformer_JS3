
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MathsQuizManager : MonoBehaviour
{
[Header("Quiz UI")]
public GameObject m_QuizPanel;
public TextMeshProUGUI m_QuestionText;
public Button[] m_AnswerButtons;
public TextMeshProUGUI[] m_AnswerTexts;

[Header("Managers")]
public PlayerHealth m_PlayerHealth;
public ScoreManager m_ScoreManager;

[Header("Rewards")]
public int m_CorrectScore = 100;
public int m_WrongDamage = 10;

private int m_CorrectAnswer;
private string m_PreviousQuestion = "";
private ChestInteraction m_Chest;
private bool m_QuizOpen = false;

    public bool IsQuizOpen()
    {
        return m_QuizOpen;
    }

    void Start()
    {
        m_QuizPanel.SetActive(false);
    }

    public void OpenQuiz(ChestInteraction chest)
    {
        if (m_QuizOpen)
            return;

        m_Chest = chest;
        m_QuizOpen = true;
        m_QuizPanel.SetActive(true);

        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        int number1;
        int number2;
        int operation;
        string symbol;
        string question;

        do
        {
            number1 = Random.Range(1, 13);
            number2 = Random.Range(1, 13);
            operation = Random.Range(0, 3);

            if (operation == 0)
            {
                symbol = "+";
                m_CorrectAnswer = number1 + number2;
            }
            else if (operation == 1)
            {
                symbol = "-";

                if (number2 > number1)
                {
                    int temp = number1;
                    number1 = number2;
                    number2 = temp;
                }

                m_CorrectAnswer = number1 - number2;
            }
            else
            {
                symbol = "x";
                m_CorrectAnswer = number1 * number2;
            }

            question = number1 + " " + symbol +
                       " " + number2 + " = ?";
        }
        while (question == m_PreviousQuestion);

        m_PreviousQuestion = question;
        m_QuestionText.text = question;

        List<int> answers = new List<int>();
        answers.Add(m_CorrectAnswer);

        while (answers.Count < 3)
        {
            int wrongAnswer = m_CorrectAnswer +
                              Random.Range(-10, 11);

            if (wrongAnswer >= 0 &&
                !answers.Contains(wrongAnswer))
            {
                answers.Add(wrongAnswer);
            }
        }

        // Shuffle the answers
        for (int i = 0; i < answers.Count; i++)
        {
            int randomIndex = Random.Range(i, answers.Count);

            int temp = answers[i];
            answers[i] = answers[randomIndex];
            answers[randomIndex] = temp;
        }

        // Display answers on the buttons
        for (int i = 0; i < 3; i++)
        {
            int selectedAnswer = answers[i];

            m_AnswerTexts[i].text = selectedAnswer.ToString();

            m_AnswerButtons[i].onClick.RemoveAllListeners();

            m_AnswerButtons[i].onClick.AddListener(
                () => CheckAnswer(selectedAnswer));
        }
    }

    public void CheckAnswer(int selectedAnswer)
    {
        if (!m_QuizOpen)
            return;

        if (selectedAnswer == m_CorrectAnswer)
        {
            m_ScoreManager.AddScore(m_CorrectScore);

            m_Chest.CompleteChest();

            CloseQuiz();

            Debug.Log("Correct Answer!");
        }
        else
        {
            m_PlayerHealth.TakeDamage(m_WrongDamage);

            Debug.Log("Wrong Answer!");

            if (m_PlayerHealth.m_CurrentHealth <= 0)
            {
                CloseQuiz();
                return;
            }

            GenerateQuestion();
        }
    }

    void CloseQuiz()
    {
        m_QuizOpen = false;
        m_QuizPanel.SetActive(false);
        m_Chest = null;
    }
}
