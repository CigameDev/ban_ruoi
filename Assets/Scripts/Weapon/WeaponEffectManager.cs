using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponEffectManager : MonoBehaviour
{
    private List<BaseWeapon> listWeapon = new();
    [SerializeField] private Transform objectPool;
    [SerializeField] private GameObject blastWeaponPrefab;
    [SerializeField] private GameObject missileWeaponPrefab;
    [SerializeField] private GameObject orbitWeaponPrefab;
    [SerializeField] private GameObject laserWeaponPrefab;
    // Start is called before the first frame update
    void Start()
    {

    }

    public GameObject SpawnWeapon(WeaponType weapon)
    {
        GameObject gameObj = null;
        switch (weapon)
        {
            case WeaponType.Missile:
                gameObj = Instantiate(missileWeaponPrefab, transform);
                break;
            case WeaponType.Blast:
                gameObj = Instantiate(blastWeaponPrefab, transform);
                break;
            case WeaponType.Circle:
                gameObj = Instantiate(orbitWeaponPrefab, transform);
                break;
            case WeaponType.Laser:
                gameObj = Instantiate(laserWeaponPrefab, transform);
                break;
        }
        return gameObj;
    }

    public void ApplyWeaponEffect<T>(WeaponEffect effect,GameObject gameObj) where T:BaseWeapon
    {
        var weapon = gameObj.GetComponent<T>();
        if(weapon != null)
        {
            weapon.SetWeaponEffect(effect);
            listWeapon.Add(weapon);
            weapon.UpdatePool(objectPool);
        }
    }
}