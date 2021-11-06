using UnityEngine;

/// <summary>
/// Disabled the Drop game object when collides
/// with the Player game object.
/// </summary>
public class DropDisabler : MonoBehaviour
{
    [SerializeField] StringVariableSO playerTag = default;

    [Header("Events to Raise")]
    [SerializeField] GameObjectEventChannelSO usedAbility = default; //To put it back in the pool.

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(playerTag.StringValue()))
        {
            usedAbility.RaiseEvent(this.gameObject);
        }
    }
}
