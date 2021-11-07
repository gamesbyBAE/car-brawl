using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnInformer : MonoBehaviour
{
    [SerializeField] GOListVariableSO carsList = default;

    [SerializeField] IntEventChannelSO carsListIndex = default;
    [SerializeField] IntEventChannelSO carMaxHP = default;
    [SerializeField] IntEventChannelSO gunsListIndex = default;
    // Start is called before the first frame update

    int selectedCarIndex, selectedGunIndex;

    void Start()
    {
        //Dynamically get these values.
        selectedCarIndex = 0;
        selectedGunIndex = 0;

        carsListIndex.RaiseEvent(UserSelection.Instance.CarIndex);
        carMaxHP.RaiseEvent(carsList.GameObjectList()[UserSelection.Instance.CarIndex].GetComponent<CarData>().CarMaxHP);

        gunsListIndex.RaiseEvent(UserSelection.Instance.Gun1Index);
    }
}
