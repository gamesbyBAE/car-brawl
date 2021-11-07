using UnityEngine;

public class SpawnInformer : MonoBehaviour
{
    [SerializeField] GOListVariableSO carsList = default;

    [SerializeField] IntEventChannelSO carsListIndex = default;
    [SerializeField] IntEventChannelSO carMaxHP = default;

    void Start()
    {
        carsListIndex.RaiseEvent(UserSelection.Instance.CarIndex);
        carMaxHP.RaiseEvent(carsList.GameObjectList()[UserSelection.Instance.CarIndex].GetComponent<CarData>().CarMaxHP);
    }
}
