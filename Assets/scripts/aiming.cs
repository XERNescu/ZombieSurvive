using UnityEngine;

public class follow : MonoBehaviour
{
    private Transform aimTransform;

    private void Awake()
    {
        aimTransform = transform.Find("xm4");
    }

    private void Update()
    {
        // Check if the game is paused
        if (Time.timeScale == 0f)
            return; // Stop execution when the game is paused

        Vector3 mousePosition = GetMouseWorldPosition();
        Vector3 aimDirection = (mousePosition - transform.position).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

        // Correct the rotation with +90° to align sprites properly
        transform.eulerAngles = new Vector3(0, 0, angle + 270);
    }

    public static Vector3 GetMouseWorldPosition()
    {
        return GetMouseWorldPositionWithZ(Input.mousePosition, Camera.main);
    }

    public static Vector3 GetMouseWorldPositionWithZ(Vector3 screenPosition, Camera worldCamera)
    {
        Vector3 worldPosition = worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, worldCamera.nearClipPlane));
        worldPosition.z = 0f; // Set Z to 0 for 2D
        return worldPosition;
    }
}
