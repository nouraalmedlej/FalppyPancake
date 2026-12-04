using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Attach to the Pancake. Tag = "Player".
// Needs Rigidbody 2D + Circle Collider 2D (NOT trigger).
// The pans are now TRIGGERS, so the pancake flies through them and loses power instead of dying.
public class PancakeScript : MonoBehaviour
{
    [Header("Physics")]
    public Rigidbody2D rb;
    public float flapStrength = 8f;
    public float groundY = -4.2f;       // the kitchen counter
    public float ceilingY = 4.8f;       // top of the screen

    [Header("Character (from the shop)")]
    public CharacterDatabase database;
    public SpriteRenderer sr;
    public float flapFaceTime = 0.15f;

    [Header("Hits")]
    public float invincibleTime = 1f;   // after a hit, no damage for 1 second (pancake blinks)

    [Header("Power-up visuals (children of the Pancake)")]
    public GameObject shieldBubble;
    public GameObject magnetIcon;

    private Sprite normalSprite, flapSprite, hurtSprite;
    private LogicScript logic;
    private float invincibleTimer = 0f;
    private float faceTimer = 0f;
    private bool stopped = false;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // Use the character chosen in the shop
        CharacterSkin skin = database != null ? database.Get(GameSettings.characterIndex) : null;
        if (skin != null)
        {
            normalSprite = skin.normal;
            flapSprite = skin.flap;
            hurtSprite = skin.hurt;
        }
        else
        {
            normalSprite = flapSprite = hurtSprite = sr.sprite;
        }
        sr.sprite = normalSprite;

        if (shieldBubble != null) shieldBubble.SetActive(false);
        if (magnetIcon != null) magnetIcon.SetActive(false);
    }

    void Update()
    {
        if (!logic.isGameActive)
        {
            if (!stopped) StopPancake();
            return;
        }

        if (FlapPressed())
        {
            SetVelocity(Vector2.up * flapStrength);
            ShowFace(flapSprite, flapFaceTime);
        }

        // Touching the counter = a hit, and the pancake bounces back up
        if (transform.position.y < groundY)
        {
            transform.position = new Vector3(transform.position.x, groundY, 0);
            SetVelocity(Vector2.up * flapStrength);
            TryHit();
        }

        // Can't fly above the screen
        if (transform.position.y > ceilingY)
        {
            transform.position = new Vector3(transform.position.x, ceilingY, 0);
            if (GetVelocity().y > 0) SetVelocity(Vector2.zero);
        }

        // Blink while invincible
        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
            sr.enabled = invincibleTimer <= 0 || Mathf.Repeat(invincibleTimer, 0.2f) > 0.1f;
        }

        // Go back to the normal face
        if (faceTimer > 0)
        {
            faceTimer -= Time.deltaTime;
            if (faceTimer <= 0) sr.sprite = normalSprite;
        }

        if (shieldBubble != null) shieldBubble.SetActive(logic.shieldActive);
        if (magnetIcon != null) magnetIcon.SetActive(logic.magnetActive);
    }

    // Pans have the tag "Obstacle" and their colliders are triggers
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
            TryHit();
    }

    void TryHit()
    {
        if (!logic.isGameActive || invincibleTimer > 0) return;

        invincibleTimer = invincibleTime;

        if (logic.shieldActive)
        {
            logic.ShieldBlocked();          // shield protects: no power lost
        }
        else
        {
            logic.HitObstacle();            // -5% power
            ShowFace(hurtSprite, 0.5f);
        }
    }

    void StopPancake()
    {
        stopped = true;
        rb.simulated = false;               // freeze in place
        sr.enabled = true;
        if (logic.power <= 0) sr.sprite = hurtSprite;
        if (shieldBubble != null) shieldBubble.SetActive(false);
        if (magnetIcon != null) magnetIcon.SetActive(false);
    }

    void ShowFace(Sprite face, float time)
    {
        if (face == null) return;
        sr.sprite = face;
        faceTimer = time;
    }

    void SetVelocity(Vector2 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }

    Vector2 GetVelocity()
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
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
