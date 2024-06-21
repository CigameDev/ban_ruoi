using EazyEngine.UI;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class LearnPopup_Talent : UIElement, ILocalizationParamsManager
    {
        [SerializeField]
        LocalizationParamsManager paramDes;
        [SerializeField] Localize localizeDes;
        [SerializeField] Localize localizeSkillName;

        private TalentTreeItem talentTreeItem;

        public virtual string GetParameterValue(string Param)
        {
            if (Param == "Value")
            {
                return talentTreeItem.amount.ToString();
            }
            return "";
        }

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
                localizeDes.SetTerm("SpecialTalent/" + talentTreeItem.nameCodeI2);

            }
            else
            {
                localizeDes.SetTerm("NormalTalent/" + talentTreeItem.nameCodeI2);

            }

            paramDes.SetParameterValue("Value", talentTreeItem.amount.ToString());
        }

        private void OnDisable()
        {
            LocalizationManager.ParamManagers.Remove(this);
        }

    }
	
}