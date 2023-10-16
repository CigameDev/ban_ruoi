using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastEffect : MonoBehaviour
{
    public WeaponEffect weaponEffect;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }
}
