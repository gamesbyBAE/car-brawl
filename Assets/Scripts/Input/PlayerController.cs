using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dirText = default;

    [Header("Events to Subscribe")]
    [SerializeField] Vector2EventChannelSO directionValueEvent = default;
    [SerializeField] BoolEventChannelSO isBreakingValueEvent = default;
    [SerializeField] BoolEventChannelSO isAcceleratingValueEvent = default;

    bool isBreaking, isAccelerating;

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
    void Direction(Vector2 dir)
    {
        dirText.text = dir.ToString();
        Debug.Log("Reading Values:" + dir);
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
