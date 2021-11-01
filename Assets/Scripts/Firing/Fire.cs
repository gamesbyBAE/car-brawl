using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    [Header("Events to Subscribe")]
    [SerializeField] VoidEventChannelSO firingStartedEvent = default;
    [SerializeField] VoidEventChannelSO firingStoppedEvent = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    private void Start()
    {
        waitTime = new WaitForSeconds(0.1f);
    }
    private void OnEnable()
    {
        firingStartedEvent.OnVoidEventRaised += StartFiring;
        firingStoppedEvent.OnVoidEventRaised += StopFiring;
    }
    private void OnDisable()
    {
        firingStartedEvent.OnVoidEventRaised -= StartFiring;
        firingStoppedEvent.OnVoidEventRaised -= StopFiring;
    }

    void StartFiring()
    {
        coroutine = FireCoroutine();
        StartCoroutine(coroutine);
    }

    IEnumerator FireCoroutine()
    {
        while (true)
        {
            Debug.Log("Pew Pew");
            yield return waitTime;
        }
    }
    void StopFiring()
    {
        StopCoroutine(coroutine);
    }
}
