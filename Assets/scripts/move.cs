using UnityEngine;

public class move : MonoBehaviour
{
    public float moveSpeed = 5f;
    public LayerMask wallLayer;
    public float collisionRadius = 0.1f;

    private Vector2 moveInput;
    private Vector2 moveAmount;

    void Update()
    {
        // Get input
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        moveAmount = moveInput * moveSpeed * Time.deltaTime;

        // Try moving in full direction
        if (!IsColliding(transform.position + (Vector3)moveAmount))
        {
            transform.position += (Vector3)moveAmount;
        }
        else
        {
            // Try moving in X only
            Vector3 moveX = new Vector3(moveAmount.x, 0f);
            if (!IsColliding(transform.position + moveX))
            {
                transform.position += moveX;
            }
            else
            {
                // Try moving in Y only
                Vector3 moveY = new Vector3(0f, moveAmount.y);
                if (!IsColliding(transform.position + moveY))
                {
                    transform.position += moveY;
                }
            }
        }
    }

    bool IsColliding(Vector3 targetPos)
    {
        return Physics2D.OverlapCircle(targetPos, collisionRadius, wallLayer);
    }

}
