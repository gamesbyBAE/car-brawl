using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PlayerController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dirText = default;
    [SerializeField] CarData carData = default; // Need to assign on runtime according to car selected by the user.

    [Header("Events to Subscribe")]
    [SerializeField] Vector2EventChannelSO directionValueEvent = default;
    [SerializeField] BoolEventChannelSO isBreakingValueEvent = default;
    [SerializeField] BoolEventChannelSO isAcceleratingValueEvent = default;

    bool isBreaking, isAccelerating;
    Vector2 steerDirection;
    float currentSteerAngle;
    Rigidbody rb;

    private void OnEnable()
    {
        directionValueEvent.OnVector2ValueRaised += Direction;
        isAcceleratingValueEvent.OnBoolValueRaised += Accelerating;
        isBreakingValueEvent.OnBoolValueRaised += Breaking;
    }
    private void OnDisable()
    {
        directionValueEvent.OnVector2ValueRaised -= Direction;
        isAcceleratingValueEvent.OnBoolValueRaised -= Accelerating;
        isBreakingValueEvent.OnBoolValueRaised -= Breaking;
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = carData.Mass;
    }
    private void FixedUpdate()
    {
        if (isAccelerating)
        {
            ApplyAcceleration(carData.MotorForce);
        }

        if (isBreaking)
        {
            ApplyBreak(carData.BreakForce);
        }

        Steering();

        UpdateVisuals();
    }

    private void ApplyAcceleration(float motorForce)
    {
        carData.FrontLeftWC.motorTorque = motorForce;
        Debug.Log("Torque: "+carData.FrontLeftWC.motorTorque);
        carData.FrontRightWC.motorTorque = motorForce;
    }
    private void ApplyBreak(float breakForce)
    {
        carData.FrontLeftWC.brakeTorque = breakForce;
        carData.FrontRightWC.brakeTorque = breakForce;
        carData.BackLeftWC.brakeTorque = breakForce;
        carData.BackRightWC.brakeTorque = breakForce;
    }

    void Steering()
    {
        currentSteerAngle = carData.MaxSteerAngle * Mathf.Atan(steerDirection.x / steerDirection.y);
        carData.FrontLeftWC.steerAngle = currentSteerAngle;
        carData.FrontRightWC.steerAngle = currentSteerAngle;
    }

    void UpdateVisuals()
    {
        UpdateSingleWheel(carData.FrontLeftWC, carData.FrontLeftWheel);
        UpdateSingleWheel(carData.FrontRightWC, carData.FrontRightWheel);
        UpdateSingleWheel(carData.BackLeftWC, carData.BackLeftWheel);
        UpdateSingleWheel(carData.BackRightWC, carData.BackRightWheel);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        wheelTransform.rotation = rot;
        wheelTransform.position = pos;
    }

    void Direction(Vector2 dir)
    {
        if (dir.y >= 0)
        {
            steerDirection = dir;
        }
        dirText.text = steerDirection.ToString();
    }

    void Accelerating(bool val)
    {
        isAccelerating = val;

        // Stop Acceleratin the Car.
        if (!isAccelerating)
        {
            ApplyAcceleration(0);
        }
    }

    void Breaking(bool val)
    {
        isBreaking = val;

        if (!isBreaking)
        {
            ApplyBreak(0);
        }
    }
}
