using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tracks player when in range and raises an Int event with it's InstanceID as argument
/// for EnemyFire class to know it is raised by it's detector(child).
/// </summary>
public class TrackPlayer : MonoBehaviour
{
    [SerializeField] StringVariableSO playerTag = default;

    [SerializeField] IntEventChannelSO thisInstanceID = default;

    bool trackPlayer;
    GameObject playerGO;
    int instanceID;

    private void Start()
    {
        trackPlayer = false;
        playerGO = null;
        instanceID = transform.GetInstanceID();
    }

    private void Update()
    {
        if (trackPlayer)
        {
            this.transform.LookAt(playerGO.transform);
        }    
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag.StringValue()))
        {
            if (playerGO == null)
            {
                playerGO = other.gameObject;
            }

            trackPlayer = true;
            thisInstanceID.RaiseEvent(instanceID);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag.StringValue()))
        {
            trackPlayer = false;
            thisInstanceID.RaiseEvent(instanceID);
        }
    }
}
