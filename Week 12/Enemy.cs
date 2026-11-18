using System.Collections;
using UnityEngine;
public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public Animator DeathAnimation;
    private bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        Death();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }
        if (other.CompareTag("Bullet"))
        {
            enemyHealth -= 10;
        }
    }
    void Death()
    {
        if (enemyHealth <= 0 && !isDead)
        {
            isDead = true;
            StartCoroutine(BeforeDeath());
        }
    }
    IEnumerator BeforeDeath()
    {
        DeathAnimation.SetTrigger("Die");
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
