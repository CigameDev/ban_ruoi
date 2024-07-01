using System;
using System.Collections;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class PlayerDataEvent : UnityEvent<PlayerData>
    {
    }

    [CreateAssetMenu(
        fileName = "PlayerDataVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "DataSO/PlayerData",
        order = 120)]
    public class PlayerDataVariable : BaseVariable<PlayerData, PlayerDataEvent>
    {
        public LongVariable gemVariable;
        public LongVariable coinVariable;
        public IntVariable energyVariable;
        
        
        public void ClearSaveGame()
        {
            if(GameServiceManager.Instance != null) GameServiceManager.Instance.isResumeGame = false;
            Value.saveLevelData = null;
            Raise();
        }

        public void SaveBattleData(SaveLevelData saveLevelData)
        {
            Value.saveLevelData = (SaveLevelData)SerializationUtility.CreateCopy(saveLevelData);
            Raise();
        }

        

        public override void Raise()
        {
            LoadVariableValue();
            base.Raise();
        }

        [Button]
        public void SaveIfDirty()
        {
            if (isDirty)
            {
                Raise();
                isDirty = false;
            }
        }

        private bool isDirty;

        public bool IsDirty
        {
            get { return isDirty; }
            set { isDirty = value; }
        }

        public void MarkDirty()
        {
            isDirty = true;
        }

        public SaveLevelData LoadBattleData()
        {
            return (SaveLevelData)SerializationUtility.CreateCopy(Value.saveLevelData);
        }
        
        private void OnEnable()
        {
            Inventory.onInventoryChangeEvent += OnInventoryChanged;
            LoadVariableValue();
        }

        private void OnDisable()
        {
            Inventory.onInventoryChangeEvent -= OnInventoryChanged;
        }
        
        private void LoadVariableValue()
        {
            if (coinVariable != null)
            {
                coinVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.goldItem);
            }

            if (gemVariable != null)
            {
                gemVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.gemItem);
            }

            if (energyVariable != null)
            {
                energyVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.energyItem);
            }
        }

        private void OnInventoryChanged(BehaviorInventoryEvent info)
        {
            if (info.inventory == Value.Inventory)
            {
                if (info.currentSlot.GetItem() == GameDatabase.Instance.energyItem)
                {
                    // if (info.previousQuantity == GameDatabase.Instance.energyMax)
                    // {
                    //     //when deduct memory time to start calculate
                    //     Debug.Log($"Calculate Energy OnInventoryChanged ");
                    //     Value.energyMemoryTime = TimeManager.UtcNow;
                    // }

                    energyVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.energyItem);
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.goldItem)
                {
                    // var dif = info.currentSlot.quantity - info.previousQuantity;
                    // if (dif > 0)
                    // {
                    //     Value.coinEarn += dif;
                    // }else if (dif < 0)
                    // {
                    //     Value.coinSpent -= dif;
                    // }
                    coinVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.goldItem);
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.gemItem)
                {
                    gemVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.gemItem);
                }
            }
        }
        
        public long AddCoin(int amount)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.goldItem, amount);
            IsDirty = true;
            return coinVariable.Value;
        }

        public long AddGem(int amount)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.gemItem, amount);
            IsDirty = true;
            return gemVariable.Value;
        }

        public long AddEnergy(int amountEnergy)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.energyItem, amountEnergy);
            return energyVariable.Value;
        }
        
        
        
#if UNITY_EDITOR
        [ValueDropdown("GetAllItems")] [FoldoutGroup("dev")]
        public string itemAdd;

        private static IEnumerable GetAllItems()
        {
            return GameDatabase.Instance.items.Select(x => new ValueDropdownItem(x.ID, x.ID));
        }

        [Button]
        [FoldoutGroup("dev")]
        private void AddItem()
        {
            if (string.IsNullOrWhiteSpace(itemAdd)) return;
            var item = GameDatabase.Instance.GetItem<BaseItem>(itemAdd);
            if (item != null)
            {
                Value.Inventory.AddItem(item, 1);
            }
        }

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")]
        [ES3NonSerializable]
        public CharacterEquipmentItem equipmentItemAdd;

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")]
        [ES3NonSerializable]
        public ItemRarity equipmentRarity;

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")] [MinValue(1)] [MaxValue(160)]
        [ES3NonSerializable]
        public int level = 1;

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")]
        [ES3NonSerializable]
        public bool isEquip;

        [FoldoutGroup("dev")]
        [BoxGroup("dev/Equipment")]
        [Button]
        private void AddEquipment()
        {
            if (equipmentItemAdd == null || equipmentRarity == null)
            {
                EditorUtility.DisplayDialog("Add Equipment Failed",
                    $"Field Required missing", "OK");
                return;
            }

            if (isEquip)
            {
                foreach (var slot in Value.Inventory.GetItems<CharacterEquipmentItem>())
                {
                    if ((slot.GetItem() as CharacterEquipmentItem)?.characterEquipmentSlot ==
                        equipmentItemAdd.characterEquipmentSlot)
                    {
                        if ((slot.dataExtend is ItemInstance data) && data.isEquip)
                        {
                            data.isEquip = false;
                        }
                    }
                }
            }

            Value.Inventory.AddItem(equipmentItemAdd, 1, new ItemInstance()
            {
                rarity = equipmentRarity.ID,
                isEquip = isEquip,
                levelItem = level
            });
            EditorUtility.DisplayDialog("Add Equipment Success",
                $"Add Equipment: {equipmentItemAdd.ID}\r\nRarity: {equipmentRarity.ID}:\r\nEquip: {isEquip}", "OK");
        }
#endif
    }
}