using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class UnlockPopup_Talent : PopupBase
	{
		[SerializeField] Button learnButton;
        [SerializeField] TextMeshProUGUI skillName;
        [SerializeField] TextMeshProUGUI des;
        [SerializeField] TextMeshProUGUI gold;
        [SerializeField] TextMeshProUGUI point;
        [SerializeField] Color redColor, whiteColor;
        private TalentTreeItem talentTreeItem;
        private bool canLearn;

        protected override void Awake()
        {
            base.Awake();
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }
        private void OnEnable()
        {

            if (talentTreeItem.isSpecial)
            {
                point.text = $"{DataPlayer.alldata.evolutionPoint}/{talentTreeItem.costPoint}";
            }
            else
            {
                point.text = $"{DataPlayer.alldata.skillPoint}/{talentTreeItem.costPoint}";
            }

            if (EnoughPoint())
            {
                point.color = whiteColor;

            }
            else
            {
                point.color = redColor;
            }

            gold.text = $"{DataPlayer.alldata.totalGold}/{talentTreeItem.costGold}";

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
            skillName.text = talentTreeItem.name;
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
            //if(DataPlayer.alldata.totalGold < talentTreeItem.costGold)return false;
            //if(talentTreeItem.isSpecial)
            //{
            //    if(DataPlayer.alldata.evolutionPoint < talentTreeItem.costPoint)return false;
            //}   
            //else
            //{
            //    if (DataPlayer.alldata.skillPoint < talentTreeItem.costPoint) return false;
            //}
            //return true;

            if(EnoughGold()==false)return false;
            return EnoughPoint();
        }

        private bool EnoughGold()
        {
            if (DataPlayer.alldata.totalGold < talentTreeItem.costGold) return false;
            return true;
        }

        private bool EnoughPoint()
        {
            if (talentTreeItem.isSpecial)
            {
                if (DataPlayer.alldata.evolutionPoint < talentTreeItem.costPoint) return false;
            }
            else
            {
                if (DataPlayer.alldata.skillPoint < talentTreeItem.costPoint) return false;
            }
            return true;
        }    
    }
	
}