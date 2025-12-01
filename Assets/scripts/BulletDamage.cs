using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    public int damage = 1; // Daunele provocate de glonț

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ZombalauHealth enemyHealth = collision.GetComponent<ZombalauHealth>();
        if (enemyHealth)
        {
            enemyHealth.TakeDamage(damage);
            Destroy(gameObject); 
        }

        if (collision.GetComponent<WallScript>())
        {
            Destroy(gameObject);
        }
    }
}
