
using UnityEngine;

public class ComplexEnemy : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 5f;
    public float speed = 2f;

    // Detección de obstáculos
    public bool evitarObstaculos = false;
    public LayerMask groundLayer;
    public float distanciaObstaculo = 3f;

    private bool facingRight = true;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(
            transform.position, player.position
        );

        if (distanceToPlayer <= detectionRange)
        {
            Vector2 direction = (
                player.position - transform.position
            ).normalized;

            if (direction.x > 0 && !facingRight)
                Flip();
            else if (direction.x < 0 && facingRight)
                Flip();

            animator.SetBool("isWalking", true);

            // Mantener el movimiento original
            if (!evitarObstaculos)
            {
                transform.Translate(
                    direction * speed * Time.deltaTime
                );
            }
        }
        else
        {
            animator.SetBool("isWalking", false);
        }
    }

    void FixedUpdate()
    {
        if (!evitarObstaculos || player == null)
            return;

        float distanceToPlayer = Vector2.Distance(
            rb.position, player.position
        );

        if (distanceToPlayer > detectionRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (
            (Vector2)player.position - rb.position
        ).normalized;

        // Buscar una dirección libre de obstáculos
        float[] angulos = {
            0f, 30f, -30f, 60f, -60f,
            90f, -90f, 120f, -120f, 180f
        };

        Vector2 movimiento = Vector2.zero;

        foreach (float angulo in angulos)
        {
            Vector2 alternativa =
                Quaternion.Euler(0, 0, angulo) * direction;

            RaycastHit2D obstaculo = Physics2D.Raycast(
                rb.position,
                alternativa,
                distanciaObstaculo,
                groundLayer
            );

            if (obstaculo.collider == null)
            {
                movimiento = alternativa;
                break;
            }
        }

        rb.linearVelocity = movimiento * speed;
    }

    void Flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
