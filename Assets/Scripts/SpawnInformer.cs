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

        carsListIndex.RaiseEvent(selectedCarIndex);
        carMaxHP.RaiseEvent(carsList.GameObjectList()[selectedCarIndex].GetComponent<CarData>().CarMaxHP);

        gunsListIndex.RaiseEvent(selectedGunIndex);
    }
}
