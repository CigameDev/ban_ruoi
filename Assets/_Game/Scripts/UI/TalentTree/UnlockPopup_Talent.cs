using EazyEngine.UI;
using I2.Loc;
using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class UnlockPopup_Talent : UIElement, ILocalizationParamsManager
    {
		[SerializeField] Button learnButton;
        [SerializeField]
        LocalizationParamsManager paramDes;
        [SerializeField] Localize localizeDes;
        [SerializeField] Localize localizeSkillName;


        [SerializeField] TextMeshProUGUI gold;
        [SerializeField] TextMeshProUGUI point;
        [SerializeField] Color redColor, whiteColor;
        private TalentTreeItem talentTreeItem;
        private bool canLearn;

        private  void Awake()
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

            if (EnoughGold())
            {
                gold.color = whiteColor;
            }
            else
            {
                gold.color = redColor;
            }
            canLearn = CanLearn();
            learnButton.interactable = canLearn;
        }
        private void Start()
        {
            learnButton.onClick.AddListener(OnClickLearnButton);
        }

        private void OnClickLearnButton()
        {
            talentTreeItem.ClickLearnButton();
            Debug.Log("Click Learn Button");
        }

        private void OnDestroy()
        {
            learnButton.onClick.RemoveListener(OnClickLearnButton);
        }

        private bool CanLearn()
        {

            if(EnoughGold()==false)return false;
            return EnoughPoint();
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
            if(Param == "Value")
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