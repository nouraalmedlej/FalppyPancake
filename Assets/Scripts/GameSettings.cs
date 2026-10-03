// Static class = values survive when we switch from the MainMenu scene to the Game scene.
// Nothing to attach in the Inspector; other scripts just read GameSettings.xxx
public static class GameSettings
{
    public static string levelName = "Easy";
    public static float pipeSpeed = 4f;    // how fast obstacles scroll left (= how fast the pancake "moves")
    public static float gapAdjust = 1.2f;  // + makes the gap bigger, - makes it smaller
    public static float spawnRate = 3f;    // seconds between obstacles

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
        spawnRate = 1.6f;   // faster pipes need to spawn more often so spacing stays fair
    }
}
