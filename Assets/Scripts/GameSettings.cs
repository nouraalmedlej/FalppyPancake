using UnityEngine;

// Static class = values survive when we switch from the MainMenu scene to the Game scene.
public static class GameSettings
{
    // ---------- Level ----------
    public static string levelName = "Easy";
    public static float pipeSpeed = 4f;    // how fast pans and coins scroll left
    public static float gapAdjust = 1.2f;  // + bigger gap, - smaller gap
    public static float spawnRate = 3f;    // seconds between pans

    public static void SetEasy()
    {
        levelName = "Easy";
        pipeSpeed = 4f;
        gapAdjust = 1.2f;
        spawnRate = 3f;
    }

    public static void SetHard()
    {
        levelName = "Hard";
        pipeSpeed = 8f;
        gapAdjust = -0.6f;
        spawnRate = 1.6f;
    }

    // ---------- Shop (selected character) ----------
    public static int characterIndex = 0;

    public static void SetCharacter(int index)
    {
        characterIndex = index;
        PlayerPrefs.SetInt("Character", index);   // remembered even after closing the game
        PlayerPrefs.Save();
    }

    public static void LoadCharacter()
    {
        characterIndex = PlayerPrefs.GetInt("Character", 0);
    }
}
