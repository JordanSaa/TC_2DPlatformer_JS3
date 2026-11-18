// Static data that carries over between scenes
public static class GameData
{
public static int m_Score = 0;
public static int m_Keys = 0;
public static bool m_HasSword = false;

    // Clears everything for a new game
    public static void ResetData()
    {
        m_Score = 0;
        m_Keys = 0;
        m_HasSword = false;
    }
}
