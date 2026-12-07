using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallonMovement : MonoBehaviour
{
    [SerializeField] private Transform visual;

    [SerializeField, Min(0f)] private float thrustAcceleration = 14f;
    [SerializeField, Min(0f)] private float fallAcceleration = 4.5f;
    [SerializeField, Min(0.01f)] private float thrustDuration = 3f;
    [SerializeField, Min(0.01f)] private float refillDuration = 2f;

    [SerializeField, Range(0f, 75f)] private float maxTiltAngle = 65f;
    [SerializeField, Min(0f)] private float tiltStrength = 100f;
    [SerializeField, Min(0f)] private float tiltDamping = 20f;

    [SerializeField, Min(0f)] private float flightLinearDamping = 0.6f;
    [SerializeField] private float spinSpeed = 55f;
    [SerializeField, Min(0f)] private float wobbleAngle = 3f;

    public float Air01 { get; private set; } = 1f;

    private Rigidbody body;
    private Camera aimCamera;
    private Vector3 steerDirection;
    private bool thrustHeld;

    private Quaternion restRotation;
    private float spinAngle;
    private float wobbleWeight;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.linearDamping = flightLinearDamping;

        aimCamera = Camera.main;

        if (visual != null)
            restRotation = visual.localRotation;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        steerDirection = ReadDirection(keyboard);
        thrustHeld = keyboard != null && keyboard.spaceKey.isPressed;

        UpdateVisual();
    }

    private void FixedUpdate()
    {
        body.AddForce(Vector3.down * fallAcceleration, ForceMode.Acceleration);

        ApplySteering();
        ApplyThrust();
    }

    private Vector3 ReadDirection(Keyboard keyboard)
    {
        if (keyboard == null || aimCamera == null)
            return Vector3.zero;

        // WASD는 카메라 기준으로 수평 방향을 잡아.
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

    private void ApplySteering()
    {
        // 방향키를 떼면 다시 똑바로 서려고 해.
        Vector3 targetUp = Vector3.up;

        if (steerDirection != Vector3.zero)
        {
            Vector3 tiltAxis = Vector3.Cross(Vector3.up, steerDirection);
            targetUp = Quaternion.AngleAxis(maxTiltAngle, tiltAxis) * Vector3.up;
        }

        Vector3 currentUp = body.rotation * Vector3.up;
        Quaternion correction = Quaternion.FromToRotation(currentUp, targetUp);

        correction.ToAngleAxis(out float errorDegrees, out Vector3 errorAxis);
        Vector3 rotationError = errorAxis * (errorDegrees * Mathf.Deg2Rad);

        // 목표 각도를 지나쳐 흔들리지 않도록 기울어지는 회전에 감쇠를 줘.
        Vector3 tiltVelocity = Vector3.ProjectOnPlane(body.angularVelocity, currentUp);
        Vector3 torque = rotationError * tiltStrength - tiltVelocity * tiltDamping;

        body.AddTorque(torque, ForceMode.Acceleration);
    }

    private void ApplyThrust()
    {
        if (!thrustHeld)
        {
            float refill = Time.fixedDeltaTime / refillDuration;
            Air01 = Mathf.MoveTowards(Air01, 1f, refill);
            return;
        }

        if (Air01 <= 0f)
            return;

        float airPerStep = Time.fixedDeltaTime / thrustDuration;
        float airUsed = Mathf.Min(Air01, airPerStep);
        Air01 -= airUsed;

        float acceleration = thrustAcceleration * (airUsed / airPerStep);

        // 풍선 꼭지에서 나가는 바람의 반대 방향으로 밀어.
        Vector3 reactionDirection = body.rotation * Vector3.up;
        body.AddForce(reactionDirection * acceleration, ForceMode.Acceleration);
    }

    private void UpdateVisual()
    {
        if (visual == null)
            return;

        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(
            body.linearVelocity, Vector3.up);
        float speedFactor = Mathf.InverseLerp(0.05f, 3f, horizontalVelocity.magnitude);
        spinAngle = Mathf.Repeat(
            spinAngle + spinSpeed * speedFactor * Time.deltaTime, 360f);

        float targetWeight = thrustHeld && Air01 > 0f ? 1f : 0f;
        wobbleWeight = Mathf.MoveTowards(wobbleWeight, targetWeight, 8f * Time.deltaTime);

        float pitch = Mathf.Sin(Time.time * 16f) * wobbleAngle * wobbleWeight;
        float roll = Mathf.Sin(Time.time * 21f) * wobbleAngle * wobbleWeight;

        Quaternion wobble = Quaternion.Euler(pitch, 0f, roll);
        Quaternion spin = Quaternion.AngleAxis(spinAngle, Vector3.up);

        visual.localRotation = wobble * spin * restRotation;
    }
}