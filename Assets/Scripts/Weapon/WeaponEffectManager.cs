using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponEffectManager : MonoBehaviour
{
    private List<BaseWeapon> listWeapon;
    [SerializeField] private Transform objectPool;
    [SerializeField] private GameObject blastWeaponPrefab;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void ApplyBlastEffect(WeaponEffect effect)
    {
        var blastObj = Instantiate(blastWeaponPrefab, transform);
        var blastWeapon = blastObj.GetComponent<BlastWeapon>();
        if (blastWeapon != null)
        {
            blastWeapon.SetWeaponEffect(effect);
            //listWeapon.Add(blastWeapon);
            blastWeapon.UpdatePool(objectPool);
        }
    }
}