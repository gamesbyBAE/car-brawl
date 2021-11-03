using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] float projectileSpeed = default;

    [Header("Events to Raise")]
    [SerializeField] VoidEventChannelSO getProjectile = default;

    [Header("Events to Subscribe")]
    [SerializeField] BoolEventChannelSO isFiring = default;
    [SerializeField] GameObjectEventChannelSO dequeuedProjectile = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    GameObject projectile;

    private void OnEnable()
    {
        isFiring.OnBoolValueRaised += ToFire;
        dequeuedProjectile.OnGameObjectValueRaised += ReceiveProjectile;
    }
    private void OnDisable()
    {
        isFiring.OnBoolValueRaised -= ToFire;
        dequeuedProjectile.OnGameObjectValueRaised -= ReceiveProjectile;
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
            getProjectile.RaiseEvent();
            yield return new WaitUntil(() => projectile != null);
            projectile.GetComponent<Rigidbody>().AddForce(Vector3.forward * projectileSpeed, ForceMode.Impulse);
            projectile = null;

            yield return waitTime;
        }
    }

    void ReceiveProjectile(GameObject go)
    {
        projectile = go;
    }
}
