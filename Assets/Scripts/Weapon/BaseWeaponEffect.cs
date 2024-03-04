using System;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeaponEffect : MonoBehaviour, IDamager
{
    public WeaponEffect weaponEffect;
    public EffectItem effectItem;
    public float _Power;
    public CharacterStatComponent owner;
    public CharacterStatComponent weaponStats;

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

    public void SetWeaponStats(CharacterStatComponent weapon)
    {
        weaponStats = weapon;
    }

    public CharacterStatComponent GetOwner()
    {
        return owner;
    }

    private void Update()
    {
        
    }
}
