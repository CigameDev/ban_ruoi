using EazyEngine.Core;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    [System.Serializable]
    public class BoosterInfo
    {
        public ItemRarity slotItemRarity;
        public int level;
        public int rank;
        public EquipmentStatsData statData;
        public StatType statType;
    }

    public class ItemDisplayBoosterUI : BaseItem<BoosterInfo>
    {
        public Image iconStat;
        public TMP_Text descriptionText;
        public TMP_Text statLabel;
        public ImageSpritePicker[] rankFrame;
        public GameObject lockIcon, rankIcon;
        public Button toggle;
        public ItemRarityLevelUIConfigVariable rarityLevelInfos;

        public override void setData(BoosterInfo data)
        {
            base.setData(data);
            /*iconStat.sprite = data.config.booster.statItem.Icon;
            var percentText = data.config.booster.statItem.percent ? "%" : "";
            if(statLabel)
            statLabel.text = GetStatName(data.config.booster.StatID);
            var des = data.config.booster._modifer.statModType != StatModType.Flat
                ? $"+{data.config.booster._modifer.value.GetValueLevel(data.level)*100}{percentText}% {(!statLabel ? GetStatName(data.config.booster.StatID) : string.Empty ) }"
                : $"+{data.config.booster._modifer.value.GetValueLevel(data.level)*  (data.config.booster.statItem.percent?100 : 1)}{percentText} {(!statLabel ? GetStatName(data.config.booster.StatID) : string.Empty ) }";
            // descriptionText.text = string.Format(data.config.textDescription, data.config.booster.stat.GetValueAtLevel(data.level));
            descriptionText.text = des;*/
            var slotItemRarity = data.slotItemRarity;
            // var rarityStateConfig = rarityLevelInfos.Value.FindConfigRarityLevel(slotItemRarity);
            if (lockIcon)
                lockIcon.gameObject.SetActive(slotItemRarity.itemRarityTier.level < data.statData.rarityTier.level);
            if (rankIcon)
                rankIcon.gameObject.SetActive(slotItemRarity.itemRarityTier.level >= data.statData.rarityTier.level);
            foreach (var rank in rankFrame)
            {
                rank.setFrameIndex(data.statData.rarityTier.level - 1);
            }

            if (toggle)
                toggle.interactable = !lockIcon.gameObject.activeSelf;

            var statName = GetStatName(data.statType);
            var statValueInString = data.statData.valueModified.GetValueInString();
            descriptionText.text = !lockIcon.gameObject.activeSelf
                ? $"<color=#69FF46>+ {statValueInString}</color> {statName}"
                : $"+ {statValueInString} {statName}";
        }

        private string GetStatName(StatType statType)
        {
            var formattedKey = string.Format(GameConst.STAT_KEY, statType.ToString().ToSnakeCase());
            Debug.LogError(formattedKey);
            return I2.Loc.LocalizationManager.GetTranslation(formattedKey);
        }
    }
}