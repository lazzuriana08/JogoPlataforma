using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;

    private Rigidbody2D rb;

    [HideInInspector]
    public EnemySpawner spawner;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {

        rb.linearVelocity = new Vector2(-speed, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Projectile"))
        {
            Die();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            LevelController.instance.LoseLife();
        }
    }

    void Die()
    {
        if (spawner != null)
            spawner.EnemyDied();

        Destroy(gameObject);
    }
}