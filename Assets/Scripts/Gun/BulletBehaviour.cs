using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [Tooltip("How long the bullet stays active before it's deactivated.")]
    [SerializeField] float lifeTime = default;

    [SerializeField] StringVariableSO targetTag = default;

    [Header("Events to Raise")]
    [SerializeField] GameObjectEventChannelSO usedBullet = default; //To put back it in the pool.

    public int Damage { get; set; }
    private void OnEnable()
    {
        Invoke("DisableBullet", lifeTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(targetTag.StringValue()))
        {
            collision.gameObject.GetComponent<HP>().ChangeHP(-Damage);
        }
        DisableBullet();
    }
    void DisableBullet()
    {
        usedBullet.RaiseEvent(this.gameObject);
    }
}
