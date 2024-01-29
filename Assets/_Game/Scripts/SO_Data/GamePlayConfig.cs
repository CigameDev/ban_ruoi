using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu]
    public class GamePlayConfig : ScriptableObject
    {
     
        public int numberEnemyMustDrop = 30;
        public GameObject prefabItem;

        
        
        [ValueDropdown("GetAllAbilities")]

        public int abilityId;
        
        public float rateDrop;

#if UNITY_EDITOR
        private static IEnumerable GetAllAbilities()
        {
            var lstAbilityies = UnityEditor.AssetDatabase.LoadAssetAtPath<ListAbilities>("Assets/Resources/ListAbilities.asset");
            return lstAbilityies.listAbilities.Where(x => x.id >= 0).Select(x => new ValueDropdownItem(
                $"{x.id} - {x.name}"
                ,x.id
            ));
            return UnityEditor.AssetDatabase.FindAssets("t:ScriptableObject")
                .Select(x => UnityEditor.AssetDatabase.GUIDToAssetPath(x))
                .Select(x => new ValueDropdownItem(x, UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>(x)));
        }
#endif

    }
}