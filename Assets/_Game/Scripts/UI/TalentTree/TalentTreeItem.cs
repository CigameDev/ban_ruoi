using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class TalentTreeItem : MonoBehaviour
	{
		[SerializeField] Image trunk, branch, leaf;
		[SerializeField] Button leafButton;

		private TalentTreePanel talentTreePanel;
        private TalentStatus talentStatus;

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
            
            if(talentStatus == TalentStatus.Locked)
            {
                //Show ra popup chua du dieu kien de hoc
            }   
            else if(talentStatus == TalentStatus.Unlocked)
            {
                //Show ra popup learned =>kiem tra xem co du dieu kien de hoc khong 

                
                talentTreePanel.AddIdLearned(id);
                DataPlayer.AddIdTalentLearned(id);
                talentStatus = TalentStatus.Learned;
                talentTreePanel.VisualLearned(this);
                if(!isSpecial)
                {
                    talentTreePanel.Unlock();
                }    
            }   
            else
            {
                //Show ra popup da hoc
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


        public void SetTalentStatus(TalentStatus _status)
        {
            talentStatus = _status;
        }    
    }

    public enum TalentStatus
    {
        Locked,
        Unlocked,
        Learned
    }
	
}