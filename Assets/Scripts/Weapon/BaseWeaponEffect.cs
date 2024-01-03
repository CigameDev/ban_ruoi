using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeaponEffect : MonoBehaviour, IDamager
{
    public WeaponEffect weaponEffect;
    public float _Power;
    public CharacterStatComponent owner;

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }

    public void SetPower(float p)
    {
        _Power = p;
    }

    public void SetOwner(CharacterStatComponent _owner)
    {
        owner = _owner;
    }

    public CharacterStatComponent GetOwner()
    {
        return owner;
    }
}
