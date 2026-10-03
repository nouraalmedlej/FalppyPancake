using UnityEngine;

// Attach to the "Spawner" object (Position X = 12, just off the right edge).
public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;            // the PanObstacle prefab
    public float heightOffset = 2.5f;  // how far up/down the gap can move
    private float timer = 0f;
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
        if (timer >= GameSettings.spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    void SpawnPipe()
    {
        float lowest = transform.position.y - heightOffset;
        float highest = transform.position.y + heightOffset;
        Vector3 pos = new Vector3(transform.position.x, Random.Range(lowest, highest), 0);
        Instantiate(pipe, pos, transform.rotation);
    }
}
