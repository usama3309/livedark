using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform player; // Reference to the player's Transform
    public float smoothSpeed = 0.125f; // Smoothness of the camera movement
    public Vector3 offset; // Offset from the player (e.g., to keep some distance)

    void LateUpdate()
    {
        // Calculate the desired position (with offset)
        Vector3 desiredPosition = player.position + offset;

        // Smoothly interpolate to the desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Set the camera's position to the smoothed position
        // Keep the camera's Z position unchanged, just update X and Y based on the player
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    }
}
