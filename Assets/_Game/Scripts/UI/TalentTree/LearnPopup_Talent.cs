using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class LearnPopup_Talent : UIElement
	{
		[SerializeField] TextMeshProUGUI skillName;
		[SerializeField] TextMeshProUGUI des;

        private TalentTreeItem talentTreeItem;
        private void Awake()
        {
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }
        private void OnEnable()
        {
            skillName.text = I2.Loc.LocalizationManager.GetTranslation("TalentName/"+talentTreeItem.nameCodeI2);
            if (talentTreeItem.isSpecial)
            {
                des.text = I2.Loc.LocalizationManager.GetTranslation("SpecialTalent/" + talentTreeItem.nameCodeI2) + " " + talentTreeItem.amount + "%";
            }
            else
            {
                des.text = I2.Loc.LocalizationManager.GetTranslation("NormalTalent/" + talentTreeItem.nameCodeI2) + "+ " + talentTreeItem.amount;
            }

        }
        private void Start()
        {
            //skillName.text = talentTreeItem.nameSkill;

            //des.text = $"{talentTreeItem.des}+ {talentTreeItem.amount}";
        }
    }
	
}