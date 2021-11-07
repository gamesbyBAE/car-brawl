using UnityEngine;
using TMPro;

public class AmmoTracker : MonoBehaviour
{
    [SerializeField] GunStatsListVariableSO gunsList = default;
    [SerializeField] bool isGun1 = default; 

    [Header("Events to Subscribe")]
    [SerializeField] IntEventChannelSO ammoCount = default;

    TextMeshProUGUI ammoText;

    private void Start()
    {
        ammoText = GetComponent<TextMeshProUGUI>();

        if (isGun1)
        {
            ammoText.SetText("{0}/{1}", gunsList.GunStatsList()[UserSelection.Instance.Gun1Index].MaxAmmo, gunsList.GunStatsList()[UserSelection.Instance.Gun1Index].MaxAmmo);
            ToTrack(true);
        }
        else
        {
            ammoText.SetText("{0}/{1}", gunsList.GunStatsList()[UserSelection.Instance.Gun2Index].MaxAmmo, gunsList.GunStatsList()[UserSelection.Instance.Gun2Index].MaxAmmo);
        }
    }
    public void ToTrack(bool val)
    {
        if (val)
        {
            ammoCount.OnIntValueRaised += UpdateText;
        }
        else
        {
            ammoCount.OnIntValueRaised -= UpdateText;
        }
    }

    void UpdateText(int val)
    {
        if (isGun1)
        {
            ammoText.SetText("{0}/{1}", val, gunsList.GunStatsList()[UserSelection.Instance.Gun1Index].MaxAmmo);
        }
        else
        {
            ammoText.SetText("{0}/{1}", val, gunsList.GunStatsList()[UserSelection.Instance.Gun2Index].MaxAmmo);
        }
    }
}
