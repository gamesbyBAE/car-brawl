using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    [Header("Events to Subscribe")]
    [SerializeField] BoolEventChannelSO isFiring = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    private void OnEnable()
    {
        isFiring.OnBoolValueRaised += ToFire;
    }
    private void OnDisable()
    {
        isFiring.OnBoolValueRaised -= ToFire;
    }

    private void Start()
    {
        waitTime = new WaitForSeconds(0.1f);
    }

    void ToFire(bool val)
    {
        if (val == true)
        {
            coroutine = FireCoroutine();
            StartCoroutine(coroutine);
        }
        else
        {
            StopCoroutine(coroutine);
        }
    }

    IEnumerator FireCoroutine()
    {
        while (true)
        {
            Debug.Log("Pew Pew");
            yield return waitTime;
        }
    }
}
