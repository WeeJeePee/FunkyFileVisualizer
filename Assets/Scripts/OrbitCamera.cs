using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Transform target; // The GameObject to orbit around
    public float rotationSpeed = 5f; // Speed of rotation
    public float zoomSpeed = 2f; // Speed of zooming
    public float minZoomDistance = 2f; // Minimum zoom distance
    public float maxZoomDistance = 10f; // Maximum zoom distance

    [Header("Camera Offset")]
    public Vector3 offset = new Vector3(0f, 2f, -5f); // Initial offset from the target

    private float currentZoomDistance;
    private float currentXRotation = 0f;
    private float currentYRotation = 0f;

    void Start()
    {
        // Initialize the zoom distance
        currentZoomDistance = Vector3.Distance(transform.position, target.position);

        // Initialize rotation angles based on the starting position
        Vector3 relativePosition = transform.position - target.position;
        currentYRotation = Mathf.Atan2(relativePosition.x, relativePosition.z) * Mathf.Rad2Deg;
        currentXRotation = Mathf.Atan2(relativePosition.y, Mathf.Sqrt(relativePosition.x * relativePosition.x + relativePosition.z * relativePosition.z)) * Mathf.Rad2Deg;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Handle rotation with right mouse button
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

            // Update rotation angles
            currentYRotation += mouseX;
            currentXRotation -= mouseY;

            // Clamp the X rotation to prevent flipping (e.g., -80 to 80 degrees)
            currentXRotation = Mathf.Clamp(currentXRotation, -80f, 80f);
        }

        // Calculate the rotation
        Quaternion rotation = Quaternion.Euler(currentXRotation, currentYRotation, 0f);

        // Calculate the new position based on rotation and zoom distance
        Vector3 newPosition = target.position + rotation * (-Vector3.forward * currentZoomDistance);

        // Apply the new position and rotation
        transform.position = newPosition;
        transform.LookAt(target);

        // Handle zooming with mouse scroll wheel
        float scrollWheel = Input.GetAxis("Mouse ScrollWheel");
        if (scrollWheel != 0f)
        {
            currentZoomDistance -= scrollWheel * zoomSpeed;
            currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);
        }
    }
}