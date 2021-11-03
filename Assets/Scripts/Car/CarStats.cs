using UnityEngine;

[CreateAssetMenu(fileName = "New Car Stats",menuName = "Car Stats")]
public class CarStats : ScriptableObject
{
    [SerializeField] GameObject carPrefab = default;
    [SerializeField] int mass = default;
    [SerializeField] int maxHP = default;
    [SerializeField] int maxSpeed = default;
    [SerializeField] int carControl = default;
    [SerializeField] float motorForce = default;
    [SerializeField] float breakForce = default;
    [SerializeField] float maxSteerAngle = default;

    // Getters
    public GameObject CarPrefab => carPrefab;
    public int Mass => mass;
    public int MaxHP => maxHP;
    int MaxSpeed => maxSpeed;
    int CarControl => carControl;
    float MotorForce => motorForce;
    float BreakForce => breakForce;
    float MaxSteerAngle => maxSteerAngle;
}
