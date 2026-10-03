using UnityEngine;

// Attach to the invisible trigger in the gap (Box Collider 2D with Is Trigger ON).
// Optional: put a Butter sprite as a child of the obstacle, centered in the gap,
// and drag it into the "butter" slot so it disappears when collected.
public class PipeMiddleScript : MonoBehaviour
{
    public GameObject butter;
    private LogicScript logic;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            logic.AddScore(1);
            if (butter != null) butter.SetActive(false);
        }
    }
}
