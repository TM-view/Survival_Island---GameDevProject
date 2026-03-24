using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    Animator animator;
    Rigidbody2D rb;
    SpriteRenderer sr;
    playerInWater playerInWater;


    [Header("Settings")]
    public float movementSpeed;
    public float bonusSpeed = 0f;

    public bool dodgeIsCooldown = false;
    public bool isDodging = false;
    public float dodgeSpeed = 12f;
    public float dodgeDuration = 0.2f;
    public float afterImageInterval = 0.05f;
    public float afterImageLifeTime = 0.3f;
    SpriteRenderer playerSprite;

    //new iput
    private InputSystem_Actions controls;
    private Vector2 moveInput;
    private BoxCollider2D hurtbox;
    
    Vector2 Dir;
    public AudioClip deadSound;
    public AudioClip dodgeSound;
    public AudioClip[] biomeSound;
    public AudioClip biomeEveningSound;
    Generate generate;
    bool isRunning;
    int direction; // 0 = Down, 1 = Side, 2 = Up
    float timer = 0;

    public void SetBaseSpeed(float baseSpeed)
    {
        movementSpeed = baseSpeed;
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerInWater = GameObject.FindWithTag("GridCanvas").GetComponent<playerInWater>();
        playerSprite = GetComponent<SpriteRenderer>();
        hurtbox = transform.Find("PlayerHurtBox").GetComponent<BoxCollider2D>();
        generate = GameObject.FindGameObjectWithTag("Generate").GetComponent<Generate>();
    }
    
    private void OnEnable()
    {
        if (controls == null)
        {
            controls = new InputSystem_Actions();
        }
        controls.Enable();
    }
    private void OnDisable()
    {
        if (controls != null)
        {
            controls.Disable();
        }
    }
    void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();

        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer = 0f;
            if (ScenePortalManager.Instance.CanPlayMusicDungeon())
            {
                AudioManager.Instance.SetMusicVolume(0.2f);
                AudioManager.Instance.PlayMusic(biomeSound[biomeSound.Length - 1]);
            }
            else if (ScenePortalManager.Instance.CanPlayMusicInOverWorld())
            {
                AudioManager.Instance.SetMusicVolume(1f);
                int biome = generate.GetBiomeType(gameObject.transform.position);
                if (biome < 2 && ScenePortalManager.Instance.IsNight()) AudioManager.Instance.PlayMusic(biomeEveningSound);
                else AudioManager.Instance.PlayMusic(biomeSound[biome]);
            }
        }

        if (controls.Player.Dodge.WasPressedThisFrame() && !dodgeIsCooldown && moveInput != Vector2.zero)
            StartCoroutine(Dodge());

        UpdateFacingWithMouse();
        UpdateAnimation();
    }

    void UpdateFacingWithMouse()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorld.z = 0;

        Vector2 dir = mouseWorld - transform.position;
        Dir = dir;

        sr.flipX = dir.x < 0;

        float absX = Mathf.Abs(dir.x);
        float absY = Mathf.Abs(dir.y);

        if (absY > absX) // ให้บนล่าง priority
        {
            if (dir.y > 0)
                SetDirection(2); // up
            else
                SetDirection(0); // down
        }
        else
        {
            SetDirection(1); // side
        }
    }

    public Vector2 GetDir()
    {
        return Dir;
    }

    void FixedUpdate()
    {
        float inWater = playerInWater.inWater ? 2 : 0;

        float finalSpeed;

        if (isDodging)
            finalSpeed = dodgeSpeed;
        else
            finalSpeed = movementSpeed - inWater + bonusSpeed;
        
        finalSpeed = Mathf.Max(finalSpeed, 0.5f);

        rb.linearVelocity = moveInput.normalized * finalSpeed;
    }

    public void PlayDead()
    {
        AudioManager.Instance.PlaySFX(deadSound);
    }

    IEnumerator Dodge()
    {
        dodgeIsCooldown = true;
        isDodging = true;
        hurtbox.enabled = false;

        float timer = 0f;

        AudioManager.Instance.PlaySFX(dodgeSound);

        while (timer < dodgeDuration)
        {
            SpawnAfterImage();

            timer += afterImageInterval;
            yield return new WaitForSeconds(afterImageInterval);
        }

        isDodging = false;
        hurtbox.enabled = true;

        yield return new WaitForSeconds(1f);
        dodgeIsCooldown = false;
    }

    void SpawnAfterImage()
    {
        GameObject obj = new GameObject("AfterImage");

        obj.transform.position = playerSprite.transform.position;
        obj.transform.localScale = playerSprite.transform.localScale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();

        sr.sprite = playerSprite.sprite;
        sr.flipX = playerSprite.flipX;

        sr.sortingLayerName = playerSprite.sortingLayerName;
        sr.sortingOrder = playerSprite.sortingOrder;

        sr.color = new Color(1f,1f,1f,0.8f);

        StartCoroutine(FadeAndDestroy(sr));
    }

    IEnumerator FadeAndDestroy(SpriteRenderer sr)
    {
        float timer = 0f;
        Color startColor = sr.color;

        while (timer < afterImageLifeTime)
        {
            float t = timer / afterImageLifeTime;

            sr.color = new Color(
                startColor.r,
                startColor.g,
                startColor.b,
                Mathf.Lerp(startColor.a, 0, t)
            );

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(sr.gameObject);
    }
    
    void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.z = (pos.y - 0.4f) / 1000f;
        transform.position = pos;
    }

    void UpdateAnimation()
    {
        bool runningNow = moveInput != Vector2.zero;

        if (runningNow != isRunning)
        {
            isRunning = runningNow;
            animator.SetBool("isRunning", isRunning);
        }
    }

    void SetDirection(int newDirection)
    {
        if (direction == newDirection) return;

        direction = newDirection;
        animator.SetInteger("Direction", direction);
    }

    
    public void UpdateBonusSpeed(float newBonus)
    {
        bonusSpeed = newBonus;
        Debug.Log($"<color=orange>[Movement]</color> Speed Updated: Base({movementSpeed}) + Bonus({bonusSpeed}) = {movementSpeed + bonusSpeed}");
    }
}
