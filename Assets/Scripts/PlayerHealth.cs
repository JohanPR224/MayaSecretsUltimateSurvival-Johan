using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Vida")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("Referencias de UI")]
    [SerializeField] private Slider healthSlider; 
    [SerializeField] private Image hpFillImage;   
    [SerializeField] private GameOverManager gameOverManager;

    [Header("Audio de Daño (Respaldo Directo)")]
    [SerializeField] private AudioClip clipDanoDirecto;
    private AudioSource playerAudioSource;

    [Header("Efectos al recibir daño (Invulnerabilidad)")]
    [SerializeField] private float invulnerabilityDuration = 0.5f;
    private float invulnerabilityTimer = 0f;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        playerAudioSource = GetComponent<AudioSource>();
        if (playerAudioSource == null)
        {
            playerAudioSource = gameObject.AddComponent<AudioSource>();
        }
        playerAudioSource.playOnAwake = false;
        playerAudioSource.spatialBlend = 0f;

        if (hpFillImage == null)
        {
            GameObject barraUI = GameObject.Find("HP_Fill");
            if (barraUI != null)
            {
                hpFillImage = barraUI.GetComponent<Image>();
            }
        }

        ActualizarInterfazUI();

        if (gameOverManager == null)
        {
            gameOverManager = FindFirstObjectByType<GameOverManager>();
        }
    }

    void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.unscaledDeltaTime;
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || invulnerabilityTimer > 0f) return;

        currentHealth -= damage;
        invulnerabilityTimer = invulnerabilityDuration;

        if (clipDanoDirecto != null && playerAudioSource != null)
        {
            float vol = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
            playerAudioSource.volume = vol > 0.01f ? vol : 0.8f;
            playerAudioSource.PlayOneShot(clipDanoDirecto);
        }
        else if (LevelAudioManager.Instance != null)
        {
            LevelAudioManager.Instance.ReproducirDanoJugador();
        }

        if (CameraFollow.Instance != null)
        {
            CameraFollow.Instance.TriggerShake(0.2f, 0.4f);
        }

        ActualizarInterfazUI();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        ActualizarInterfazUI();
        SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
    }

    public void ActualizarInterfazUI()
    {
        if (hpFillImage == null)
        {
            GameObject barraUI = GameObject.Find("HP_Fill");
            if (barraUI != null) hpFillImage = barraUI.GetComponent<Image>();
        }

        if (hpFillImage != null)
        {
            hpFillImage.fillAmount = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void SetEstadoVida(float actual, float maxima)
    {
        maxHealth = maxima > 0f ? maxima : 100f;
        currentHealth = Mathf.Clamp(actual, 0f, maxHealth);
        isDead = currentHealth <= 0f;
        ActualizarInterfazUI();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        currentHealth = 0f;
        ActualizarInterfazUI();

        if (gameOverManager != null)
        {
            gameOverManager.ActivarGameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcesarContacto(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcesarContacto(collision.gameObject);
    }

    private void ProcesarContacto(GameObject obj)
    {
        Enemy enemy = obj.GetComponent<Enemy>();
        if (enemy != null || obj.CompareTag("Enemy"))
        {
            float dmg = enemy != null ? enemy.damage : 10f;
            TakeDamage(dmg);
        }
    }

    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
}