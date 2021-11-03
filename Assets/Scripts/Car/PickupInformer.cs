using UnityEngine;

/// <summary>
/// Raises various events according to the respective pickups picked up
/// by the Player GO.
/// </summary>
public class PickupInformer : MonoBehaviour
{
    [Header("Tags")]
    [SerializeField] StringVariableSO smallAmmoTag = default;
    [SerializeField] StringVariableSO largeAmmoTag = default;
    [SerializeField] StringVariableSO smallHealthTag = default;
    [SerializeField] StringVariableSO largeHealthTag = default;

    [Header("Events to Raise")]
    [SerializeField] IntEventChannelSO smallAmmoPackEvent = default;
    [SerializeField] IntEventChannelSO largeAmmoPackEvent = default;
    [SerializeField] IntEventChannelSO smallHealthPackEvent = default;
    [SerializeField] IntEventChannelSO largeHealthPackEvent = default;

    [Header("Values to Raise with Events")]
    [SerializeField] int smallAmmoAmount = default;
    [SerializeField] int largeAmmoAmount = default;
    [SerializeField] int smallHealthAmount = default;
    [SerializeField] int largeHealthAmount = default;

    private void OnCollisionEnter(Collision collision)
    {
        //Small Ammo Pack
        if (collision.gameObject.CompareTag(smallAmmoTag.StringValue()))
        {
            smallAmmoPackEvent.RaiseEvent(smallAmmoAmount);
        }
        //Large Ammo Pack
        else if (collision.gameObject.CompareTag(largeAmmoTag.StringValue()))
        {
            largeAmmoPackEvent.RaiseEvent(largeAmmoAmount);
        }
        //Small HP Pack
        else if (collision.gameObject.CompareTag(smallHealthTag.StringValue()))
        {
            smallHealthPackEvent.RaiseEvent(smallHealthAmount);
        }
        //Large HP Pack
        else if (collision.gameObject.CompareTag(largeHealthTag.StringValue()))
        {
            largeHealthPackEvent.RaiseEvent(largeHealthAmount);
        }
    }
}
