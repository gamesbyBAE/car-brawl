using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dirText = default;

    [Header("Events to Subscribe")]
    [SerializeField] Vector2EventChannelSO directionValue = default;
    
    // Start is called before the first frame update
    void Start()
    {
        //inputReader = GetComponent<InputReader>();
        directionValue.OnVector2ValueRaised += Direction;
    }

    private void OnDestroy()
    {
        directionValue.OnVector2ValueRaised -= Direction;
    }
    void Direction(Vector2 dir)
    {
        dirText.text = dir.ToString();
        Debug.Log("Reading Values:" + dir);
    }
}
