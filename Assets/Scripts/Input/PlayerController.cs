using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles accelerating, breaking and steering of the car.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] GOListVariableSO carsList = default;

    [Header("Events to Subscribe")]
    [SerializeField] Vector2EventChannelSO directionValueEvent = default;
    [SerializeField] BoolEventChannelSO isBreakingValueEvent = default;
    [SerializeField] BoolEventChannelSO isAcceleratingValueEvent = default;
    [SerializeField] IntEventChannelSO carsListIndex = default;

    CarData carData; // Need to assign on runtime according to car selected by the user.
    bool isBreaking, isAccelerating, isReversing;
    Vector2 steerDirection;
    float currentSteerAngle, wheelRadius;
    Rigidbody rb;
    BoxCollider boxCollider;

    private void OnEnable()
    {
        directionValueEvent.OnVector2ValueRaised += Direction;
        isAcceleratingValueEvent.OnBoolValueRaised += Accelerating;
        isBreakingValueEvent.OnBoolValueRaised += Breaking;
        carsListIndex.OnIntValueRaised += InitialiseValues;
    }
    private void OnDisable()
    {
        directionValueEvent.OnVector2ValueRaised -= Direction;
        isAcceleratingValueEvent.OnBoolValueRaised -= Accelerating;
        isBreakingValueEvent.OnBoolValueRaised -= Breaking;
        carsListIndex.OnIntValueRaised -= InitialiseValues;
    }
    /*private void Start()
    {
        GameObject carGO = Instantiate(carsList.GameObjectList()[0], transform); //TO-DO: Assign dynamically later
        carData = carGO.GetComponent<CarData>();

        rb = GetComponent<Rigidbody>();
        rb.mass = carData.Mass;

        wheelRadius = carData.BackLeftWC.radius;

        //Replicates the box collider of the car model
        //and disables from the car.
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.size = carData.CarCollider.size;
        boxCollider.center = carData.CarCollider.center;
        carData.CarCollider.enabled = false;
    }*/
    void InitialiseValues(int val)
    {
        GameObject carGO = Instantiate(carsList.GameObjectList()[val], transform);
        carGO.SetActive(true);
        carData = carGO.GetComponent<CarData>();

        rb = GetComponent<Rigidbody>();
        rb.mass = carData.Mass;
        rb.centerOfMass = Vector3.zero;

        wheelRadius = carData.BackLeftWC.radius;

        //Replicates the box collider of the car model
        //and disables from the car.
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.size = carData.CarCollider.size;
        boxCollider.center = carData.CarCollider.center;
        carData.CarCollider.enabled = false;
    }

    private void FixedUpdate()
    {
        if (carData)
        {
            if ((isAccelerating) && (CurrentSpeed() < carData.MaxSpeed)) //Speed = Circumference * RPM
            {
                ApplyAcceleration(carData.MotorForce);
            }

            if (isBreaking)
            {
                ApplyBreak(carData.BreakForce);
            }

            if (isReversing)
            {
                ApplyReversing(-carData.ReverseForce);
            }

            Steering();

            UpdateVisuals();
        }
    }

    private void ApplyAcceleration(float motorForce)
    {
        carData.FrontLeftWC.motorTorque = motorForce;
        carData.FrontRightWC.motorTorque = motorForce;
    }
    private void ApplyBreak(float breakForce)
    {
        carData.FrontLeftWC.brakeTorque = breakForce;
        carData.FrontRightWC.brakeTorque = breakForce;
        carData.BackLeftWC.brakeTorque = breakForce;
        carData.BackRightWC.brakeTorque = breakForce;
    }

    void ApplyReversing(float reverseForce)
    {
        carData.FrontLeftWC.motorTorque = reverseForce;
        carData.FrontRightWC.motorTorque = reverseForce;
        carData.BackLeftWC.motorTorque = reverseForce;
        carData.BackRightWC.motorTorque = reverseForce;
    }
    void Steering()
    {
        currentSteerAngle = carData.MaxSteerAngle * Mathf.Atan2(steerDirection.x, steerDirection.y);
        carData.FrontLeftWC.steerAngle = currentSteerAngle;
        carData.FrontRightWC.steerAngle = currentSteerAngle;
    }

    // Rotates the wheel meshes and turns accordingly.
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
        // Converting the negative value to positive since we don't want the tire
        // to overshoot maxSteerAngle & suddenly face opposite direction when
        // the joystick is pulled down.
        if (dir.y < 0)
        {
            dir.x = dir.x < 0 ? -1 : 1;
            dir.y = -dir.y;
        }

        steerDirection = dir;
    }

    void Accelerating(bool val)
    {
        isAccelerating = val;

        // Stop Accelerating the Car.
        if (!isAccelerating)
        {
            ApplyAcceleration(0);
        }
    }

    // Handles breaking or reversing according to the button press and speed of the car.
    void Breaking(bool val)
    {
        if (val)
        {
            if (CurrentSpeed() > 0)
            {
                isBreaking = true;
            }
            else if (CurrentSpeed() <= 0)
            {
                isReversing = true;
            }
        }
        else if (!val)
        {
            if (isBreaking)
            {
                isBreaking = false;
                ApplyBreak(0);
            }
            else if (isReversing)
            {
                isReversing = false;
                ApplyReversing(0);
            }
        }
    }
    
    float CurrentSpeed()
    {
        return 2 * Mathf.PI * wheelRadius * carData.BackLeftWC.rpm;
    }
}
