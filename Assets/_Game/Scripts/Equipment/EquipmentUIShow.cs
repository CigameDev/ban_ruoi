using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.Core;
using Ilumisoft.VisualStateMachine;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.Equipment
{
    public class EquipmentUIShow : MonoBehaviour
    {
        public StateMachine stateMachine;
        public EquipmentInfoUI data;

        public GameObject content;
        public List<Image> icons;
        public ImageSpritePicker[] rankTierImgPicker;
        public TMP_Text levelText, rankText;
        public Image iconSlotType;
        public GameObject equipped;
        public Image imgEmpty;
        public GameObject mergeSign;

        public ItemTier sTier;
        public ItemRarityLevelUIConfigVariable rarityLevelInfos;

        [Button]
        private void ShowCurrentData()
        {
            SetData(data);
        }

        public void SetData(EquipmentInfoUI _data)
        {
            data = _data;
            content.gameObject.SetActive(!data.empty);
            if (imgEmpty != null) imgEmpty.enabled = data.empty;
            if (data.empty)
            {
                return;
            }

            var mainItem = data.equipmentItem;
            if (mainItem != null)
            {
                stateMachine.ForceEnterState(data.equipmentItem.equipmentSet.itemTier == sTier ? "tier_s" : "tier_a");
                var rarityStateConfig = rarityLevelInfos.Value.FindConfigRarityLevel(data.rarity);
                stateMachine.ForceEnterState(string.Format(rarityStateConfig.stateNameFormat,
                    rarityStateConfig.baseLevel));
                rankText.text = rarityStateConfig.GetActualLevel(data.rarity).ToString();

                stateMachine.ForceEnterState(rarityStateConfig.GetActualLevel(data.rarity) > 0 ? "rank_plus" : "rank_non_plus");

                foreach (var imgPicker in rankTierImgPicker)
                {
                    imgPicker.setFrameIndex(data.rarity.itemRarityTier.level - 1);
                }

                if (iconSlotType)
                {
                    if (mainItem is CharacterEquipmentItem itemE)
                    {
                        iconSlotType.sprite = itemE.characterEquipmentSlot.Icon;
                    }
                }

                if (equipped)
                {
                    equipped.gameObject.SetActive(data.isEquip);
                }
                if (mergeSign)
                {
                    mergeSign.gameObject.SetActive(data.canMerge);
                }

                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }

                levelText.text = $"Lv.{data.level}";
                // quantityText.text = data.quantity.ToString();
                // quantityText.gameObject.SetActive(mainItem.weightInventory < 0.5f);
                // levelMerge.transform.parent.gameObject.SetActive(false);

                //Todo Inv: Inventory Rank
                // foreach (var rank in ranks)
                // {
                //     rank.setFrameIndex(Mathf.Max(data.dataExtend?.Rank ?? 0, mainItem.rank));
                // }
            }
        }
    }

    [System.Serializable]
    public class EquipmentInfoUI
    {
        public CharacterEquipmentItem equipmentItem;
        public ItemRarity rarity;
        public EquipmentInfoShowMode mode = EquipmentInfoShowMode.Inventory;
        public bool empty;
        public bool isEquip;
        public int level = 1;
        public bool canMerge;
    }

    public enum EquipmentInfoShowMode
    {
        Inventory
    }

    [System.Serializable]
    public class ItemRarityLevelConfig
    {
        public ItemRarity itemRarity;
        public int baseLevel;
        public string stateNameFormat;

        public int GetActualLevel(ItemRarity rarityActual)
        {
            return rarityActual.level % baseLevel;
        }
    }
}