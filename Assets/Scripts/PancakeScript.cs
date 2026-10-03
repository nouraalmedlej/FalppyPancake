using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Attach to the Pancake. Set its Tag to "Player".
// Needs: Rigidbody 2D + Circle Collider 2D on the same object.
public class PancakeScript : MonoBehaviour
{
    [Header("Physics")]
    public Rigidbody2D rb;
    public float flapStrength = 10f;
    public float deadZoneY = 4.5f;     // touching the counter or flying off the top = lose

    [Header("Sprites")]
    public SpriteRenderer sr;          // the Pancake's own Sprite Renderer
    public Sprite normalSprite;        // pancake_normal
    public Sprite flapSprite;          // pancake_flap
    public Sprite hurtSprite;          // pancake_hurt
    public float flapFaceTime = 0.15f; // how long the flap face stays

    private LogicScript logic;
    private bool isAlive = true;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (normalSprite != null) sr.sprite = normalSprite;
    }

    void Update()
    {
        if (!isAlive) return;

        if (FlapPressed())
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.up * flapStrength;
#else
            rb.velocity = Vector2.up * flapStrength;
#endif
            if (flapSprite != null)
            {
                sr.sprite = flapSprite;
                CancelInvoke(nameof(ResetSprite));
                Invoke(nameof(ResetSprite), flapFaceTime);
            }
        }

        if (Mathf.Abs(transform.position.y) > deadZoneY)
        {
            Die();
            logic.FellOffScreen();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive) return;
        Die();
        logic.HitObstacle();
    }

    void Die()
    {
        isAlive = false;
        CancelInvoke(nameof(ResetSprite));
        if (hurtSprite != null) sr.sprite = hurtSprite;
    }

    void ResetSprite()
    {
        if (isAlive && normalSprite != null) sr.sprite = normalSprite;
    }

    bool FlapPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
#endif
    }
}
