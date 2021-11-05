using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFire : Fire
{
    [Header("Child Fields")]
    [SerializeField] Transform childPivot = default;
    [SerializeField] int gunStatsToUse = default;

    [Header("Events to Subscribe")]
    [SerializeField] IntEventChannelSO fireRaisedBy = default;

    bool startFiring;
    int childPivotID;
    void Start()
    {
        childPivotID = childPivot.transform.GetInstanceID();
        startFiring = false;
        base.Initialise(gunStatsToUse);
    }
    private void OnEnable()
    {
        fireRaisedBy.OnIntValueRaised += CheckWhoRaisedEvent;
    }

    private void OnDisable()
    {
        fireRaisedBy.OnIntValueRaised -= CheckWhoRaisedEvent;
    }
    void CheckWhoRaisedEvent(int val)
    {
        if (val == childPivotID)
        {
            startFiring = !startFiring;
            base.ToFire(startFiring);
        }
    }

}
