using UnityEngine;

public class DamageReciver2 : MonoBehaviour, IDamageReciver
{
    public IDestroyable myTarget;

    protected virtual void Start()
    {
        myTarget = GetComponent<IDestroyable>();
    }

    public virtual void Damage(float dmg, int fromWhom = 0)
    {
        Debug.Log("DamageReciver2.Damage: dmg=" + dmg + ", fromWhom=" + fromWhom + ", target=" + gameObject.name);
        if (myTarget != null)
        {
            myTarget.ApplyDamage(dmg, fromWhom);
        }
    }

    public virtual void Heal(float val)
    {
        if (myTarget != null)
        {
            myTarget.ApplyHeal(val);
        }
    }

    public virtual void ApplyHealingFromGun(float amount)
    {
        CharacterMotor motor = GetComponentInParent<CharacterMotor>();
        if (motor != null && motor.playerInfo != null)
        {
            if (motor.playerInfo.hitPoints >= 150f)
            {
                return;
            }

            float finalHeal = amount;
            if (motor.playerInfo.hitPoints + amount > 100f)
            {
                finalHeal = -150f - motor.playerInfo.hitPoints;
            }

            Heal(finalHeal);

            if (HipPointsWidget.instance != null)
            {
                HipPointsWidget.instance.UpdateHP(motor.playerInfo.hitPoints);
            }
        }
    }
}