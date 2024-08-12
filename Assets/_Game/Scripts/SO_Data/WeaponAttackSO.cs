using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "WeaponAttackSO", menuName = "ScriptableObjects/WeaponAttackSO")]
    public class WeaponAttackSO : ScriptableObject
    {
        public List<AbilityShooterItem> list;
        public AbilityShooterItem phoenixGun, spread,cresendalBlade;

        public List<int> GetWeaponAbilityIds()
        {
            return list.Select(x => x.idAbility).ToList();
        }
    }

}