using DanielLochner.Assets.SimpleScrollSnap;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

    public class ChapterRewardPanel : UIElement
    {
        [SerializeField] Button backBtn, claimBtn;
        [SerializeField] ChapterRewardConfigVariable chapterRewardConfigVariable;
        [SerializeField] Image fillProcessImage;
        [SerializeField] SkeletonGraphic checkpoint_10, checkpoint_20, checkpoint_30;

        public const string OpenedChest = "Action";
        public const string UnlockableChest = "Idle_Open";
        public const string LockedChest = "Idle";

        private Spine.AnimationState skeState_10,skeState_20,skeState_30;
        private PlayerDataVariable playerDataVariable;
        private int mapUnlocked;
        private int wavePassed;
        private SimpleScrollSnap simpleScrollSnap;
        private ChapterRewardSave chapterRewardSave;
        private int mapIndex;

        private void Awake()
        {
            simpleScrollSnap = GetComponentInChildren<SimpleScrollSnap>();
            playerDataVariable = chapterRewardConfigVariable.playerDataVariable;
            skeState_10 = checkpoint_10.AnimationState;
            skeState_20 = checkpoint_20.AnimationState;
            skeState_30 = checkpoint_30.AnimationState;
        }
        private void OnEnable()
        {
            mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
            wavePassed = playerDataVariable.Value.dataMap.wavePassed;
            chapterRewardConfigVariable.LoadData();
            chapterRewardSave = chapterRewardConfigVariable.saveDataProcess;
            mapIndex = GetMapIndex();
            VisualChest();
            Debug.Log("map index "+mapIndex);
        }
        private void Start()
        {
            backBtn.onClick.AddListener(OnClickBack);
            claimBtn.onClick.AddListener(OnClickClaim);
        }

        private int GetMapIndex()
        {
            return chapterRewardConfigVariable.Value.chapterRewardSlots[chapterRewardSave.lastClaimedIndex + 1].chapter;
        }
        private void OnClickClaim()
        {
            ClaimReward();
        }

        private void ClaimReward()
        {
            for (int i = chapterRewardSave.lastClaimedIndex + 1; i < chapterRewardConfigVariable.Value.chapterRewardSlots.Count; i++)
            {
                if (chapterRewardConfigVariable.Value.chapterRewardSlots[i].chapter == mapIndex)
                {
                    if (i <= chapterRewardSave.lastClaimableIndex)
                    {
                        foreach(var reward in chapterRewardConfigVariable.Value.chapterRewardSlots[i].rewards)
                        {
                            reward.Claim();
                        }
                        chapterRewardSave.lastClaimedIndex = i;
                    }
                }
                else if (chapterRewardConfigVariable.Value.chapterRewardSlots[i].chapter > mapIndex)
                {
                    break;
                }
            }
            playerDataVariable.Raise();
            //MapIndex ++
            //Next map
        }

        private void OnClickBack()
        {
            //close();
            this.gameObject.SetActive(false);
        }

        private void VisualChest()
        {
            
        }    
        private void OnDestroy()
        {
            backBtn.onClick.RemoveListener(OnClickBack);
            claimBtn.onClick.RemoveListener(OnClickClaim);
        }
    }

}