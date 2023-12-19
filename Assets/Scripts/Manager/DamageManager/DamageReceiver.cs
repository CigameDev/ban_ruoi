using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    public float debuffDmgAmp;
    public float selfDmgReceiveApl;
    public float dmgNegate;
    public float dmgReceive;

    public void UpdateDamageNegate(float dmg)
    {
        dmgNegate += dmg;
    }

    public float GetDamageNegate()
    {
        return Mathf.Max(0.5f, dmgNegate);
    }

    public void UpdateDebuffDmgAmp(float dmg)
    {
        debuffDmgAmp += dmg;
    }

    public void UpdateSelfDmgReceiveApl(float dmg)
    {
        selfDmgReceiveApl += dmg;
    }

    public float CalculateDamage(float inputDamage)
    {
        var totalDamage = inputDamage*(1 + debuffDmgAmp + selfDmgReceiveApl);
        totalDamage *= 1 - dmgNegate;
        return totalDamage;
    }
}
