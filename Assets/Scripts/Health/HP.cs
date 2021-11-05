using UnityEngine;

public class HP : MonoBehaviour
{
    [SerializeField] VoidEventChannelSO informDeath = default;
    public int MaxHP { get; set; }
    public int CurrentHP { get; set; }

    public virtual void Start()
    {
        CurrentHP = MaxHP;
    }

    public virtual void ChangeHP(int val)
    {
        CurrentHP += val;
        if (CurrentHP > MaxHP)
        {
            CurrentHP = MaxHP;
        }
        else if (CurrentHP <= 0)
        {
            informDeath.RaiseEvent();
            this.gameObject.SetActive(false);
        }
    }
}
