using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    [SerializeField] private float speed = 2.5f;

    [Header("Evasión de Obstáculos")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float feelerDistance = 1.6f;
    [SerializeField] private float feelerRadius = 0.25f;
    [SerializeField] private float turnSmoothness = 14f;
    [SerializeField] private float stuckThresholdTime = 0.25f;

    private Transform target;
    private Rigidbody2D rb;
    private Vector2 currentDir;

    private int escapeSide = 1;
    private float stuckTimer = 0f;
    private Vector2 lastPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        BuscarJugador();
        lastPos = rb != null ? rb.position : (Vector2)transform.position;
    }

    void BuscarJugador()
    {
        // 1. Intentar por Tag
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            target = p.transform;
            return;
        }

        // 2. Si no tiene Tag, buscar por el script PlayerController
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null)
        {
            target = pc.transform;
        }
    }

    void FixedUpdate()
    {
        // Si aún no encuentra al player, intentar reconectar
        if (target == null)
        {
            BuscarJugador();
            return;
        }

        if (rb != null)
        {
            Vector2 toTarget = (Vector2)target.position - rb.position;
            if (toTarget.sqrMagnitude < 0.0001f)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 desiredDir = toTarget.normalized;

            // Detectar si el enemigo está atascado avanzando muy poco pese a intentar moverse
            float movedDist = Vector2.Distance(rb.position, lastPos);
            lastPos = rb.position;

            if (movedDist < speed * Time.fixedDeltaTime * 0.25f)
            {
                stuckTimer += Time.fixedDeltaTime;
                if (stuckTimer >= stuckThresholdTime)
                {
                    escapeSide *= -1;
                    stuckTimer = 0f;
                }
            }
            else
            {
                stuckTimer = Mathf.Max(0f, stuckTimer - Time.fixedDeltaTime * 0.5f);
            }

            Vector2 finalDir = CalcularDireccionLibre(desiredDir);
            currentDir = Vector2.Lerp(currentDir, finalDir, turnSmoothness * Time.fixedDeltaTime).normalized;

            // Movimiento mediante física para empujar y deslizarse sobre obstáculos
            rb.linearVelocity = currentDir * speed;
        }
        else
        {
            // Respaldo por posición si no tuviera Rigidbody2D
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }
    }

    private Vector2 CalcularDireccionLibre(Vector2 desiredDir)
    {
        if (obstacleLayer.value == 0)
            return desiredDir;

        // Si el camino directo está libre, ir hacia el jugador
        if (!EstaBloqueada(desiredDir, feelerDistance))
            return desiredDir;

        // Probar abanico de ángulos empezando por el lado elegido (escapeSide) para rodear el obstáculo
        float[] angles = { 35f, 65f, 95f, 125f, 155f };

        foreach (float angle in angles)
        {
            Vector2 primaryCandidate = RotarVector(desiredDir, angle * escapeSide);
            if (!EstaBloqueada(primaryCandidate, feelerDistance * 0.9f))
                return primaryCandidate;

            Vector2 oppositeCandidate = RotarVector(desiredDir, -angle * escapeSide);
            if (!EstaBloqueada(oppositeCandidate, feelerDistance * 0.9f))
            {
                escapeSide *= -1;
                return oppositeCandidate;
            }
        }

        // Si casi todo está bloqueado, deslizarse perpendicularmente
        return new Vector2(-desiredDir.y * escapeSide, desiredDir.x * escapeSide).normalized;
    }

    private bool EstaBloqueada(Vector2 dir, float dist)
    {
        RaycastHit2D hit = Physics2D.CircleCast(rb.position, feelerRadius, dir, dist, obstacleLayer);
        return hit.collider != null;
    }

    private Vector2 RotarVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos).normalized;
    }
}