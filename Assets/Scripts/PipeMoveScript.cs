using UnityEngine;

// Attach to the ROOT of the PanObstacle prefab.
// Drag the "Top Pan" and "Bottom Pan" children into the slots.
public class PipeMoveScript : MonoBehaviour
{
    public Transform topPipe;
    public Transform bottomPipe;
    public float deadZone = -15f;      // destroyed after leaving the left side
    private LogicScript logic;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();

        // Bigger gap on Easy, smaller gap on Hard
        topPipe.localPosition += Vector3.up * GameSettings.gapAdjust;
        bottomPipe.localPosition -= Vector3.up * GameSettings.gapAdjust;
    }

    void Update()
    {
        if (logic != null && !logic.isGameActive) return;   // freeze when the game ends

        transform.position += Vector3.left * GameSettings.pipeSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
            Destroy(gameObject);
    }
}
