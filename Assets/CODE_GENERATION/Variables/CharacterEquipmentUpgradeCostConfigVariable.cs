using System.Collections.Generic;
using System.Linq;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class CharacterEquipmentUpgradeCostConfigEvent : UnityEvent<CharacterEquipmentUpgradeCostConfig>
    {
    }

    [CreateAssetMenu(
        fileName = "CharacterEquipmentUpgradeCostConfigVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "CharacterEquipmentUpgradeCostConfig",
        order = 120)]
    public class CharacterEquipmentUpgradeCostConfigVariable : BaseVariable<CharacterEquipmentUpgradeCostConfig,
        CharacterEquipmentUpgradeCostConfigEvent>
    {
        public List<ItemAndQuantity> GetListPrice(CharacterEquipmentItem equipmentItem, int level)
        {
            var upgradeConfig = Value.lstCost.Last(x => x.level <= level);
            List<ItemAndQuantity> lst = new List<ItemAndQuantity>();
            lst.Add(new ItemAndQuantity()
                { item = GameDatabase.Instance.goldItem, amount = upgradeConfig.goldRequired });
            lst.Add(new ItemAndQuantity()
                { item = equipmentItem.characterEquipmentSlot.upgradeMaterial, amount = upgradeConfig.chipsetRequired });
            return lst;
        }
    }
}