using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeaponEffect : MonoBehaviour
{
    public WeaponEffect weaponEffect;
    public float _Power;

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }

    public void SetPower(float p)
    {
        _Power = p;
    }
}
