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

        private void Awake()
        {
            talentTreePanel = GetComponentInParent<TalentTreePanel>();
        }

        private void Start()
        {
            leafButton.onClick.AddListener(OnClickLeafButton);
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
            if (!isSpecial)
            {
                DataPlayer.SetIDMaxLearnedNormal(id);
            }
            DataPlayer.AddIdTalentLearned(id);
            talentTreePanel.AddIdLearned(id);

            for (int i = 0; i < DataPlayer.alldata.listIDTalentLearned.Count; i++)
            {
                Debug.Log("aaaaaaa " + DataPlayer.alldata.listIDTalentLearned[i]);
            }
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