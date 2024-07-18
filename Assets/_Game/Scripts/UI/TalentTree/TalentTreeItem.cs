using EazyEngine.UI;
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
        [SerializeField] GameObject trunk_Learned, branch_Learned,leaf_Lock,leaf_Learned,lock_Object,process_Object;
        [SerializeField] GameObject boderUnlocked,leaf_Flicker;
        [SerializeField] UIElement unlockedPopup, lockedPopup, learnedPopup;
		private TalentTreePanel talentTreePanel;
        private bool show = true;
        private Inventory inventory;
        private BaseItem goldItem;
        private BaseItem skillPointItem,evoPointItem;
        public TalentStatus talentStatus { get; set; }
        public string nameCodeI2 { get; set; }
        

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
            inventory = GameDatabase.Instance.playerDataVariable.Value.Inventory;
            goldItem = GameDatabase.Instance.goldItem;
            skillPointItem = talentTreePanel.SkillPointItem;
            evoPointItem = talentTreePanel.EvoPointItem;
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
                talentTreePanel.curPopupBase.close();
                talentTreePanel.curPopupBase = null;
            }

            if (talentStatus == TalentStatus.Locked)
            {
               
               
                if (!lockedPopup.gameObject.activeInHierarchy)
                {
                    lockedPopup.show();
                    talentTreePanel.curPopupBase = lockedPopup;
                }
            }
            else if(talentStatus == TalentStatus.Unlocked)
            {

               
                if (!unlockedPopup.gameObject.activeInHierarchy)
                {
                    unlockedPopup.show();
                    talentTreePanel.curPopupBase = unlockedPopup;
                }
            }
            else
            {
               
                if (!learnedPopup.gameObject.activeInHierarchy)
                {
                    learnedPopup.show();
                    talentTreePanel.curPopupBase = learnedPopup;
                }    

            }
        }
        public void ClickLearnButton()
        {
            talentTreePanel.curPopupBase?.close();
            talentTreePanel.curPopupBase = null;
            talentStatus = TalentStatus.Learned;
            inventory.RemoveItem(goldItem, costGold);
            if (!isSpecial)
            {
                if(id > DataManager.Instance.talentTree.lastIDLearnedNormal)
                {
                    if(DataManager.Instance.talentTree.lastIDLearnedNormal >=0)
                    {
                        talentTreePanel.HideProcessObjectIndex(DataManager.Instance.talentTree.lastIDLearnedNormal);
                    }
                    DataManager.Instance.talentTree.lastIDLearnedNormal = id;
                    ShowProcessObject(true);
                }    
                inventory.RemoveItem(skillPointItem, costPoint);
                talentTreePanel.SetSkillPointText();


            }
            else
            {
                inventory.RemoveItem(evoPointItem, costPoint);
                //talentTreePanel.evolutionPoint -= costPoint;
                talentTreePanel.SetEvolutionpointText();
            }    
            talentTreePanel.AddIdLearned(id);

           
            talentTreePanel.VisualLearned(this);
            if (!isSpecial)
            {
                talentTreePanel.UnlockItem();
            }
            DataManager.Instance.SaveData();

        }
        private void OnDestroy()
        {
            leafButton.onClick.RemoveListener(OnClickLeafButton);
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
      

        public void VisualLearned()
        {
            trunk_Learned.SetActive(true);
            branch_Learned.SetActive(true);
            leaf_Lock.SetActive(false);
            notiGameObject.SetActive(false);
            leaf_Learned.SetActive(true);
            lock_Object.SetActive(false);
            boderUnlocked.SetActive(false);
            leaf_Flicker.SetActive(false);

        }

        public void VisualUnlocked()
        {
            trunk_Learned.SetActive(false);
            branch_Learned.SetActive(false);
            leaf_Lock.SetActive(true);
            notiGameObject.SetActive(true);
            leaf_Learned.SetActive(false);
            lock_Object.SetActive(false);
            boderUnlocked.SetActive(true);
            leaf_Flicker.SetActive(true);

        }
        public void VisualLock()
        {
            trunk_Learned.SetActive(false);
            branch_Learned.SetActive(false);
            leaf_Lock.SetActive(true);
            notiGameObject.SetActive(false);
            leaf_Learned.SetActive(false);
            lock_Object.SetActive(true);
            boderUnlocked.SetActive(false);
            leaf_Flicker.SetActive(false);
        }    

        public void ShowBranchLearned()
        {
            branch_Learned.SetActive(true);
        }    
        public void ShowTrunkLearned()
        {
            trunk_Learned.SetActive(true);
        }    

        public void ShowProcessObject(bool isShow)
        {
            if(process_Object != null)
            {
                process_Object.SetActive(isShow);
            }
        }

        public long GetQuantityGold()
        {
            return inventory.GetQuantity(goldItem);
        }   
        public int GetQuantityEvoPoint()
        {
            return inventory.GetQuantity(evoPointItem);
        }    
        public int GetQuantitySkillPoint()
        {
            return inventory.GetQuantity(skillPointItem);
        }

        public bool EnoughGold()
        {
            return inventory.GetQuantity(goldItem) >= costGold;
        }

        public bool EnoughPoint()
        {
            if(isSpecial)
            {
                return inventory.GetQuantity(evoPointItem) >= costPoint;
            }    
            else
            {
                return inventory.GetQuantity(skillPointItem) >= costPoint;
            }    
        }    
    }

    public enum TalentStatus
    {
        Locked,
        Unlocked,
        Learned
    }
	
}