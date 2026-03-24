using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ItemHolder : MonoBehaviour
{
    [Header("References")]
    private PlayerMovement playerMovement;
    private SpriteRenderer itemSprite;
    public ItemObject currentItemHold;
    public InventoryData playerInventory;
    public ItemObject Arrow;
    public PlayerStatsHandler playerStatsHandler;

    [Header("Item")]
    private ItemObject currentlyHeldItem;
    private bool isAnimating = false;

    public ItemObject[] canPlaceItem;

    [Header("4 Direction Positions")]
    public Vector3 holdUp;
    public Vector3 holdDown;
    public Vector3 holdLeft;
    public Vector3 holdRight;

    [Header("360 Aim")]
    public float aimDistance = 0.35f;

    [Header("Hitbox")]
    public TestAttack Hitbox;
    // Event แจ้งตอน item effect ควรทำงาน
    public System.Action OnItemUsedDataEffect;

    [SerializeField] GameObject fireballPrefab;
    [SerializeField] GameObject arrowPrefab;
    Light2D lightInHand;
    public AudioClip slashSound;
    public AudioClip shootSound;
    public AudioClip castSound;
    public AudioClip eatSound;
    void Awake()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        itemSprite = GetComponentInChildren<SpriteRenderer>();
        Hitbox.GetComponent<Collider2D>().enabled = false;
        lightInHand = GetComponent<Light2D>();

    }

    // อ่าน item ในมือ
    public ItemObject GetCurrentItem() => currentlyHeldItem;

    public void RefreshHoldingItem(ItemObject newItem)
    {
        if (canPlaceItem.Contains(newItem)) return;
        if (isAnimating) return;

        currentlyHeldItem = newItem;

        if (newItem == null)
        {
            itemSprite.sprite = null;
            return;
        }



        // เลือก sprite ที่จะใช้
        Sprite spriteToUse = newItem.itemSprite;

        currentItemHold = newItem;

        if (newItem.useAction != null && newItem.actionSprite != null)
            spriteToUse = newItem.actionSprite;

        itemSprite.sprite = spriteToUse;
    }

    void Update()
    {
        if (isAnimating) return;

        Vector2 dir = playerMovement.GetDir();

        if (currentlyHeldItem != null) lightInHand.enabled = currentlyHeldItem.name == "torch";
        else lightInHand.enabled = false;

        if (currentlyHeldItem != null &&
            currentlyHeldItem.useAction != null &&
            currentlyHeldItem.useAction.aim360)
        {
            Update360Direction(dir);
        }
        else
        {
            UpdateDirection(dir);
        }
    }

    // ---------------------------
    // 4 Direction System
    // ---------------------------

    void UpdateDirection(Vector2 dir)
    {
        transform.localRotation = Quaternion.identity;

        // reset scale จาก 360 system
        Vector3 scale = itemSprite.transform.localScale;
        scale.y = Mathf.Abs(scale.y);
        itemSprite.transform.localScale = scale;

        float absX = Mathf.Abs(dir.x);
        float absY = Mathf.Abs(dir.y);

        if (absY > absX)
        {
            if (dir.y > 0)
            {
                transform.localPosition = holdUp;
            }
            else
            {
                transform.localPosition = holdDown;
            }
        }
        else
        {
            if (dir.x > 0)
            {
                transform.localPosition = holdRight;
            }
            else
            {
                transform.localPosition = holdLeft;
            }

            itemSprite.flipX = dir.x < 0;
        }
    }

    // ---------------------------
    // 360 Aim System
    // ---------------------------

    void Update360Direction(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.localRotation = Quaternion.Euler(0, 0, angle);

        transform.localPosition = dir.normalized * aimDistance;
        itemSprite.flipX = false;
        Vector3 scale = itemSprite.transform.localScale;

        scale.y = dir.x < 0 ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);

        itemSprite.transform.localScale = scale;
    }

    // ---------------------------
    // Use Item
    // ---------------------------

    public void UseItem(Vector3 targetPos)
    {
        if (isAnimating || currentlyHeldItem == null || currentlyHeldItem.useAction == null)
            return;

        currentlyHeldItem.useAction.Execute(this, targetPos);
    }

    // ---------------------------
    // Animation Starter
    // ---------------------------

    public void PlaySwingAnimation() => StartCoroutine(SwingRoutine());
    public void PlayStabAnimation() => StartCoroutine(StabRoutine());
    public void PlayEatAnimation() => StartCoroutine(EatRoutine());
    public void PlayCastAnimation() => StartCoroutine(CastRoutine());
    public void PlayShootAnimation() => StartCoroutine(ShootRoutine());

    // ---------------------------
    // Swing
    // ---------------------------

    private IEnumerator ShootRoutine()
    {
        if (playerInventory.HasItem(Arrow))
        {
            isAnimating = true;

            WeaponSO weapon = currentlyHeldItem as WeaponSO;

            float damage = 0f;

            if (weapon != null)
                damage = weapon.weaponPower;

            // ยิงทันที
            ShootArrow(damage);

            OnItemUsedDataEffect?.Invoke();

            InventoryManager.Instance.RemoveItem(Arrow, 1);
            AudioManager.Instance.PlaySFX(shootSound);
            yield return new WaitForSeconds(0.15f);

            FinishAnimation();
        }
    }
    private IEnumerator CastRoutine()
    {
        if (playerStatsHandler.currentMana >= 10f )
        {
            isAnimating = true;

            WeaponSO weapon = currentlyHeldItem as WeaponSO;

            float damage = 0f;

            if (weapon != null)
                damage = weapon.weaponPower;

            float baseAngle = transform.localEulerAngles.z;

            bool isLeft = itemSprite.transform.localScale.y < 0;

            float startOffset = isLeft ? -20f : 20f;
            float endOffset = isLeft ? 110f : -110f;

            // ง้าง
            transform.localRotation = Quaternion.Euler(0, 0, baseAngle + startOffset);
            yield return new WaitForSeconds(0.05f);
            AudioManager.Instance.PlaySFX(castSound);
            // ฟาด
            transform.localRotation = Quaternion.Euler(0, 0, baseAngle + endOffset);

            // ยิง fireball
            ShootFireball(damage);

            OnItemUsedDataEffect?.Invoke();
            
            playerStatsHandler.ManaUpdate(-10f);

            yield return new WaitForSeconds(0.5f);

            FinishAnimation();
        }
    }

    private IEnumerator SwingRoutine()
    {
        isAnimating = true;

        WeaponSO weapon = currentlyHeldItem as WeaponSO;

        if (weapon != null)
        {
            Hitbox.SetupAttack(
                weapon.weaponPower,
                weapon.pickaxePower, 
                weapon.axePower,
                weapon.knockback,
                0.5f,
                HitType.melee,
                gameObject
            );
        }

        float baseAngle = transform.localEulerAngles.z;

        bool isLeft = itemSprite.transform.localScale.y < 0;

        float startOffset = isLeft ? -20f : 20f;
        float endOffset = isLeft ? 110f : -110f;

        // ง้าง
        transform.localRotation = Quaternion.Euler(0, 0, baseAngle + startOffset);
        yield return new WaitForSeconds(0.05f);

        // เปิด hitbox ตอนเริ่มฟาด
        Hitbox.GetComponent<Collider2D>().enabled = true;
        
        if (weapon.weaponType == WeaponType.Axe || weapon.weaponType == WeaponType.Pickaxe)
        {
            // Vector2 center = Hitbox.transform.position;
            // Vector2 size = new Vector2(2f, 2f);

            // Collider2D hit = Physics2D.OverlapBox(center, size, 0f);
            // Debug.Log(hit != null && !hit.CompareTag("Player"));
        }
        else AudioManager.Instance.PlaySFX(slashSound);

        // ฟาด
        transform.localRotation = Quaternion.Euler(0, 0, baseAngle + endOffset);

        OnItemUsedDataEffect?.Invoke();

        yield return new WaitForSeconds(0.1f);

        // ปิด hitbox
        Hitbox.GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(0.05f);

        FinishAnimation();
    }

    // ---------------------------
    // Stab
    // ---------------------------

    private IEnumerator StabRoutine()
    {
        isAnimating = true;

        Vector3 startPos = transform.localPosition;

        transform.localPosition += new Vector3(-0.05f, 0, 0);
        yield return new WaitForSeconds(0.08f);

        transform.localPosition += new Vector3(0.6f, 0, 0);

        OnItemUsedDataEffect?.Invoke();

        yield return new WaitForSeconds(0.1f);

        transform.localPosition = startPos;

        FinishAnimation();
    }

    // ---------------------------
    // Eat
    // ---------------------------

    private IEnumerator EatRoutine()
    {
        isAnimating = true;

        Vector3 originalPos = transform.localPosition;
        AudioManager.Instance.PlaySFX(eatSound);
        for (int i = 0; i < 3; i++)
        {
            transform.localPosition = originalPos + new Vector3(-0.1f, 0.1f, 0);
            transform.localScale = new Vector3(1.1f, 0.9f, 1f);

            yield return new WaitForSeconds(0.1f);

            transform.localScale = new Vector3(0.9f, 1.1f, 1f);

            yield return new WaitForSeconds(0.1f);
        }

        OnItemUsedDataEffect?.Invoke();

        transform.localPosition = originalPos;
        transform.localScale = Vector3.one;

        FinishAnimation();
    }

    // ---------------------------
    // Finish Animation
    // ---------------------------

    private void FinishAnimation()
    {
        isAnimating = false;
        InventoryManager.Instance.UpdateItemInHand();
    }

    void ShootFireball(float damage)
    {
        Vector2 dir = playerMovement.GetDir();

        if (dir == Vector2.zero)
            dir = transform.right;

        GameObject fireball = Instantiate(
            fireballPrefab,
            transform.position,
            Quaternion.identity
        );

        WormProjectile proj = fireball.GetComponent<WormProjectile>();

        proj.Initialize(dir, damage, gameObject);

        // ⭐ ignore collision กับตัวคนยิง
        Collider2D projCol = fireball.GetComponent<Collider2D>();
        Collider2D[] attackerCols = transform.root.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in attackerCols)
        {
            Physics2D.IgnoreCollision(projCol, col);
        }
    }

    void ShootArrow(float damage)
    {
        Vector2 dir = playerMovement.GetDir();

        if (dir == Vector2.zero)
            dir = transform.right;

        GameObject arrow = Instantiate(
            arrowPrefab,
            transform.position,
            Quaternion.identity
        );

        WormProjectile proj = arrow.GetComponent<WormProjectile>();

        proj.Initialize(dir, damage, gameObject);

        // ⭐ ignore collision กับตัวคนยิง
        Collider2D projCol = arrow.GetComponent<Collider2D>();
        Collider2D[] attackerCols = transform.root.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in attackerCols)
        {
            Physics2D.IgnoreCollision(projCol, col);
        }
    }
}