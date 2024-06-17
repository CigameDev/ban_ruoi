using EazyEngine.UI;
using SpaceShip.Data;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class LockPopup_Talent : UIElement
	{
		[SerializeField] TextMeshProUGUI skillName;
		[SerializeField] TextMeshProUGUI des;
        [SerializeField] TextMeshProUGUI gold;
        [SerializeField] TextMeshProUGUI point;
        [SerializeField] Color redColor, whiteColor;

        private TalentTreeItem talentTreeItem;

        private void Awake()
        {
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }

        private void OnEnable()
        {
            skillName.text = I2.Loc.LocalizationManager.GetTranslation("TalentName/"+talentTreeItem.nameCodeI2);
            //des.text = $"{talentTreeItem.des}+ {talentTreeItem.amount}";


            if (talentTreeItem.isSpecial)
            {
                point.text = $"{DataManager.Instance.currency.evolutionPointNumber}/{talentTreeItem.costPoint}";
                des.text = I2.Loc.LocalizationManager.GetTranslation("SpecialTalent/" + talentTreeItem.nameCodeI2) + " " + talentTreeItem.amount + "%";

            }
            else
            {
                point.text = $"{DataManager.Instance.currency.skillPointNumber}/{talentTreeItem.costPoint}";
                des.text = I2.Loc.LocalizationManager.GetTranslation("NormalTalent/" + talentTreeItem.nameCodeI2) + " + " + talentTreeItem.amount;
            }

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
        }
        private void Start()
        {
            //skillName.text = talentTreeItem.nameSkill;

            //des.text = $"{talentTreeItem.des}+ {talentTreeItem.amount}";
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

       
    }
	
}