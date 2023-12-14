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

    public GameObject SpawnWeapon(WeaponType weapon, AbilityItem ability)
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
                var found = listWeapon.Find(w => w.weaponType == WeaponType.Circle);
                if (found != null)
                {
                    gameObj = found.gameObject;
                    break;
                }
                gameObj = Instantiate(orbitWeaponPrefab, transform);
                
                break;
            case WeaponType.Laser:
                var laser = listWeapon.Find(w => w.weaponType == WeaponType.Laser);
                if (laser != null)
                {
                    gameObj = laser.gameObject;
                    break;
                }
                gameObj = Instantiate(laserWeaponPrefab, transform);
                break;
        }
        if(gameObj.TryGetComponent(out BaseWeapon baseWeapon))
        {
            baseWeapon.ability = ability;
        }
        return gameObj;
    }

    public void ApplyWeaponEffect<T>(WeaponEffect effect,GameObject gameObj) where T:BaseWeapon
    {
        var weapon = gameObj.GetComponent<T>();
        if(weapon != null)
        {
            weapon.SetWeaponEffect(effect);
            if (weapon.weaponType == WeaponType.Circle)
            {
                var found = listWeapon.Find(w => w.weaponType == WeaponType.Circle);
                if(found == null) listWeapon.Add(weapon);
            } else if (weapon.weaponType == WeaponType.Laser)
            {
                var found = listWeapon.Find(w => w.weaponType == WeaponType.Laser);
                if (found == null) listWeapon.Add(weapon);
            } else
            {
                listWeapon.Add(weapon);
            }
            
            weapon.UpdatePool(objectPool);
        }
    }
}