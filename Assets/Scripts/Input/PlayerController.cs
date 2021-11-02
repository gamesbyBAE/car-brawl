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

    private void FixedUpdate()
    {
        if (isAccelerating)
        {
            AccelerateCar();
        }

        if (isBreaking)
        {
            ApplyBreak();
        }

        Steering();

        UpdateVisuals();
    }

    private void AccelerateCar()
    {
        Debug.Log("Inside Accelerate");
        carData.FrontLeftWC.motorTorque = carData.MotorForce;
        carData.FrontRightWC.motorTorque = carData.MotorForce;
        carData.BackLeftWC.motorTorque = carData.MotorForce;
        carData.BackRightWC.motorTorque = carData.MotorForce;
    }
    private void ApplyBreak()
    {
        Debug.Log("Inside Break");
        carData.FrontLeftWC.brakeTorque = carData.BreakForce;
        carData.FrontRightWC.brakeTorque = carData.BreakForce;
        carData.BackLeftWC.brakeTorque = carData.BreakForce;
        carData.BackRightWC.brakeTorque = carData.BreakForce;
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
    }

    void Breaking(bool val)
    {
        isBreaking = val;
    }
}
