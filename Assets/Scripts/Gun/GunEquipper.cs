using UnityEngine;

public class GunEquipper : MonoBehaviour
{
    [SerializeField] GOListVariableSO carsList = default;
    [SerializeField] GunStatsListVariableSO gunsList = default;

    [SerializeField] IntEventChannelSO carsListIndex = default;
    [SerializeField] IntEventChannelSO gunsListIndex = default;

    void OnEnable()
    {
        carsListIndex.OnIntValueRaised += Position;
        gunsListIndex.OnIntValueRaised += SpawnGun;
    }
    private void OnDisable()
    {
        carsListIndex.OnIntValueRaised -= Position;
        gunsListIndex.OnIntValueRaised -= SpawnGun;
    }

    // Changes the position of this game object according to the mount position of respective cars.
    void Position(int val)
    {
        this.transform.localPosition = carsList.GameObjectList()[val].GetComponent<CarData>().GunMountPosition;
    }

    void SpawnGun(int val)
    {
        Instantiate(gunsList.GunStatsList()[val].GunPrefab, transform);
    }
}
