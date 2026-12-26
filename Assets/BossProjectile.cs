using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 500f;
    public float lifetime = 5f;
    public int damage = 10;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boss")) return;

        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Player"))
        {
            EvilWizard wizard = other.GetComponent<EvilWizard>();

            if (wizard != null)
                wizard.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}
