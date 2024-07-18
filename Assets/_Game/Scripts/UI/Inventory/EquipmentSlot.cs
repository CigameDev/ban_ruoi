using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using EazyEngine.Core;
using EazyEngine.UI;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class EquipmentSlot : MonoBehaviour, MMEventListener<BehaviorInventoryEvent>,MMEventListener<CombineEquipEvent>,IEquipmentSlot
    {
        [ShowInInspector, ReadOnly] public static List<EquipmentSlot> equipmentSlot = new List<EquipmentSlot>();
        public CharacterEquipmentSlot categoryItem;
        public Image icon,iconClass;
        public UIElement slot;
        public ImageSpritePicker[] frameRank;
        public MMF_Player[] rankPlayer;
        public Image iconEquipment;
        public TMP_Text levelText;
        public MMF_Player onEquipPlayer;
        public EquipmentUIShow equipmentUIShow;
        public SlotInventoryVariable slotSelectVariable;
        [ShowInInspector, ReadOnly] public SlotInventory SlotInventory { get; set; }

        private void OnEnable()
        {
            icon.sprite = categoryItem.GetIcon("BlackWhite");
            MMEventManager.AddListener<BehaviorInventoryEvent>(this);
            MMEventManager.AddListener<CombineEquipEvent>(this);
            FindEquipInSlot();
            equipmentSlot.Add(this);
        }

        private void FindEquipInSlot()
        {
            var slotEquip = GameDatabase.Instance.playerDataVariable.Value.inventory.slots.Find(x =>
                x.dataExtend != null && x.GetItem() is CharacterEquipmentItem && (x.GetItem() as CharacterEquipmentItem)?.characterEquipmentSlot.ID. ToString() == categoryItem.ID && x.dataExtend is IEquipData && x.dataExtend.IsEquip);
            slot.ShowBool(slotEquip != null);
            if (slotEquip != null)
                SetData(slotEquip);
        }

        public List<StatSelectorModifer> GetBuffBooster()
        {
            if (SlotInventory == null) return null;
            var characterEquipData = SlotInventory.GetItem() as CharacterEquipmentItem;
            if (characterEquipData == null) return null;
            var listRankBooster = characterEquipData.rankBoosterConfig;
            var listBoosterStat = new List<StatSelectorModifer>();
            // foreach (var rankBoosterConfig in listRankBooster)
            // {
            //     var mainBooster = rankBoosterConfig.mainBooster.booster.Clone();
            //     mainBooster.Level = 1;
            //     listBoosterStat.Add(mainBooster);
            //     var listBooster = rankBoosterConfig.boosters;
            //     foreach (var boosterConfig in listBooster)
            //     {
            //         var booster = boosterConfig.booster.Clone();
            //         booster.Level = 1;
            //         listBoosterStat.Add(booster);
            //     }
            // }

            return listBoosterStat;
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener<BehaviorInventoryEvent>(this);
            MMEventManager.RemoveListener<CombineEquipEvent>(this);
            equipmentSlot.Remove(this);
        }

        public void SetData(SlotInventory slot)
        {
            SlotInventory = slot;
            
            var itemData = (SlotInventory.dataExtend as ItemInstance);
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
                equipmentItem = SlotInventory.GetItem() as CharacterEquipmentItem,
                level = itemData?.Level ?? 0,
                mode = EquipmentInfoShowMode.Inventory,
                isEquip = false, //just hide equipped icon
                rarity = itemData?.ItemRarity,
                empty = false,
            });
            
            this.slot.show();
            if (slot is not { dataExtend: not null }) return;
            // iconEquipment.sprite = item.Icon;
            // levelText.text = $"Lv.{slot.dataExtend.Level}";
            /*if (slot.dataExtend.Rank < rankPlayer.Length)
                rankPlayer[slot.dataExtend.Rank]?.PlayFeedbacks();
            foreach (var frame in frameRank)
            {
                frame.setFrameIndex(Mathf.Max(slot.GetItem().rank, slot.dataExtend.Rank));
            }
            if (iconClass)
            {
                if (!slot.Empty  && slot.GetItem() is CharacterEquipmentItem itemE)
                {
                    iconClass.sprite = itemE.categorySlot.Icon;
                }
            }*/

        }

        public void Action()
        {
            if (SlotInventory != null && !SlotInventory.Empty)
            {
                onEquipPlayer?.PlayFeedbacks();
            }
        }

        public void Select()
        {
            if (SlotInventory != null && slotSelectVariable != null)
            {
                slotSelectVariable.Value = SlotInventory;
                // MMEventManager.TriggerEvent(new ShowItemDetailEvent()
                // {
                //     slot = SlotInventory
                // });
            }
        }

        public void OnMMEvent(BehaviorInventoryEvent eventType)
        {
            if(SlotInventory != null)
              SetData(SlotInventory);
            if (eventType.currentSlot?.dataExtend == null) return;
            var equip = eventType.currentSlot.dataExtend.IsEquip;
            if (equip || eventType.currentSlot != SlotInventory) return;
            SlotInventory = null;
            slot.close();
            icon.gameObject.SetActive(true);
        }

        public void OnMMEvent(CombineEquipEvent eventType)
        {
            if (SlotInventory != null && SlotInventory.GetItem().ID == eventType.item)
            {
                FindEquipInSlot();
            }
        }
    }
    
    

    [System.Serializable]
    public class CombineEquipEvent
    {
        public int newRank;
        public string item;
    }
}