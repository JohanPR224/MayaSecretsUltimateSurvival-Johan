using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [Header("Ajustes de Vuelo")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float damage = 15f;

    private Vector2 moveDirection = Vector2.right;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    public void Inicializar(Vector2 direccion)
    {
        moveDirection = direccion.normalized;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.GetComponent<PlayerController>() != null)
        {
            return;
        }

        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy != null || collision.CompareTag("Enemy"))
        {
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if (LevelAudioManager.Instance != null)
            {
                LevelAudioManager.Instance.ReproducirGolpeEnemigo();
            }

            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Obstaculo") || collision.name.Contains("Wall"))
        {
            Destroy(gameObject);
        }
    }
}