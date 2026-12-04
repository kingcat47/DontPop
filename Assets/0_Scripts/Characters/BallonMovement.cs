using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallonMovement : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float thrustAcceleration = 2f;
    [SerializeField, Min(0.01f)] private float refillDuration = 2f;
    [SerializeField, Min(0f)] private float fallAcceleration = 1.4f;
    [SerializeField] private float spinSpeed = 55f; // 1초에 도는 각도
    [SerializeField, Min(0.01f)] private float thrustDuration = 3f;
    [SerializeField] private float turnAcceleration = 2f;

    public float Air01 { get; private set; } = 1f;
    private float spinAngle;
    private Rigidbody body;
    private Camera aimCamera;
    private Vector3 thrustDirection;
    private bool thrustHeld;
    private Quaternion restRotation;
    private Quaternion currentTilt = Quaternion.identity;
    private Vector3 steerDirection;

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
        steerDirection = ReadDirection(keyboard);
        thrustHeld = keyboard != null && keyboard.spaceKey.isPressed;

        Vector3 velocity = body.linearVelocity;
        velocity.y = 0f;

        float speedFactor = Mathf.InverseLerp(0.05f,3f,velocity.magnitude);
        spinAngle = Mathf.Repeat(spinAngle + spinSpeed * speedFactor * Time.deltaTime, 360f);

        if (visual != null)
        {
            Quaternion spin = Quaternion.AngleAxis(spinAngle, Vector3.up);
            visual.localRotation = spin * restRotation;
        }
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

    private void FixedUpdate()
    {
        body.AddForce(Vector3.down * fallAcceleration, ForceMode.Acceleration);

        Vector3 turnAxis = Vector3.Cross(Vector3.up, steerDirection);
        body.AddTorque(turnAxis * turnAcceleration, ForceMode.Acceleration);

        if (!thrustHeld)
        {
            float refill = Time.fixedDeltaTime / refillDuration;
            Air01 = Mathf.MoveTowards(Air01, 1f, refill);
            return;
        }

        if (Air01 <= 0f) return;

        float airPerStep = Time.fixedDeltaTime / thrustDuration;
        float airUsed = Mathf.Min(Air01, airPerStep);
        Air01 -= airUsed;

        float acceleration = thrustAcceleration * (airUsed / airPerStep);
        float t = Time.fixedTime * 2f;

        Vector3 nozzleOffset = new Vector3(0f, -0.63f, 0f);
        Vector3 nozzelePosition = body.position + body.rotation * nozzleOffset;

        float pitch = (Mathf.PerlinNoise(t,0f) * 2f - 1f) * 8f;
        float roll = (Mathf.PerlinNoise(t,9f) * 2f - 1f) * 8f;

        Vector3 exhaustLocal = Quaternion.Euler(pitch, 0f, roll) * Vector3.down;
        Vector3 reaction = -(body.rotation * exhaustLocal) * acceleration;

        body.AddForceAtPosition(reaction, nozzelePosition, ForceMode.Acceleration);

    }
}