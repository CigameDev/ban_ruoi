using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeapon : MonoBehaviour
{
    public WeaponType weaponType = WeaponType.Blast;
    public WeaponEffect weaponEffect;
    public WeaponEffect weaponSideEffect;
    public LayerMask enemyLayer;

    public Transform objectPool;

    public virtual void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }


    public void UpdatePool(Transform pool)
    {
        objectPool = pool;
    }
}
