using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPooler : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab = default;
    [SerializeField] int poolAmount = default;

    [Header("Events to Raise")]
    [SerializeField] GameObjectEventChannelSO dequeuedBullet = default;

    [Header("Events to Subscribe")]
    [SerializeField] VoidEventChannelSO getBullet = default;
    [SerializeField] GameObjectEventChannelSO usedBullet = default;

    Queue<GameObject> bulletPool;

    private void OnEnable()
    {
        getBullet.OnVoidEventRaised += GetFromPool;
        usedBullet.OnGameObjectValueRaised += PutInPool;
    }
    private void OnDisable()
    {
        getBullet.OnVoidEventRaised -= GetFromPool;
        usedBullet.OnGameObjectValueRaised -= PutInPool;
    }

    private void Awake()
    {
        bulletPool = new Queue<GameObject>();
        for (int i = 0; i < poolAmount; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, transform);
            bullet.SetActive(false);
            bulletPool.Enqueue(bullet);
        }
    }

    void GetFromPool()
    {
        GameObject currentBullet = bulletPool.Count > 0 ? bulletPool.Dequeue() : null;
        if (currentBullet == null)
        {
            currentBullet = Instantiate(bulletPrefab, transform);
        }
        currentBullet.SetActive(true);

        dequeuedBullet.RaiseEvent(currentBullet);
    }

    void PutInPool(GameObject usedBullet)
    {
        usedBullet.SetActive(false);
        bulletPool.Enqueue(usedBullet);
    }
}
