using UnityEngine;
using UnityEngine.InputSystem;

public class IsometricCameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("The character the camera should follow.")]
    public Transform target;

    [Tooltip("The offset from the target's position.")]
    public Vector3 offset = new Vector3(10f, 8f, -10f); // Default closer isometric offset

    [Tooltip("How smoothly the camera catches up to its target.")]
    public float smoothSpeed = 5f;

    [Header("Zoom Settings")]
    [Tooltip("Current orthographic zoom size.")]
    public float currentZoom = 4f; // Closer default than 6.5f

    [Tooltip("Minimum orthographic size (closest zoom).")]
    public float minZoom = 2f;

    [Tooltip("Maximum orthographic size (farthest zoom).")]
    public float maxZoom = 8f;

    [Tooltip("Sensitivity of the scroll zoom.")]
    public float zoomSensitivity = 0.5f;

    [Tooltip("How smoothly the zoom interpolates to the target zoom.")]
    public float zoomSmoothSpeed = 10f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = currentZoom;
        }

        // If target is not assigned, try to find Alya by name
        if (target == null)
        {
            GameObject alya = GameObject.Find("Alya");
            if (alya != null)
            {
                target = alya.transform;
            }
        }

        // Snap immediately to target on start if target exists
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position + Vector3.up * 0.9f);
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // 1. Follow Movement Smoothly
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // Keep looking at target waist-height
        transform.LookAt(target.position + Vector3.up * 0.9f);

        // 2. Handle Scroll Zoom
        if (Mouse.current != null && cam != null)
        {
            float scrollValue = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scrollValue) > 0.01f)
            {
                // In Unity New Input System, scroll value is typically 120 or -120 per notch
                // Normalize scroll value to avoid super fast zooming
                float normalizedScroll = Mathf.Sign(scrollValue) * zoomSensitivity;
                currentZoom = Mathf.Clamp(currentZoom - normalizedScroll, minZoom, maxZoom);
            }

            // Smoothly interpolate the camera's orthographic size
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, currentZoom, zoomSmoothSpeed * Time.deltaTime);
        }
    }
}
