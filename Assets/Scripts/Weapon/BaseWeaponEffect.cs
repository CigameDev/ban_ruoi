using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeaponEffect : MonoBehaviour
{
    public WeaponEffect weaponEffect;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }
}
