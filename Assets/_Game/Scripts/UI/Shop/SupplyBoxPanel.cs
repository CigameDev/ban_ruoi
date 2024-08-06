using SpaceShip.Core;
using SpaceShip.Equipment;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ScriptableObjectArchitecture;

namespace SpaceShip.UI
{

    public class SupplyBoxPanel : MonoBehaviour
    {
        [SerializeField] Button claimButton;
        [SerializeField] GameObject equipmentItem;
        [SerializeField] ItemRarityTier commonItem, unCommonItem, rareItem, epicItem;
        [SerializeField] EquipmentUIShow equipmentUIShow;
        [SerializeField] TextMeshProUGUI equipmentName;
        [SerializeField] GameObject titleReward;
        [SerializeField] GameObject normal_common,normal_uncommon,epic_uncommon,epic_rare, epic_epic;
        public GameEvent eventOpenBoxRare;
        public GameEvent eventOpenBoxNormal;
        private SlotInventory slot;

        private void Start()
        {
            claimButton.onClick.AddListener(OnClickClaimButton);
        }

        [Button]
        public void PlayAnim()
        {
            Invoke(nameof(ShowEquipment), 4f);
            Invoke(nameof(ShowClaimButton), 5f);
            Invoke(nameof(ShowTitleReward), 5f);
        }

        public void ShowEquipment()
        {
            equipmentItem.SetActive(true);
            ShowInfoEquipment();
        }
        private void OnClickClaimButton()
        {
            this.gameObject.SetActive(false);
        }
        private void OnDisable()
        {
            titleReward.SetActive(false);
            claimButton.gameObject.SetActive(false);
            equipmentItem.SetActive(false);
            HideAllTimeLine();
        }
        private void ShowClaimButton()
        {
            claimButton.gameObject.SetActive(true);
        }
       
        private void OnDestroy()
        {
            claimButton.onClick.RemoveListener(OnClickClaimButton);
        }
        public void ShowSupplyBox(bool isEpic, SlotInventory slotInventory = null)
        {
            this.gameObject.SetActive(true);
            this.slot = slotInventory;

            ItemRarityTier itemRarityTier = null;
            if (slotInventory != null)
            {
                ItemInstance i = slotInventory.dataExtend as ItemInstance;
                itemRarityTier = i.ItemRarity.itemRarityTier;
            }

            if(isEpic)
            {
                if(itemRarityTier == unCommonItem)
                {
                    epic_uncommon.SetActive(true);
                }
                else if(itemRarityTier == rareItem)
                {
                    epic_rare.SetActive(true);
                }
                else
                {
                    epic_epic.SetActive(true);
                }
                eventOpenBoxRare?.Raise();
            }
            else
            {
                if(itemRarityTier == commonItem)
                {
                    normal_common.SetActive(true);
                }   
                else
                {
                    normal_uncommon.SetActive(true);
                }
                eventOpenBoxNormal?.Raise();
            }
            PlayAnim();

        }
        private void ShowInfoEquipment()
        {
            if (slot == null) return;
            var itemData = (slot.dataExtend as ItemInstance);
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
               equipmentItem =slot.GetItem()as CharacterEquipmentItem,
               level = itemData?.Level ?? 0,
               mode = EquipmentInfoShowMode.Inventory,
               isEquip = itemData?.IsEquip ?? false,
               rarity = itemData?.ItemRarity,
               empty = false,
            });
        }

        private void ShowTitleReward()
        {
            titleReward.SetActive(true);
            equipmentName.text = slot.GetItem().Name;
        }    

        private void HideAllTimeLine()
        {
            if(normal_common.activeSelf)
            {
                normal_common.SetActive(false);
            }

            if (normal_uncommon.activeSelf)
            {
                normal_uncommon.SetActive(false);
            }
            if (epic_uncommon.activeSelf)
            {
                epic_uncommon.SetActive(false);
            }
            if (epic_rare.activeSelf)
            {
                epic_rare.SetActive(false);
            }
            if (epic_epic.activeSelf)
            {
                epic_epic.SetActive(false);
            }
        }    
    }

}