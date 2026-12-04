using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallonMovement : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float tiltAngle = 18f;
    [SerializeField] private float tiltSpeed = 140f;
    [SerializeField] private float thrustAcceleration = 6f;

    private Rigidbody body;
    private Camera aimCamera;
    private Vector3 thrustDirection;
    private Quaternion restRotation;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        aimCamera = Camera.main;

        // 모델이 원래 바라보던 각도를 기억해요.
        if (visual != null)
            restRotation = visual.localRotation;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Vector3 direction = ReadDirection(keyboard);

        thrustDirection = Vector3.zero;
        if (keyboard != null && keyboard.spaceKey.isPressed)
            thrustDirection = direction;

        TiltVisual(direction);
    }

    private Vector3 ReadDirection(Keyboard keyboard)
    {
        if (keyboard == null || aimCamera == null)
            return Vector3.zero;

        // 카메라가 위아래로 기울어도 WASD 방향은 수평이에요.
        Vector3 forward = Vector3.ProjectOnPlane(
            aimCamera.transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 direction = Vector3.zero;
        if (keyboard.wKey.isPressed) direction += forward;
        if (keyboard.sKey.isPressed) direction -= forward;
        if (keyboard.dKey.isPressed) direction += right;
        if (keyboard.aKey.isPressed) direction -= right;

        return direction.normalized;
    }

    private void TiltVisual(Vector3 direction)
    {
        if (visual == null) return;

        Quaternion desiredRotation = restRotation;

        if (direction != Vector3.zero)
        {
            Vector3 localDirection = transform.InverseTransformDirection(direction);
            Vector3 tiltAxis = Vector3.Cross(Vector3.up, localDirection);

            // 모델의 윗부분이 입력 방향으로 기울게 해요.
            desiredRotation = Quaternion.AngleAxis(tiltAngle, tiltAxis) * restRotation;
        }

        visual.localRotation = Quaternion.RotateTowards(
            visual.localRotation, desiredRotation, tiltSpeed * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (thrustDirection != Vector3.zero)
            body.AddForce(thrustDirection * thrustAcceleration, ForceMode.Acceleration);
    }
}