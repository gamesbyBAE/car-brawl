using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserSelection : GenericSingletonClass<UserSelection>
{

    [Header("Events to Subscribe")]
    [SerializeField] IntEventChannelSO carIndexEvent = default;
    [SerializeField] IntEventChannelSO gun1IndexEvent = default;
    [SerializeField] IntEventChannelSO gun2IndexEvent = default;

    int carIndex;
    public int CarIndex => carIndex;

    int gun1Index; 
    public int Gun1Index => gun1Index;

    int gun2Index;
    public int Gun2Index => gun2Index;

    private void OnEnable()
    {
        carIndexEvent.OnIntValueRaised += SetCarIndex;
        gun1IndexEvent.OnIntValueRaised += SetGun1Index;
        gun2IndexEvent.OnIntValueRaised += SetGun2Index;
    }
    private void OnDisable()
    {
        carIndexEvent.OnIntValueRaised -= SetCarIndex;
        gun1IndexEvent.OnIntValueRaised -= SetGun1Index;
        gun2IndexEvent.OnIntValueRaised -= SetGun2Index;
    }
    private void Start()
    {
        carIndex = 0;
        gun1Index = 0;
        gun2Index = 0;
    }
    private void SetCarIndex(int arg0)
    {
        carIndex = arg0;
    }
    private void SetGun1Index(int arg0)
    {
        gun1Index = arg0;
    }private void SetGun2Index(int arg0)
    {
        gun2Index = arg0;
    }
}
