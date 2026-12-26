using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BlueSlime : MonoBehaviour
{
    public int health = 100;
    public float attackInterval = 2.5f;

    public Animator animController;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    public GameObject projectilePrefab;
    public Transform firePoint;

    private bool isDead = false;

    void Start()
    {
        UpdateHealthUI();
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(attackInterval);

            if (isDead)
                yield break;

            animController.SetTrigger("Hit");

            yield return new WaitForSeconds(0.5f);

            if (isDead)
                yield break;

            Instantiate(
                projectilePrefab,
                firePoint.position,
                Quaternion.identity
            );
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        health -= amount;
        health = Mathf.Max(health, 0);

        UpdateHealthUI();

        if (health <= 0)
        {
            Die();
        }
        else
        {
            animController.SetTrigger("Hurt");
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "Enemy Health: " + health;

        if (healthBar != null)
            healthBar.fillAmount = health / 100f;
    }

    void Die()
    {
        isDead = true;
        animController.SetBool("Death", true);
        StopAllCoroutines();
    }
}
