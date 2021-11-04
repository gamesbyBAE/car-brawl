using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnInformer : MonoBehaviour
{
    [SerializeField] IntEventChannelSO carsListIndex = default;
    [SerializeField] IntEventChannelSO gunsListIndex = default;
    // Start is called before the first frame update
    void Start()
    {
        carsListIndex.RaiseEvent(0);
        gunsListIndex.RaiseEvent(0);
    }
}
