using UnityEngine;

// Attach to the ROOT of the PanObstacle prefab.
public class PipeMoveScript : MonoBehaviour
{
    public Transform topPipe;
    public Transform bottomPipe;
    public float deadZone = -15f;
    private LogicScript logic;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
        topPipe.localPosition += Vector3.up * GameSettings.gapAdjust;
        bottomPipe.localPosition -= Vector3.up * GameSettings.gapAdjust;
    }

    void Update()
    {
        if (logic != null && !logic.isGameActive) return;

        transform.position += Vector3.left * GameSettings.pipeSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
            Destroy(gameObject);
    }
}
