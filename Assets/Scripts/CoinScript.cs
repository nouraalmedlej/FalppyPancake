using UnityEngine;

// Attach to the ButterCoin prefab (Circle Collider 2D with Is Trigger ON).
public class CoinScript : MonoBehaviour
{
    public int value = 1;
    public float deadZone = -15f;
    public float magnetRadius = 6f;     // how close a coin must be for the magnet to pull it
    public float magnetSpeed = 14f;
    public float bobAmount = 0.3f;      // small up/down floating

    private LogicScript logic;
    private Transform player;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (logic != null && !logic.isGameActive) return;

        bool pulled = logic.magnetActive && player != null
                      && Vector2.Distance(transform.position, player.position) < magnetRadius;

        if (pulled)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, magnetSpeed * Time.deltaTime);
        }
        else
        {
            transform.position += Vector3.left * GameSettings.pipeSpeed * Time.deltaTime;
            transform.position += Vector3.up * Mathf.Cos(Time.time * 3f) * bobAmount * Time.deltaTime;
        }

        if (transform.position.x < deadZone)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            logic.AddCoin(value);
            Destroy(gameObject);
        }
    }
}
