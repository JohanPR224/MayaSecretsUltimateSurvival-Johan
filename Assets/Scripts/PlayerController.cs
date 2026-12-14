using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Visual / Animación")]
    [SerializeField] private Animator anim;
    [SerializeField] private Transform visualTransform;
    [SerializeField] private string isWalkingParam = "IsWalking";
    [SerializeField] private bool invertFlipX = false;

    [Header("Disparo / Lanzas")]
    [SerializeField] private GameObject lanzaPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.4f;
    private float nextFireTime = 0f;

    [Header("Estadísticas de Salud")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private UnityEngine.UI.Image hpFillImage;

    [Header("Efectos Visuales de Daño")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    [Header("Sacudida de Pantalla")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.45f;

    private bool isDead = false;
    private float invulnerabilityTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private Renderer[] meshRenderers;
    private Color originalColor;
    private Coroutine flashCoroutine;
    private GameOverManager gameOverManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (visualTransform != null)
        {
            meshRenderers = visualTransform.GetComponentsInChildren<Renderer>(true);
        }
        else
        {
            meshRenderers = GetComponentsInChildren<Renderer>(true);
        }
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (hpFillImage == null)
        {
            GameObject barraUI = GameObject.Find("HP_Fill");
            if (barraUI != null)
            {
                hpFillImage = barraUI.GetComponent<Image>();
            }
        }

        ActualizarSaludUI();

        gameOverManager = FindFirstObjectByType<GameOverManager>();
    }

    void Update()
    {
        if (isDead) return;

        float x = 0f;
        float y = 0f;

        if (ControlManager.Instance != null)
        {
            if (Input.GetKey(ControlManager.Instance.Arriba)) y = 1f;
            if (Input.GetKey(ControlManager.Instance.Abajo)) y = -1f;
            if (Input.GetKey(ControlManager.Instance.Izquierda)) x = -1f;
            if (Input.GetKey(ControlManager.Instance.Derecha)) x = 1f;
        }
        else
        {
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
        }

        moveInput = new Vector2(x, y).normalized;

        bool isWalking = moveInput.sqrMagnitude > 0.01f;

        if (anim != null && !string.IsNullOrEmpty(isWalkingParam))
        {
            anim.SetBool(isWalkingParam, isWalking);
        }

        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            bool facingLeft = moveInput.x < 0f;
            if (invertFlipX) facingLeft = !facingLeft;

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = facingLeft;
            }

            if (visualTransform != null)
            {
                Vector3 scale = visualTransform.localScale;
                scale.x = facingLeft ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
                visualTransform.localScale = scale;
            }
        }

        if ((Input.GetButton("Fire1") || Input.GetKey(KeyCode.Space)) && Time.time >= nextFireTime)
        {
            DispararLanza();
        }

        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (rb != null)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    private void DispararLanza()
    {
        nextFireTime = Time.time + fireRate;

        if (lanzaPrefab != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;

            Vector2 direccionDisparo = (mousePos - spawnPos).normalized;

            GameObject lanzaObj = Instantiate(lanzaPrefab, spawnPos, Quaternion.identity);

            Proyectil proyectilScript = lanzaObj.GetComponent<Proyectil>();
            if (proyectilScript != null)
            {
                proyectilScript.Inicializar(direccionDisparo);
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead || invulnerabilityTimer > 0f) return;

        invulnerabilityTimer = invulnerabilityDuration;

        if (LevelAudioManager.Instance != null)
        {
            LevelAudioManager.Instance.ReproducirDanoJugador();
        }

        if (CameraFollow.Instance != null)
        {
            CameraFollow.Instance.TriggerShake(shakeDuration, shakeMagnitude);
        }

        currentHealth -= amount;
        if (currentHealth < 0f) currentHealth = 0f;

        ActualizarSaludUI();

        if (spriteRenderer != null || (meshRenderers != null && meshRenderers.Length > 0))
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(DamageFlash());
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitColor;
        }

        SetMeshTint(hitColor);
        yield return new WaitForSeconds(flashDuration);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        ResetMeshTint();
        flashCoroutine = null;
    }

    private void SetMeshTint(Color color)
    {
        if (meshRenderers == null) return;
        foreach (Renderer r in meshRenderers)
        {
            if (r == null || r is SpriteRenderer) continue;
            foreach (Material mat in r.materials)
            {
                if (mat != null && mat.HasProperty("_Color"))
                {
                    mat.color = color;
                }
            }
        }
    }

    private void ResetMeshTint()
    {
        if (meshRenderers == null) return;
        foreach (Renderer r in meshRenderers)
        {
            if (r == null || r is SpriteRenderer) continue;
            foreach (Material mat in r.materials)
            {
                if (mat != null && mat.HasProperty("_Color"))
                {
                    mat.color = Color.white;
                }
            }
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        ActualizarSaludUI();
    }

    public void SetEstadoVida(float actual, float maxima)
    {
        maxHealth = maxima > 0f ? maxima : 100f;
        currentHealth = Mathf.Clamp(actual, 0f, maxHealth);
        isDead = currentHealth <= 0f;
        ActualizarSaludUI();
    }

    private void ActualizarSaludUI()
    {
        if (hpFillImage == null)
        {
            GameObject barraUI = GameObject.Find("HP_Fill");
            if (barraUI != null)
            {
                hpFillImage = barraUI.GetComponent<Image>();
            }
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;

            if (healthSlider.fillRect != null)
            {
                healthSlider.fillRect.gameObject.SetActive(currentHealth > 0f);
            }
        }

        if (hpFillImage != null)
        {
            hpFillImage.fillAmount = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        currentHealth = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        PlayerMovement pm = GetComponent<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        if (gameOverManager != null)
        {
            gameOverManager.ActivarGameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DetectarContacto(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DetectarContacto(collision.gameObject);
    }

    private void DetectarContacto(GameObject obj)
    {
        if (isDead) return;

        Enemy enemy = obj.GetComponent<Enemy>();
        if (enemy != null || obj.CompareTag("Enemy"))
        {
            float danio = enemy != null ? enemy.damage : 10f;
            TakeDamage(danio);
        }
    }

    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
}