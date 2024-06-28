using EazyEngine.UI;
using I2.Loc;
using SpaceShip.Data;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class LockPopup_Talent : UIElement, ILocalizationParamsManager
    {
        [SerializeField] TextMeshProUGUI gold;
        [SerializeField] TextMeshProUGUI point;
        [SerializeField] Color redColor, whiteColor;

        [SerializeField]
        LocalizationParamsManager paramDes;
        [SerializeField] Localize localizeDes;
        [SerializeField] Localize localizeSkillName;

        private TalentTreeItem talentTreeItem;

        private void Awake()
        {
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }

        private void OnEnable()
        {
            localizeSkillName.SetTerm("TalentName/" + talentTreeItem.nameCodeI2);
            localizeDes.SetTerm("TalentName/" + talentTreeItem.nameCodeI2);
            if (!LocalizationManager.ParamManagers.Contains(this))
            {
                LocalizationManager.ParamManagers.Add(this);
                LocalizationManager.LocalizeAll(true);
            }

            if (talentTreeItem.isSpecial)
            {
                point.text = $"{DataManager.Instance.currency.evolutionPointNumber}/{talentTreeItem.costPoint}";
                localizeDes.SetTerm("SpecialTalent/" + talentTreeItem.nameCodeI2);
            }
            else
            {
                point.text = $"{DataManager.Instance.currency.skillPointNumber}/{talentTreeItem.costPoint}";
                localizeDes.SetTerm("NormalTalent/" + talentTreeItem.nameCodeI2);
            }
            paramDes.SetParameterValue("Value", talentTreeItem.amount.ToString());

            if (EnoughPoint())
            {
                point.color = whiteColor;

            }
            else
            {
                point.color = redColor;
            }

            gold.text = $"{DataManager.Instance.currency.goldNumber}/{talentTreeItem.costGold}";
            //StringUtils.convertMoneyAndAddDot(109448);


            if (EnoughGold())
            {
                gold.color = whiteColor;
            }
            else
            {
                gold.color = redColor;
            }
        }
        private bool EnoughGold()
        {
            if (DataManager.Instance.currency.goldNumber < talentTreeItem.costGold) return false;
            return true;
        }

        private bool EnoughPoint()
        {
            if (talentTreeItem.isSpecial)
            {
                if (DataManager.Instance.currency.evolutionPointNumber < talentTreeItem.costPoint) return false;
            }
            else
            {
                if (DataManager.Instance.currency.skillPointNumber < talentTreeItem.costPoint) return false;
            }
            return true;
        }

        public virtual string GetParameterValue(string Param)
        {
            if (Param == "Value")
            {
                return talentTreeItem.amount.ToString();
            }
            return "";
        }

        private void OnDisable()
        {
            LocalizationManager.ParamManagers.Remove(this);
        }
    }
	
}