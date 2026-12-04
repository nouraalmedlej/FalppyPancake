using UnityEngine;

// Attach to the invisible "Middle" trigger in the gap. Counts passed pans.
public class PipeMiddleScript : MonoBehaviour
{
    private LogicScript logic;
    private bool counted = false;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!counted && other.CompareTag("Player"))
        {
            counted = true;     // count each pan only once
            logic.AddPipe();
        }
    }
}
