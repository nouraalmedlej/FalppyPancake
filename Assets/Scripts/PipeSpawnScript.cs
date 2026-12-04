using UnityEngine;

// Attach to the "Spawner" (Position X = 12, Y = 0).
// Spawns pans, and halfway between two pans it spawns a random group of coins.
public class PipeSpawnScript : MonoBehaviour
{
    [Header("Pans")]
    public GameObject pipe;                 // PanObstacle prefab
    public float heightOffset = 2.5f;

    [Header("Coins")]
    public GameObject coin;                 // ButterCoin prefab
    public int minCoins = 1;
    public int maxCoins = 3;
    public float coinSpacing = 1f;
    public float coinHeightRange = 3.2f;    // coins appear between -3.2 and +3.2

    private float timer = 0f;
    private bool coinsSpawned = false;
    private LogicScript logic;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
        SpawnPipe();
    }

    void Update()
    {
        if (!logic.isGameActive) return;

        timer += Time.deltaTime;

        // Halfway between two pans -> coins
        if (!coinsSpawned && timer >= GameSettings.spawnRate / 2f)
        {
            SpawnCoins();
            coinsSpawned = true;
        }

        if (timer >= GameSettings.spawnRate)
        {
            SpawnPipe();
            timer = 0f;
            coinsSpawned = false;
        }
    }

    void SpawnPipe()
    {
        float y = Random.Range(transform.position.y - heightOffset, transform.position.y + heightOffset);
        Instantiate(pipe, new Vector3(transform.position.x, y, 0), transform.rotation);
    }

    void SpawnCoins()
    {
        if (coin == null) return;

        int count = Random.Range(minCoins, maxCoins + 1);
        float centerY = Random.Range(-coinHeightRange, coinHeightRange);
        int pattern = Random.Range(0, 3);   // 0 = line, 1 = column, 2 = diagonal

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) / 2f) * coinSpacing;
            float x = transform.position.x;
            float y = centerY;

            if (pattern == 0) x += offset;                       // horizontal line
            else if (pattern == 1) y += offset;                  // vertical column
            else { x += offset; y += offset * 0.8f; }           // diagonal

            y = Mathf.Clamp(y, -coinHeightRange, coinHeightRange);
            Instantiate(coin, new Vector3(x, y, 0), Quaternion.identity);
        }
    }
}
