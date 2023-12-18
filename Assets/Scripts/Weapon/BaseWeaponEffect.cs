using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeaponEffect : MonoBehaviour
{
    public WeaponEffect weaponEffect;

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }
}
