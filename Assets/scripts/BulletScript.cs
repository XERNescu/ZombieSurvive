using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private Rigidbody2D rb;
    public float force;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Folosim transform.up pentru a obține direcția corectă de tragere
        Vector2 moveDirection = transform.up;

        // Aplicăm forța pe direcția corectă
        rb.linearVelocity = moveDirection * force;
    }
}
