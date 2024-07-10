using DanielLochner.Assets.SimpleScrollSnap;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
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

        }
        private void OnEnable()
        {
            mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
            wavePassed = playerDataVariable.Value.dataMap.wavePassed;
            chapterRewardConfigVariable.LoadData();
            chapterRewardSave = chapterRewardConfigVariable.saveDataProcess;
            mapIndex = GetMapIndex();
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

        private void OnDestroy()
        {
            backBtn.onClick.RemoveListener(OnClickBack);
            claimBtn.onClick.RemoveListener(OnClickClaim);
        }
    }

}