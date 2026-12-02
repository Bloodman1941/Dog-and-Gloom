using System;
using System.Collections;
using UnityEngine;

public class WeaponSwing : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public GameObject slashUp;
    public GameObject slashUpRight;
    public GameObject slashRight;
    public GameObject slashDownRight;
    public GameObject slashDown;
    public GameObject slashDownLeft;
    public GameObject slashLeft;
    public GameObject slashUpLeft;

    public Transform slashSpawnPoint;

    private bool isSwinging = false;
    private bool mouseDown = false;
    public bool startSpecial = false;
    private float mouseTimer = 0f;
    public bool enableTrail = false;

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float rotationIntensity = 90f;
    [SerializeField] private float pushSword = 0.5f;

    [SerializeField] private float stepDistance = 18f;
    [SerializeField] private float swingAngle = 180f;
    [SerializeField] private float swingDuration = 0.15f;
    [SerializeField] private Vector3 posOffset = new Vector3(0, 0f, 0);
    [SerializeField] private double offsetAngle = 100;
    [SerializeField] private float setAngleOffset = 180f;
    [SerializeField] private float swordGravityStart = 0.1f;
    [SerializeField] private float swordGravitySpeed = 0.1f;

    [Header("Hit Detection")]
    [SerializeField] private float hitRadius = 0.85f;
    [SerializeField] private LayerMask enemyLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.simulated = true;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (playerTransform == null && transform.parent != null)
        {
            playerTransform = transform.parent;
        }

        // Link with PlayerController automatically
        if (playerTransform != null)
        {
            PlayerController playerCtrl = playerTransform.GetComponent<PlayerController>();
            if (playerCtrl != null && playerCtrl.weapon == null)
            {
                playerCtrl.weapon = this;
            }
        }
    }

    private float PointToMouse()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        return angle;
    }

    public (double, double) CalculatePosition(float mouseX, float mouseY, float playerX, float playerY)
    {
        float dx = mouseX - playerX;
        float dy = mouseY - playerY;
        double angle_radians = Math.Atan2(dy, dx);
        double offset_angle_radians = angle_radians + offsetAngle * (Math.PI - 2.0);

        double targetX = playerX + (pushSword * Math.Cos(offset_angle_radians));
        double targetY = playerY + (pushSword * Math.Sin(offset_angle_radians));
        return (targetX, targetY);
    }

    private void SwapLayers(float weaponY, float playerY)
    {
        if (spriteRenderer == null) return;
        spriteRenderer.sortingOrder = weaponY > playerY ? -1 : 2;
    }

    private void GoToPlayer()
    {
        if (playerTransform == null) return;
        if (mainCamera == null) mainCamera = Camera.main;

        Vector3 mouseVector = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        float playerX = playerTransform.position.x;
        float playerY = playerTransform.position.y;

        PointToMouse();
        transform.Rotate(0, 0, rotationIntensity);

        var (targetX, targetY) = CalculatePosition(mouseVector.x, mouseVector.y, playerX, playerY);
        SwapLayers((float)targetY, playerY);
        transform.position = new Vector2((float)targetX, (float)targetY);

        transform.Rotate(0, 0, rotationIntensity);
        transform.Rotate(0, 0, (rotationIntensity * 2));
    }

    GameObject ChooseDirection()
    {
        if (playerTransform == null) return slashDownRight;

        float weaponX = transform.position.x - playerTransform.position.x;
        float weaponY = transform.position.y - playerTransform.position.y;

        bool xOverLow = -0.3f > weaponX;
        bool xOverMed = 0.0f > weaponX;
        bool xOverHigh = 0.3f > weaponX;
        bool yOverLow = -0.3f > weaponY;
        bool yOverMed = 0.0f > weaponY;
        bool yOverHigh = 0.3f > weaponY;

        if (xOverLow && yOverMed) return slashUp;
        if (xOverLow && !yOverMed) return slashUpRight;
        if (xOverMed && !yOverHigh) return slashRight;
        if (!xOverMed && !yOverMed) return slashDownRight;
        if (!xOverHigh && !yOverMed) return slashDown;
        if (!xOverHigh && yOverMed) return slashDownLeft;
        if (xOverHigh && yOverLow) return slashLeft;
        if (xOverMed && yOverMed) return slashUpLeft;

        return slashDownRight;
    }

    void PlaySlashAnimation()
    {
        GameObject prefabToSpawn = ChooseDirection();
        if (prefabToSpawn != null && slashSpawnPoint != null)
        {
            Instantiate(prefabToSpawn, slashSpawnPoint.position, Quaternion.identity);
        }
    }

    void Update()
    {
        GoToPlayer();

        if (Input.GetMouseButtonDown(0) && !isSwinging && !mouseDown)
        {
            mouseDown = true;
            mouseTimer = 0f;
        }

        if (Input.GetMouseButton(0) && mouseDown)
        {
            mouseTimer += Time.deltaTime;
            if (mouseTimer > 0.2f)
            {
                startSpecial = true;
            }
            if (mouseTimer > 1)
            {
                StartCoroutine(SpecialAttack());
                mouseTimer = 0f;
                mouseDown = false;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (mouseDown)
            {
                StartCoroutine(NormalAttack());
            }
        }

        if (!Input.GetMouseButton(0))
        {
            mouseDown = false;
            startSpecial = false;
        }
    }

    private IEnumerator NormalAttack()
    {
        //UnityEngine.Debug.Log("Normal Attack!");
        isSwinging = true;
        enableTrail = true;
        PlaySlashAnimation();

        float elapsed = 0f;
        float startAngleOffset = swingAngle / 2f;
        float endAngleOffset = -swingAngle / 2f;
        float baseScratchOffset = setAngleOffset;
        float swordGravity = swordGravityStart;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / swingDuration;
            swordGravity += swordGravitySpeed;

            Vector3 basePosition = playerTransform.position + posOffset;
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mouseWorldPos - basePosition;
            float mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float currentSwingOffset = Mathf.Lerp(startAngleOffset, endAngleOffset, progress);
            float currentTotalAngle = mouseAngle + baseScratchOffset + currentSwingOffset + swordGravity;

            transform.rotation = Quaternion.Euler(0, 0, currentTotalAngle);
            transform.position = basePosition + (transform.right * stepDistance);

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / swingDuration;
            swordGravity += swordGravitySpeed * -1;

            Vector3 basePosition = playerTransform.position + posOffset;
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mouseWorldPos - basePosition;
            float mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float currentSwingOffset = Mathf.Lerp(endAngleOffset, startAngleOffset, progress);
            float currentTotalAngle = mouseAngle + baseScratchOffset + currentSwingOffset + swordGravity;

            transform.rotation = Quaternion.Euler(0, 0, currentTotalAngle);
            transform.position = basePosition + (transform.right * stepDistance);

            yield return null;
        }

        enableTrail = false;
        isSwinging = false;
    }

    private IEnumerator SpecialAttack()
    {
        isSwinging = true;
        enableTrail = true;
        PlaySlashAnimation();

        float elapsed = 0f;
        float startAngleOffset = (swingAngle * 3) / 2f;
        float endAngleOffset = (-swingAngle * 3) / 2f;
        float baseScratchOffset = setAngleOffset;
        float swordGravity = swordGravityStart;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / swingDuration;
            swordGravity += swordGravitySpeed * 2;

            Vector3 basePosition = playerTransform.position + posOffset;
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mouseWorldPos - basePosition;
            float mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float currentSwingOffset = Mathf.Lerp(startAngleOffset, endAngleOffset, progress);
            float currentTotalAngle = mouseAngle + baseScratchOffset + currentSwingOffset + swordGravity;

            transform.rotation = Quaternion.Euler(0, 0, currentTotalAngle);
            transform.position = basePosition + (transform.right * stepDistance);

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / swingDuration;
            swordGravity += swordGravitySpeed * -1;

            Vector3 basePosition = playerTransform.position + posOffset;
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mouseWorldPos - basePosition;
            float mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float currentSwingOffset = Mathf.Lerp(endAngleOffset, startAngleOffset, progress);
            float currentTotalAngle = mouseAngle + baseScratchOffset + currentSwingOffset + swordGravity;

            transform.rotation = Quaternion.Euler(0, 0, currentTotalAngle);
            transform.position = basePosition + (transform.right * stepDistance);

            yield return null;
        }

        enableTrail = false;
        isSwinging = false;
        startSpecial = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();
            if (enemy != null)
            {
                int damage = startSpecial ? 25 : 5;
                enemy.TakeDamage(damage, transform.position);
            }
        }
    }

    private void CheckSwordHits()
    {
        if (!isSwinging) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            EnemyController enemy = hit.GetComponent<EnemyController>();
            if (enemy == null)
            {
                enemy = hit.GetComponentInParent<EnemyController>();
            }

            if (enemy != null && hit.CompareTag("Enemy"))
            {
                enemy.TakeDamage(999, transform.position);
            }
        }
    }
}
