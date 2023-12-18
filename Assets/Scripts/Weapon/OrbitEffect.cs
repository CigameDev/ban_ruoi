using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitEffect : BaseWeaponEffect
{
    private BaseWeapon baseWeapon;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public BaseWeapon GetBaseWeapon()
    {
        if(baseWeapon == null)
        {
            baseWeapon = UbhUtil.FindInParents<BaseWeapon>(gameObject);
        }
        
        return baseWeapon;
    }
}
