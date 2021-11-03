using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Fire : MonoBehaviour
{
    [SerializeField] float projectileSpeed = default;
    [SerializeField] GunStats weaponStats = default;

    [Header("Events to Raise")]
    [SerializeField] VoidEventChannelSO getProjectile = default;

    [Header("Events to Subscribe")]
    [SerializeField] BoolEventChannelSO isFiring = default;
    [SerializeField] GameObjectEventChannelSO dequeuedProjectile = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    GameObject projectileGO;
    Vector3 spawnPosition;
    int ammoCount, damageToApply;
    float rand;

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

    private void Awake()
    {
        GameObject gunGO = Instantiate(weaponStats.GunPrefab, transform);
        spawnPosition = gunGO.transform.GetChild(0).gameObject.transform.localPosition;

        waitTime = new WaitForSeconds(this.weaponStats.FireRate);
        ammoCount = weaponStats.MaxAmmo;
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
            if (ammoCount>0)
            {
                getProjectile.RaiseEvent();
                //yield return new WaitUntil(() => projectile != null);

                projectileGO.transform.localPosition = spawnPosition;
                BulletDamageCalculator();
                projectileGO.GetComponent<Rigidbody>().AddForce(Vector3.forward * projectileSpeed, ForceMode.Impulse);
                ammoCount -= 1;
                projectileGO = null;
                yield return waitTime;
            }
            else
            {
                yield return null;
            }
        }
    }

    private void BulletDamageCalculator()
    {
        rand = Random.value;
        if (rand <= (weaponStats.CritChance/100))
        {
            damageToApply = weaponStats.CritDamage;
        }
        else
        {
            damageToApply = weaponStats.Damage;
        }
        projectileGO.GetComponent<BulletBehaviour>().Damage = damageToApply;
    }

    void ReceiveProjectile(GameObject go)
    {
        projectileGO = go;
    }

    void AmmoRefill(int val)
    {
        ammoCount += val;
        if (ammoCount > weaponStats.MaxAmmo)
        {
            ammoCount = weaponStats.MaxAmmo;
        }
    }
}
