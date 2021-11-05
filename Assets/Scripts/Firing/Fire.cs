using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Fire : MonoBehaviour
{
    [SerializeField] float projectileSpeed = default;
    [SerializeField] StringVariableSO playerBulletTag = default;
    [SerializeField] BulletPooler pool = default;
    [SerializeReference] GunStatsListVariableSO gunsList = default;

    //[SerializeField] GunStats weaponStats = default;

    [Header("Events to Raise")]
    //[SerializeField] VoidEventChannelSO getProjectile = default;

    [Header("Events to Subscribe")]
    [SerializeField] BoolEventChannelSO isFiring = default;
    [SerializeField] GameObjectEventChannelSO dequeuedProjectile = default;
    [SerializeField] IntEventChannelSO gunsListIndex = default;

    IEnumerator coroutine;
    WaitForSeconds waitTime;

    GameObject projectileGO;
    Transform bulletSpawnPosition;
    int ammoCount, damageToApply;

    public int CurrentGunIndex {get;set;}

    private void OnEnable()
    {
        if (isFiring != null)
        {
            isFiring.OnBoolValueRaised += ToFire;
        }
        //dequeuedProjectile.OnGameObjectValueRaised += ReceiveProjectile;

        if (gunsListIndex != null)
        {
            gunsListIndex.OnIntValueRaised += Initialise;
        }
    }
    private void OnDisable()
    {
        if (isFiring != null)
        {
            isFiring.OnBoolValueRaised -= ToFire;
        }
        //dequeuedProjectile.OnGameObjectValueRaised -= ReceiveProjectile;
        if (gunsListIndex != null)
        {
            gunsListIndex.OnIntValueRaised -= Initialise;
        }
    }

    protected void Initialise(int val)
    {
        CurrentGunIndex = val;

        bulletSpawnPosition = gunsList.GunStatsList()[CurrentGunIndex].GunPrefab.transform.GetChild(0).gameObject.transform;

        //Simple unitary method to convert given firerate(bullets per minute) to
        //after how many seconds of pause/suspension of the method next bullet can be fired.
        waitTime = new WaitForSeconds(60/gunsList.GunStatsList()[CurrentGunIndex].FireRate);

        ammoCount = gunsList.GunStatsList()[CurrentGunIndex].MaxAmmo;
    }

    protected void ToFire(bool val)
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
                //getProjectile.RaiseEvent();
                projectileGO = pool.GetFromPool();
                //yield return new WaitUntil(() => projectileGO != null);
                BulletDamageCalculator();

                projectileGO.transform.position = transform.TransformPoint(bulletSpawnPosition.localPosition); // Test with Enemy shooting.
                projectileGO.transform.localRotation = Quaternion.Euler(90, 0, 0); //x = 90 because prefab's original x-value of Rotation is 90.
                Rigidbody projectileRB = projectileGO.GetComponent<Rigidbody>();
                projectileRB.velocity = Vector3.zero;
                projectileRB.AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);

                if (playerBulletTag != null && projectileRB.CompareTag(playerBulletTag.StringValue()))
                {
                    ammoCount -= 1;
                }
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
        if (Random.value <= (gunsList.GunStatsList()[CurrentGunIndex].CritChance/100)) // Values between 0 & 1(inclusive).
        {
            damageToApply = gunsList.GunStatsList()[CurrentGunIndex].CritDamage;
        }
        else
        {
            damageToApply = gunsList.GunStatsList()[CurrentGunIndex].Damage;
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
        Mathf.Clamp(ammoCount, val, gunsList.GunStatsList()[CurrentGunIndex].MaxAmmo); //Test this way.

        /*if (ammoCount > gunsList.GunStatsList()[currentGunIndex].MaxAmmo)
        {
            ammoCount = gunsList.GunStatsList()[currentGunIndex].MaxAmmo;
        }*/
    }
}
