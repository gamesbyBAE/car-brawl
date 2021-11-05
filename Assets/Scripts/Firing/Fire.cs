using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Fire : MonoBehaviour
{
    [SerializeField] float projectileSpeed = default;
    [SerializeReference] GunStatsListVariableSO gunsList = default;

    //[SerializeField] GunStats weaponStats = default;

    [Header("Events to Raise")]
    [SerializeField] VoidEventChannelSO getProjectile = default;

    [Header("Events to Subscribe")]
    [SerializeField] BoolEventChannelSO isFiring = default;
    [SerializeField] GameObjectEventChannelSO dequeuedProjectile = default;
    [SerializeField] IntEventChannelSO gunsListIndex = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    GameObject projectileGO;
    Transform bulletSpawnPosition;
    int ammoCount, damageToApply, currentGunIndex;

    private void OnEnable()
    {
        isFiring.OnBoolValueRaised += ToFire;
        dequeuedProjectile.OnGameObjectValueRaised += ReceiveProjectile;
        gunsListIndex.OnIntValueRaised += Initialise;
    }
    private void OnDisable()
    {
        isFiring.OnBoolValueRaised -= ToFire;
        dequeuedProjectile.OnGameObjectValueRaised -= ReceiveProjectile;
        gunsListIndex.OnIntValueRaised -= Initialise;
    }

    void Initialise(int val)
    {
        currentGunIndex = val;

        bulletSpawnPosition = gunsList.GunStatsList()[currentGunIndex].GunPrefab.transform.GetChild(0).gameObject.transform;

        //Simple unitary method to convert given firerate(bullets per minute) to
        //after how many seconds of pause/suspension of the method next bullet can be fired.
        waitTime = new WaitForSeconds(60/gunsList.GunStatsList()[currentGunIndex].FireRate);

        ammoCount = gunsList.GunStatsList()[currentGunIndex].MaxAmmo;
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
            if (ammoCount > 0)
            {
                getProjectile.RaiseEvent();
                //yield return new WaitUntil(() => projectile != null);

                BulletDamageCalculator();

                projectileGO.transform.position = transform.TransformPoint(bulletSpawnPosition.localPosition); // Test with Enemy shooting.
                projectileGO.transform.localRotation = Quaternion.Euler(90, 0, 0); //x = 90 because prefab's original x-value of Rotation is 90. 
                projectileGO.GetComponent<Rigidbody>().velocity = Vector3.zero;
                projectileGO.GetComponent<Rigidbody>().AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);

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
        if (Random.value <= (gunsList.GunStatsList()[currentGunIndex].CritChance/100)) // Values between 0 & 1(inclusive).
        {
            damageToApply = gunsList.GunStatsList()[currentGunIndex].CritDamage;
        }
        else
        {
            damageToApply = gunsList.GunStatsList()[currentGunIndex].Damage;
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
        Mathf.Clamp(ammoCount, val, gunsList.GunStatsList()[currentGunIndex].MaxAmmo); //Test this way.

        /*if (ammoCount > gunsList.GunStatsList()[currentGunIndex].MaxAmmo)
        {
            ammoCount = gunsList.GunStatsList()[currentGunIndex].MaxAmmo;
        }*/
    }
}
