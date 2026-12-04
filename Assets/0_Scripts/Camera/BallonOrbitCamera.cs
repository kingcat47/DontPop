using UnityEngine;
using UnityEngine.InputSystem;

public class BallonOrbitCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minZoomDistance = 0.7f;
    [SerializeField] private float maxZoomDistance = 9f;
    private float zoomDistance = 4f;

    private float yaw = 180f;
    private float pitch = 15f; 

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        Mouse mouse = Mouse.current;
        if ( mouse == null) return;

        if ( Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.Locked;

            return;
        }

        Vector2 delta = mouse.delta.ReadValue();
        yaw += delta.x * sensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -20f, 65f);

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        zoomDistance -= Mathf.Sign(scroll) * 0.5f;
    }

    private void LateUpdate()
    {
        if ( target == null) return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position;
        zoomDistance = Mathf.Clamp(zoomDistance, minZoomDistance, maxZoomDistance);
        Vector3 offset = new Vector3(0f, 0f, -zoomDistance);

        transform.SetPositionAndRotation(pivot + rotation * offset, rotation);
    }

}
