using UnityEngine;

[CreateAssetMenu(fileName = "New Car Data",menuName = "Car Data")]
public class CarData : ScriptableObject
{
    [SerializeField] int maxHP = default;
    [SerializeField] int maxSpeed = default;
    [SerializeField] int carControl = default;
    [SerializeField] float motorForce = default;
    [SerializeField] float breakForce = default;
    [SerializeField] float maxSteerAngle = default;

    // Getters
    public int MaxHP => maxHP;
    int MaxSpeed => maxSpeed;
    int CarControl => carControl;
    float MotorForce => motorForce;
    float BreakForce => breakForce;
    float MaxSteerAngle => maxSteerAngle;
}
