using UnityEngine;

public static class HighScore
{
    private const string PLAYER_PREFS_HIGH_SCORE = "HighScoreRecipes";

    public static int Get()
    {
        return PlayerPrefs.GetInt(PLAYER_PREFS_HIGH_SCORE, 0);
    }

    // Trả về true nếu đây là kỷ lục mới
    public static bool TrySet(int recipesDelivered)
    {
        if (recipesDelivered > Get())
        {
            PlayerPrefs.SetInt(PLAYER_PREFS_HIGH_SCORE, recipesDelivered);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }
}