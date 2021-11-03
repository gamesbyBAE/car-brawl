using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] float lifeTime = default;
    [SerializeField] StringVariableSO turretTag = default;

    [SerializeField] GameObjectEventChannelSO usedBullet = default;

    private void OnEnable()
    {
        Invoke("DisableBullet", lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(turretTag.StringValue()))
        {
            Debug.Log("Collided with Turret");
            DisableBullet();
        }
    }
    void DisableBullet()
    {
        usedBullet.RaiseEvent(this.gameObject);
    }
}
