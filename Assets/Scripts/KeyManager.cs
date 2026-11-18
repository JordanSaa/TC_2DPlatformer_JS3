
using TMPro;
using UnityEngine;

public class KeyManager : MonoBehaviour
{
public TextMeshProUGUI m_KeyText;
private int m_Key;

    void Start()
    {
        // Load the keys carried over from the last scene
        m_Key = GameData.m_Keys;
        UpdateKeyUI();
    }

    void Update()
    {

    }

    public void AddKey(int amount)
    {
        m_Key += amount;
        UpdateKeyUI();
    }

    public bool HasKey()
    {
        return m_Key > 0;
    }

    public void UseKey()
    {
        if (m_Key > 0)
        {
            m_Key -= 1;
            UpdateKeyUI();
        }
    }

    // Lets other scripts read the key count
    public int GetKeys()
    {
        return m_Key;
    }

    void UpdateKeyUI()
    {
        m_KeyText.text = " " + m_Key;
    }
}
