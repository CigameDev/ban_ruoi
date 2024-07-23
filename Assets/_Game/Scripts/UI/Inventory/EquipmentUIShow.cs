using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.Core;
using Ilumisoft.VisualStateMachine;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class EquipmentUIShow : MonoBehaviour, IShowItemInfoUI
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
        public bool hideEmpty;

        public ItemTier sTier;
        public ItemRarityLevelUIConfigVariable rarityLevelInfos;

        public const string stateTierS = "tier_s";
        public const string stateTierA = "tier_a";
        public const string stateRankPlus = "rank_plus";
        public const string stateRankNonPlus = "rank_non_plus";
        public const string stateCanMerge = "canMerge";
        public const string stateNoMerge = "noMerge";
        public const string stateEquipped = "equipped";
        public const string stateNoEquipped = "noEquipped";

        private static List<string> _textLevel = new List<string>();


        private static string GetTextLevel(int level)
        {
            if (_textLevel.Count == 0)
            {
                _textLevel.Clear();

                var maxLevel = GameDatabase.Instance.upgradeByRarityInfo.Value.GetMaxLevelSystem();
                for (int i = 1; i <= maxLevel; i++)
                {
                    _textLevel.Add(string.Format("Lv.{0}", i));
                }
            }

            if (level > _textLevel.Count)
            {
                int count = _textLevel.Count;
                for (int i = count + 1; i <= level; i++)
                {
                    _textLevel.Add(string.Format("Lv.{0}", i));
                }
            }

            return _textLevel[level - 1];
        }

        [Button]
        private void ShowCurrentData()
        {
            SetData(data);
        }

        public void SetData(EquipmentInfoUI _data)
        {
            data = _data;
            bool showEmpty = data.empty && !data.preview;

            content.gameObject.SetActive(!showEmpty);
            if (imgEmpty != null) imgEmpty.enabled = showEmpty;
            if (showEmpty)
            {
                return;
            }

            var mainItem = data.equipmentItem;
            if (mainItem != null)
            {
                stateMachine.ForceEnterState(
                    data.equipmentItem.equipmentSet.itemTier == sTier ? stateTierS : stateTierA);
                var rarityStateConfig = rarityLevelInfos.Value.FindConfigRarityLevel(data.rarity);
                // stateMachine.ForceEnterState(string.Format(rarityStateConfig.stateNameFormat,
                //     rarityStateConfig.baseLevel));
                stateMachine.ForceEnterState(rarityStateConfig.stateNameFormat);
                rankText.text = rarityStateConfig.GetActualLevel(data.rarity).ToString();

                stateMachine.ForceEnterState(rarityStateConfig.GetActualLevel(data.rarity) > 0
                    ? stateRankPlus
                    : stateRankNonPlus);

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
                    // equipped.gameObject.SetActive(data.isEquip);
                    stateMachine.ForceEnterState(data.isEquip ? stateEquipped : stateNoEquipped);
                }

                if (mergeSign)
                {
                    stateMachine.ForceEnterState(data.canMerge ? stateCanMerge : stateNoMerge);
                    // mergeSign.gameObject.SetActive(data.canMerge);
                }

                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }

                levelText.text = GetTextLevel(data.level);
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

        public bool IsCanShowItem(BaseItem baseItem)
        {
            return false;
        }

        public void setData(BaseItem baseItem)
        {
        }

        public bool IsCanShowItem(SlotInventory slotInventory)
        {
            return (!hideEmpty && slotInventory.Empty) || slotInventory.GetItem() is CharacterEquipmentItem;
        }

        public EquipmentInfoShowMode defaultMode = EquipmentInfoShowMode.Inventory;
        public bool mergeMode;

        public void setData(SlotInventory data)
        {
            var itemData = (data.dataExtend as ItemInstance);
            SetData(new EquipmentInfoUI()
            {
                equipmentItem = data.GetItem() as CharacterEquipmentItem,
                level = itemData?.Level ?? 0,
                mode = defaultMode,
                isEquip = itemData?.IsEquip ?? false,
                rarity = itemData?.ItemRarity,
                empty = data.Empty,
                canMerge = mergeMode ? GameDatabase.Instance.combineCacheData.IsCanMerge(data) : false,
                preview = data.Preview
            });
        }

        public void Hide()
        {
            content.SetActive(false);
        }

        public void Show()
        {
            content.SetActive(true);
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
        public bool preview;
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

    public enum EquipmentInfoShowMode
    {
        Inventory
    }
}