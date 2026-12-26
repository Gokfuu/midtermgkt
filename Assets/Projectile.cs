using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 500f;
    public float lifetime = 3f;
    public int damage = 20;

    private Vector2 direction;

    public void Launch(Vector2 newDirection)
    {
        direction = newDirection.normalized;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        if (other.CompareTag("Boss"))
        {
            BlueSlime boss = other.GetComponent<BlueSlime>();

            if (boss != null)
                boss.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}
