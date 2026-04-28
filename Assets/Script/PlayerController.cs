using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 5f;
    public float jumpForce = 12f;

    [Header("Tiro")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    private Rigidbody2D rb;
    private float move;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // MOVIMENTO HORIZONTAL
        move = Input.GetAxisRaw("Horizontal");

        // PERDER VIDA AO CAIR
        if (transform.position.y < -10)
        {
            LevelController.instance.LoseLife();
        }

        // VIRAR PERSONAGEM
        if (move != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = move > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        // PULO (SETA PRA CIMA)
        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // TIRO (ESPAÇO)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void FixedUpdate()
    {
        // APLICAR MOVIMENTO
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        float direction = transform.localScale.x > 0 ? 1 : -1;

        proj.GetComponent<Projectile>().SetDirection(direction);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike"))
        {
            LevelController.instance.LoseLife();
        }

        if (collision.CompareTag("Enemy"))
        {
            LevelController.instance.LoseLife();
        }

    }

}