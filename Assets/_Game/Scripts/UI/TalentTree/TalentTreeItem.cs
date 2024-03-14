using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class TalentTreeItem : MonoBehaviour
	{
		[SerializeField] Image trunk, branch, leaf,icon;
		[SerializeField] Button leafButton;
        [SerializeField] GameObject notiGameObject;
        [SerializeField] PopupBase unlockedPopup, lockedPopup, learnedPopup;
		private TalentTreePanel talentTreePanel;
        private bool show = true;
        public TalentStatus talentStatus { get; set; }
        

        public bool isSpecial { get; set; }
        public int id {  get; set; }
        public int costGold { get; set; }
        public int costPoint { get; set; }
        public Sprite iconSprite { get; set; }

        public string nameSkill { get; set; }

        public string des { get; set; }
        public int amount { get; set; }

        public PlayerData playerData;

        private void Awake()
        {
            talentTreePanel = GetComponentInParent<TalentTreePanel>();
        }

        private void Start()
        {
            leafButton.onClick.AddListener(OnClickLeafButton);
            icon.sprite = iconSprite;
        }

        private void OnClickLeafButton()
        {
            Debug.Log($"Id :{id},Special Skill :{isSpecial} ,Status :{talentStatus}");
            Debug.Log("Leaf button");
            if (talentTreePanel.curPopupBase != null && talentTreePanel.curPopupBase.gameObject.activeInHierarchy)
            {
                talentTreePanel.curPopupBase.Close();
                talentTreePanel.curPopupBase = null;
            }

            if (talentStatus == TalentStatus.Locked)
            {
               
               
                if (!lockedPopup.gameObject.activeInHierarchy)
                {
                    lockedPopup.Open();
                    talentTreePanel.curPopupBase = lockedPopup;
                }
            }
            else if(talentStatus == TalentStatus.Unlocked)
            {

               
                if (!unlockedPopup.gameObject.activeInHierarchy)
                {
                    unlockedPopup.Open();
                    talentTreePanel.curPopupBase = unlockedPopup;
                }
            }
            else
            {
               
                if (!learnedPopup.gameObject.activeInHierarchy)
                {
                    learnedPopup.Open();
                    talentTreePanel.curPopupBase = learnedPopup;
                }    

            }
        }
        public void ClickLearnButton()
        {
            talentTreePanel.curPopupBase?.Close();
            talentTreePanel.curPopupBase = null;
            talentStatus = TalentStatus.Learned;
            HomeCanVas.Instance.HomeView.goldAmount -= costGold;
            GameDatabase.Instance.dataPlayer.Value.goldNumber -= costGold;
            GameDatabase.Instance.dataPlayer.Raise();
            HomeCanVas.Instance.HomeView.SetGoldText();
            if (!isSpecial)
            {
                if(id > talentTreePanel.playerDataVariable.Value.lastIDLearnedNormal)
                {
                    talentTreePanel.playerDataVariable.Value.lastIDLearnedNormal = id;
                    talentTreePanel.playerDataVariable.Raise();
                }    
                talentTreePanel.skillPoint -= costPoint;
                GameDatabase.Instance.dataPlayer.Value.skillPointNumber = talentTreePanel.skillPoint;
                GameDatabase.Instance.dataPlayer.Raise();
                talentTreePanel.SetSkillPointText();
            }
            else
            {
                talentTreePanel.evolutionPoint -= costPoint;
                GameDatabase.Instance.dataPlayer.Value.evolutionPointNumber = talentTreePanel.evolutionPoint;
                GameDatabase.Instance.dataPlayer.Raise();
                talentTreePanel.SetEvolutionpointText();
            }    
            talentTreePanel.AddIdLearned(id);

           
            talentTreePanel.VisualLearned(this);
            if (!isSpecial)
            {
                talentTreePanel.UnlockItem();
            }

        }    
        private void OnDestroy()
        {
            leafButton.onClick.RemoveListener(OnClickLeafButton);
        }

         

        public void SetTrunkSprite(Sprite _trunk)
        {
            trunk.sprite = _trunk;

        }

        public void SetBranchSprite(Sprite _branch)
        {
            branch.sprite = _branch;
        }    

        public void SetLeafSprite(Sprite _leaf)
        {
            leaf.sprite = _leaf;
        }

        public void SetIconSprite(Sprite _icon = null)
        {
            icon.sprite = _icon;
        }
        public void SetMaterial(Material _material = null)
        {
            if(icon != null)
            {
                icon.material = _material;
            }    
        }    

        public void SetTalentStatus(TalentStatus _status)
        {
            talentStatus = _status;
        }    
        public void ShowNoti(bool isShow)
        {
            notiGameObject.SetActive(isShow);
        }    
    }

    public enum TalentStatus
    {
        Locked,
        Unlocked,
        Learned
    }
	
}