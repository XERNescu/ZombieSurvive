using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Assign the player object in Inspector
    public Vector3 offset = new Vector3(0, 0, -10); // Keep the camera behind the scene

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}
