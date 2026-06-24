using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArcadeCar : MonoBehaviour
{
    [field: SerializeField]
    public List<ArcadeCarWheel> Wheels { get; private set; }

    public float torque = 200f;
    public float maxSteerAngle = 30f;
    public float maxBrakeTorque = 2000f;
    public Vector3 centerOfMassOffset = new Vector3(0f, -1f, 0f);
    private Rigidbody rb;
    private InputAction moveAction;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;

        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");

        moveAction.AddCompositeBinding("Dpad")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.Enable();
    }

    void OnDestroy()
    {
        if (moveAction != null)
        {
            moveAction.Disable();
            moveAction.Dispose();
        }
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        float motorTorque = input.y * torque;
        float steerAngle = input.x * maxSteerAngle;
        float brakeTorque = input.y == 0 ? maxBrakeTorque * 0.2f : 0f;
        Debug.Log($"Input: {input}, Motor Torque: {motorTorque}, Steer Angle: {steerAngle}, Brake Torque: {brakeTorque}");

        ApplySteerAngle(steerAngle);
        ApplyBrakeTorque(brakeTorque);
        ApplyMotorTorque(motorTorque);

        UpdateWheelVisuals();
    }

    private void ApplySteerAngle(float steerAngle)
    {
        foreach (var wheel in Wheels)
        {
            if (wheel.Axel == ArcadeCarAxel.Front)
            {
                wheel.wheelCollider.steerAngle = steerAngle;
            }
        }
    }

    private void ApplyBrakeTorque(float brakeTorque)
    {
        foreach (var wheel in Wheels)
        {
            wheel.wheelCollider.brakeTorque = brakeTorque;
        }
    }

    private void ApplyMotorTorque(float motorTorque)
    {
        foreach (var wheel in Wheels)
        {
            if (wheel.Axel == ArcadeCarAxel.Rear)
            {
                wheel.wheelCollider.motorTorque = motorTorque;
            }
        }
    }

    private void UpdateWheelVisuals()
    {
        foreach (var wheel in Wheels)
        {
            wheel.wheelCollider.GetWorldPose(
                out Vector3 pos,
                out Quaternion rot
            );

            wheel.wheelView.transform.position = pos;
            wheel.wheelView.transform.rotation = rot;
        }
    }
}