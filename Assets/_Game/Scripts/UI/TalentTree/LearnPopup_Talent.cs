using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class LearnPopup_Talent : PopupBase
	{
		[SerializeField] TextMeshProUGUI skillName;
		[SerializeField] TextMeshProUGUI des;

        private TalentTreeItem talentTreeItem;
        protected override void Awake()
        {
            base.Awake();
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }
        private void Start()
        {
            skillName.text = talentTreeItem.nameSkill;

            des.text = $"{talentTreeItem.des}+ {talentTreeItem.amount}";
        }
    }
	
}