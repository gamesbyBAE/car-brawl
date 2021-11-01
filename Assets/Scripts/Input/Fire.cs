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
        firingStartedEvent.OnVoidEventRaised += StartFiringBullets;
        firingStoppedEvent.OnVoidEventRaised += StopFiringBullets;
    }
    private void OnDisable()
    {
        firingStartedEvent.OnVoidEventRaised -= StartFiringBullets;
        firingStoppedEvent.OnVoidEventRaised -= StopFiringBullets;
    }

    void StartFiringBullets()
    {
        coroutine = FireBullets();
        StartCoroutine(coroutine);
    }

    IEnumerator FireBullets()
    {
        while (true)
        {
            Debug.Log("Pew Pew");
            yield return waitTime;
        }
    }
    void StopFiringBullets()
    {
        StopCoroutine(coroutine);
    }
}
