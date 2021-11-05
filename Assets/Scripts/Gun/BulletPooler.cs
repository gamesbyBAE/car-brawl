using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pools bullets, returns a bullet from the pool on request and
/// puts back bullet in pool.
/// </summary>
public class BulletPooler : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab = default;
    [SerializeField] int poolAmount = default;

    [Header("Events to Raise")]
    //[SerializeField] GameObjectEventChannelSO dequeuedBullet = default;

    [Header("Events to Subscribe")]
    //[SerializeField] VoidEventChannelSO getBullet = default;
    [SerializeField] GameObjectEventChannelSO usedBullet = default;

    Queue<GameObject> bulletPool;

    private void OnEnable()
    {
        //getBullet.OnVoidEventRaised += GetFromPool;
        usedBullet.OnGameObjectValueRaised += PutInPool;
    }
    private void OnDisable()
    {
        //getBullet.OnVoidEventRaised -= GetFromPool;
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

    public GameObject GetFromPool()
    {
        // If there's something in the queue, then get that object else instantiate.
        GameObject currentBullet = bulletPool.Count > 0 ? bulletPool.Dequeue() : Instantiate(bulletPrefab, transform);
        currentBullet.SetActive(true);
        //dequeuedBullet.RaiseEvent(currentBullet);
        return currentBullet;
    }

    void PutInPool(GameObject usedBullet)
    {
        usedBullet.SetActive(false);
        bulletPool.Enqueue(usedBullet);
    }
}
