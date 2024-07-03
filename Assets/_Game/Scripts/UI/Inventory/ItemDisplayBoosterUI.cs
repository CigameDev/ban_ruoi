using System.Collections;
using System.Collections.Generic;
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
        public BoosterConfig config;
        public int level;
        public int  rank;
        public ItemRarity itemRarity;
    }

    public class ItemDisplayBoosterUI : BaseItem<BoosterInfo>
    {
        public Image iconStat;
        public TMP_Text descriptionText;
        public TMP_Text statLabel;
        public ImageSpritePicker[] rankFrame;
        public GameObject lockIcon,rankIcon;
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
            var statRarity= data.config.itemRarity;
            var rarityStateConfig = rarityLevelInfos.Value.FindConfigRarityLevel(statRarity);
            var rarityLevel = rarityStateConfig.GetActualLevel(data.itemRarity);
            if(lockIcon)
               lockIcon.gameObject.SetActive(statRarity.level > data.itemRarity.level);
            if(rankIcon)
               rankIcon.gameObject.SetActive(statRarity.level <= data.itemRarity.level);
            foreach (var rank in rankFrame)
            {
                rank.setFrameIndex(rarityLevel - 1);
            }
            if(toggle)
             toggle.interactable = !lockIcon.gameObject.activeSelf;
        }

        private string GetStatName(string statId)
        {
            return "Not yet develop";
            // var stats = StatCollection.Instance.GetStat(statId);
            // return stats != null ? stats.Name : string.Empty;
            // var languageCode = I2.Loc.LocalizationManager.CurrentLanguageCode.Equals("en");
            // switch (statId)
            // {
            //     case "Armor":
            //         return languageCode ? "Armor" : "Giáp";
            //     case "Critical":
            //         return languageCode ? "Critical Chance" : "Tỉ lệ chí mạng";
            //     case "CriticalDamage":
            //         return languageCode ? "Critical Damage" : "Tỉ lệ sát thương";
            //     case "Damage":
            //         return languageCode ? "Damage" : "Sát thương";
            //     case "Dodge":
            //         return languageCode ? "Dodge" : "Né";
            //     case "HealHealth":
            //         return languageCode ? "HP Regeneration" : "Hồi máu";
            //     case "Health":
            //         return languageCode ? "Max HP" : "Máu tối đa";
            //     case "RangeAttack":
            //         return languageCode ? "Range Attack" : "Tầm tấn công";
            //     case "SpeedAttack":
            //         return languageCode ? "Speed Attack" : "Tốc độ tấn công";
            //     case "SpeedMove":
            //         return languageCode ? "Speed Move" : "Tốc độ di chuyển";
            //     case "RangeCollect":
            //         return languageCode ? "Coin Bonus" : "Xu thêm";
            //     default:
            //         return "";
            // }
        }
    }
}