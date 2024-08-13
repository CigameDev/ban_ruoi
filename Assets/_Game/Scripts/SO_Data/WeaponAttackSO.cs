using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "WeaponAttackSO", menuName = "ScriptableObjects/WeaponAttackSO")]
    public class WeaponAttackSO : SerializedScriptableObject
    {
        public Dictionary<AbilityShooterItem, AbilityShooterItem> conflictingWeapons;

        public List<int> GetWeaponAbilityIds()
        {
            return conflictingWeapons.Keys.Select(x=>x.idAbility).ToList();
        }

        public bool IsWeaponId(int id)
        {
            List<int> weaponsId = GetWeaponAbilityIds();
            return weaponsId.Contains(id);
        }   
        
        
    }

}