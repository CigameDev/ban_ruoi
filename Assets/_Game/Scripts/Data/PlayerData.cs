using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Equipment;
using SpaceShip.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.UI;

namespace SpaceShip.Data
{
    [Serializable]
    public class PlayerData
    {
        public DataSaveMap dataMap;
        public DataTalentTree dataTalent;
        public DataCurrency dataCurrency;

        public SaveLevelData saveLevelData;
        public ChapterRewardSave chapterRewardSave;
        public long energyMemoryTime;
        public bool allowRevive;

        public IdleRewardDataSave idleRewards;
        public IapPackDataSave iapPackDataSave;
        public StarterPackDataSave starterPackDataSave;
        public GemShopDataSave gemShopDataSave;
        public DataResetGoldShop dataResetGoldShop;
        public SaveInfoEnergy saveInfoEnergy;
        public DataSaveIdleReward dataSaveIdleReward;

        public Inventory Inventory
        {
            get
            {
                if (inventory == null)
                {
                    inventory = new Inventory();
                }

                return inventory;
            }
        }

        internal bool IsHasLastSaved()
        {
            return !(saveLevelData == null || saveLevelData.mapId <= 0 || saveLevelData.isRevivePopup);
        }


        public Inventory inventory;

        public ChapterRewardSave ChapterRewardSave
        {
            get
            {
                if (chapterRewardSave == null)
                {
                    chapterRewardSave = new ChapterRewardSave();
                }

                return chapterRewardSave;
            }
            set { chapterRewardSave = value; }
        }

        public StarterPackDataSave StarterPackDataSave
        {
            get
            {
                if (starterPackDataSave == null)
                {
                    starterPackDataSave = new StarterPackDataSave();
                }

                return starterPackDataSave;
            }
            set { starterPackDataSave = value; }
        }

        public GemShopDataSave GemShopDataSave
        {
            get
            {
                if (gemShopDataSave == null)
                {
                    gemShopDataSave = new GemShopDataSave();
                }

                return gemShopDataSave;
            }
            set { gemShopDataSave = value; }
        }

        public List<string> unlockedFeatures;

        public List<string> UnlockedFeatures
        {
            get
            {
                if (unlockedFeatures == null)
                {
                    unlockedFeatures = new List<string>();
                }

                return unlockedFeatures;
            }
        }

        public List<string> doneTuts;

        public List<string> DoneTuts
        {
            get
            {
                if (doneTuts == null)
                {
                    doneTuts = new List<string>();
                }

                return doneTuts;
            }
        }

        public IapPackDataSave IapPackDataSave
        {
            get
            {
                if (iapPackDataSave == null)
                {
                    iapPackDataSave = new IapPackDataSave();
                }

                return iapPackDataSave;
            }
            set { iapPackDataSave = value; }
        }

        public DataResetGoldShop DataResetGoldShop
        {
            get
            {

                if(dataResetGoldShop == null)
                {
                    dataResetGoldShop = new DataResetGoldShop();
                }    
                return dataResetGoldShop;
            }
            set { dataResetGoldShop = value; }
        }    



        public SaveInfoEnergy SaveInfoEnergy
        {
            get
            {
                if (saveInfoEnergy == null)
                {
                    saveInfoEnergy = new SaveInfoEnergy();
                }

                return saveInfoEnergy;
            }
            set { saveInfoEnergy = value; }
        }

        public DataSaveIdleReward DataSaveIdleReward
        {
            get
            {
                if (dataSaveIdleReward == null)
                {
                    dataSaveIdleReward = new DataSaveIdleReward();
                }

                return dataSaveIdleReward;
            }
            set { dataSaveIdleReward = value; }
        }


#if UNITY_EDITOR
        [ValueDropdown("GetAllItems")] [FoldoutGroup("dev")] [BoxGroup("dev/Item")] [ES3NonSerializable] [SerializeField]
        private string itemAdd;

        [FoldoutGroup("dev")] [BoxGroup("dev/Item")] [ES3NonSerializable] [SerializeField]
        private int quantityAdd = 1;

        [FoldoutGroup("dev")] [BoxGroup("dev/Item")] [ES3NonSerializable] [SerializeField]
        private bool autoSave = true;


        [Button]
        [FoldoutGroup("dev")] [BoxGroup("dev/Item")]
        private void AddItem()
        {
            if (string.IsNullOrWhiteSpace(itemAdd)) return;
            var item = GameDatabase.Instance.GetItem<BaseItem>(itemAdd);
            if (item != null)
            {
                GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
                var slot = Inventory.AddItem(item,  quantityAdd);
                EditorUtility.DisplayDialog("Add Item Success",
                    $"Add Item: {item.ID} Quantity {slot.quantity}", "OK");
                if (autoSave && Application.isPlaying)
                {
                    GameDatabase.Instance.playerDataVariable.Raise();
                }
            }
            else
            {
                EditorUtility.DisplayDialog("Not Found Item",
                    $"Not Found Item", "OK");
            }
        }
        [Button]
        private void CleanAllInvalidQuantity()
        {
            Inventory.slots.RemoveAll(x => x.quantity <= 0);
        }

        [Button]
        private void CleanAllInvalidEquipment()
        {
            Inventory.slots.RemoveAll(x => x.GetItem() is CharacterEquipmentItem
                                           && (x.dataExtend == null || string.IsNullOrWhiteSpace(x.dataExtend.Rarity))
            );
        }

        private static IEnumerable GetAllItems()
        {
            return GameDatabase.Instance.items.Select(x => new ValueDropdownItem(x.ID, x.ID));
        }

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")] [ES3NonSerializable] [SerializeField]
        private CharacterEquipmentItem equipmentItemAdd;

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")] [ES3NonSerializable] [SerializeField]
        private ItemRarity equipmentRarity;

        [FoldoutGroup("dev")]
        [BoxGroup("dev/Equipment")]
        [MinValue(1)]
        [MaxValue(160)]
        [ES3NonSerializable]
        [SerializeField]
        private int level = 1;

        [FoldoutGroup("dev")] [BoxGroup("dev/Equipment")] [ES3NonSerializable] [SerializeField]
        private bool isEquip;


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
                foreach (var slot in Inventory.GetItems<CharacterEquipmentItem>())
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

            GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
            Inventory.AddItem(equipmentItemAdd, 1, new ItemInstance()
            {
                rarity = equipmentRarity.ID,
                isEquip = isEquip,
                levelItem = level
            });
            EditorUtility.DisplayDialog("Add Equipment Success",
                $"Add Equipment: {equipmentItemAdd.ID}\r\nRarity: {equipmentRarity.ID}:\r\nEquip: {isEquip}", "OK");
        }

        [Button]
        private void CountItem(CategoryItem categoryItem)
        {
            var count = Inventory.slots.Count(x => x.GetItem().category == categoryItem);
            Debug.Log($"Count Item: {count}");
        }
#endif
    }
}