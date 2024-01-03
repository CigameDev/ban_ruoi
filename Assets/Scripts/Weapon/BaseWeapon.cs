using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeapon : MonoBehaviour
{
    public CharacterStatComponent owner;
    public CharacterStatComponent weaponStats;
    public WeaponType weaponType = WeaponType.Blast;
    public WeaponEffect weaponEffect;
    public WeaponEffect weaponSideEffect;
    public LayerMask enemyLayer;
    public AbilityItem ability;

    public Transform objectPool;

    public float dmgMultiply;

    public float _Power = 1f;

    public void SetOwner(CharacterStatComponent _owner)
    {
        owner = _owner;
    }

    public virtual void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }


    public void UpdatePool(Transform pool)
    {
        objectPool = pool;
    }

    public void UpdateBaseStats(CharacterStatComponent ownerStats)
    {
        foreach(KeyValuePair<int,CharacterStat> weaponStat in weaponStats.stats)
        {
            if (ownerStats.stats.ContainsKey(weaponStat.Key))
            {
                weaponStat.Value.baseValue = ownerStats.stats[weaponStat.Key].Value;
            }
        }
    }
}
