using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarStatsVisualiser : MonoBehaviour
{
    [SerializeField] GOListVariableSO carsList = default;

    [Header("Upper Bounds")]
    [SerializeField] int maxHPValue = default;
    [SerializeField] int maxSpeedValue = default;
    [SerializeField] int maxControlValue = default;

    [Header("Fill Images")]
    [SerializeField] Image hpFillImage = default;
    [SerializeField] Image speedFillImage = default;
    [SerializeField] Image controlFillImage = default;

    [Header("Events to Subscribe")]
    [SerializeField] IntEventChannelSO carIndexEvent = default;

    private void OnEnable()
    {
        carIndexEvent.OnIntValueRaised += UpdateInfo;
        UpdateInfo(UserSelection.Instance.CarIndex);
    }
    private void OnDisable()
    {
        carIndexEvent.OnIntValueRaised += UpdateInfo;
    }
    private void UpdateInfo(int arg0)
    {
        CarData currentCar = carsList.GameObjectList()[arg0].GetComponent<CarData>();
        hpFillImage.fillAmount = (float)currentCar.CarMaxHP / maxHPValue;
    }
}
