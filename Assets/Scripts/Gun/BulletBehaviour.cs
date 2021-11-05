using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] float lifeTime = default;
    [SerializeField] StringVariableSO targetTag = default;

    [Header("Events to Raise")]
    [SerializeField] GameObjectEventChannelSO usedBullet = default;

    public int Damage { get; set; }
    private void OnEnable()
    {
        Invoke("DisableBullet", lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag.StringValue()))
        {
            other.GetComponent<HP>().ChangeHP(-Damage);
        }
        DisableBullet();
    }
    void DisableBullet()
    {
        usedBullet.RaiseEvent(this.gameObject);
    }
}
