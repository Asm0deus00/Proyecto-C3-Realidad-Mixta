using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed       = 15f;
    public float maxSteerAngle  = 35f;
    public float speedSmoothing = 4f;

    [Header("Turbo")]
    public float turboMultiplier    = 1.6f;
    public float turboBurstDuration = 1.5f;
    public float turboCooldown      = 3f;

    [Header("Wheel Transforms (optional)")]
    public Transform wheelFL;
    public Transform wheelFR;
    public Transform wheelRL;
    public Transform wheelRR;
    public float wheelRadius = 0.33f;

    private Rigidbody _rb;
    private float _currentSpeed;
    private float _turboCharge = 1f;
    private bool  _turboActive;
    private float _turboTimer;

    public float CurrentSpeedKmh => Mathf.Max(0f, _currentSpeed * 3.6f);
    public float TurboCharge     => _turboCharge;
    public bool  TurboIsActive   => _turboActive;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.linearDamping        = 3f;
        _rb.angularDamping       = 5f;
        _rb.constraints = RigidbodyConstraints.FreezeRotationX
                        | RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        if (RaceManager.Instance != null && !RaceManager.Instance.IsRacing) return;
        if (RaceManager.Instance != null &&  RaceManager.Instance.IsPaused)  return;

        var input = ControllerInput.Instance;
        if (input == null) return;

        HandleTurbo(input);
        HandleMovement(input);
        HandleWheels(input);

        Debug.Log($"S:{input.Steering} Sp:{input.Speed} T:{input.TurboTap}");
    }

    private void HandleTurbo(ControllerInput input)
    {
        if (input.TurboTap && _turboCharge >= 1f && !_turboActive)
        {
            _turboActive = true;
            _turboCharge = 0f;
            _turboTimer  = turboBurstDuration;
        }

        if (_turboActive)
        {
            _turboTimer -= Time.fixedDeltaTime;
            if (_turboTimer <= 0f) _turboActive = false;
        }
        else if (_turboCharge < 1f)
        {
            _turboCharge = Mathf.Clamp01(
                _turboCharge + Time.fixedDeltaTime / turboCooldown);
        }
    }

    private void HandleMovement(ControllerInput input)
    {
        float multiplier  = _turboActive ? turboMultiplier : 1f;
        float targetSpeed = input.Speed * maxSpeed * multiplier;

        _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed,
                                speedSmoothing * Time.fixedDeltaTime);

        // Only steer when actually moving
        if (_currentSpeed > 0.5f)
        {
            float speedFactor = Mathf.Clamp01(_currentSpeed / maxSpeed);
            float turnAmount  = input.Steering * maxSteerAngle
                                * speedFactor * Time.fixedDeltaTime;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, turnAmount, 0f));
        }

        // Move in the direction the car is NOW facing after rotation
        Vector3 vel = transform.forward * _currentSpeed;
        vel.y = _rb.linearVelocity.y;
        _rb.linearVelocity = vel;
    }

    private void HandleWheels(ControllerInput input)
    {
        float spinDeg = _currentSpeed * Time.fixedDeltaTime
                        * (360f / (2f * Mathf.PI * wheelRadius));

        foreach (var w in new[] { wheelFL, wheelFR, wheelRL, wheelRR })
            if (w != null) w.Rotate(spinDeg, 0f, 0f, Space.Self);

        float steerVis = input.Steering * maxSteerAngle;
        SetWheelSteer(wheelFL, steerVis);
        SetWheelSteer(wheelFR, steerVis);
    }

    private static void SetWheelSteer(Transform wheel, float angle)
    {
        if (wheel == null) return;
        Vector3 e = wheel.localEulerAngles;
        e.y = angle;
        wheel.localEulerAngles = e;
    }
}