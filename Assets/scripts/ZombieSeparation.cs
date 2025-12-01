using UnityEngine;

public class ZombieSeparation : MonoBehaviour
{
    public float separationForce = 2f; // Puterea separării
    public float detectionRadius = 1f; // Raza în care verificăm coliziunile

    void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        foreach (Collider2D collider in colliders)
        {
            // Verificăm dacă nu este obiectul curent și dacă are scriptul AIChase
            if (collider.gameObject != gameObject && collider.GetComponent<AIChase>() != null)
            {
                Vector2 direction = transform.position - collider.transform.position;
                transform.position += (Vector3)(direction.normalized * separationForce * Time.fixedDeltaTime);
            }
        }
    }
}
