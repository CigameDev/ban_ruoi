using DanielLochner.Assets.SimpleScrollSnap;
using EazyEngine.UI;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Data;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static BansheeGz.BGDatabase.BGSyncNameMapConfig;

namespace SpaceShip.UI
{

    public class ChapterRewardPanel : UIElement
    {

        [SerializeField] Button backBtn, claimBtn;
        [SerializeField] ChapterRewardConfigVariable chapterRewardConfigVariable;
        [SerializeField] Image fillProcessImage;
        [SerializeField] TextMeshProUGUI chapterName;
        [SerializeField] Transform parrentIconMap;//content
        [SerializeField] ListSkeletonDataMap listSkeDataMap;
        [SerializeField] SkeletonGraphic skeMapPrefab;

        [SerializeField] ChestReward chestReward_10, chestReward_20, chestReward_30;
        [SerializeField] GameEvent eventCheckChapterReward;

        private SimpleScrollSnap simpleScrollSnap;
        private PlayerDataVariable playerDataVariable;
        private ChapterRewardSave chapterRewardSave;
        private int mapIndex;

        private void Awake()
        {
            simpleScrollSnap = GetComponentInChildren<SimpleScrollSnap>();
            playerDataVariable = chapterRewardConfigVariable.playerDataVariable;

            SpawnIconMap();
        }
        private void OnEnable()
        {
            chapterRewardConfigVariable.LoadData();
            chapterRewardSave = chapterRewardConfigVariable.saveDataProcess;
            mapIndex = GetMapIndex();
            VisualChestRewardProgress();

            simpleScrollSnap.StartingPanel = mapIndex - 1;
            simpleScrollSnap.GoToPanel(mapIndex - 1);
            SetNameMap(mapIndex);
            Debug.Log("map index " + mapIndex);
        }
        private void Start()
        {
            backBtn.onClick.AddListener(OnClickBack);
            claimBtn.onClick.AddListener(OnClickClaim);

            VisualChestRewardProgress();

        }

        private IEnumerator SetupScrollSnap()
        {
            yield return null;
            simpleScrollSnap.StartingPanel = mapIndex - 1;
            simpleScrollSnap.GoToPanel(mapIndex - 1);
        }    

        private int GetMapIndex()
        {
            return chapterRewardConfigVariable.Value.chapterRewardSlots[chapterRewardSave.lastClaimedIndex + 1].chapter;
        }
        private void SetNameMap(int indexMap)
        {
            string name = I2.Loc.LocalizationManager.GetTranslation(GameConst.MAP_NAME + indexMap);
            chapterName.text = $"{indexMap}.{name}";
        }
        private void OnClickClaim()
        {
            ClaimReward();
        }

        private void ClaimReward()
        {
            int index = chapterRewardSave.lastClaimedIndex + 1;
            if (chapterRewardConfigVariable.Value.chapterRewardSlots[index].chapter != mapIndex) return;
            if (index <= chapterRewardSave.lastClaimableIndex)
            {
                foreach (var reward in chapterRewardConfigVariable.Value.chapterRewardSlots[index].rewards)
                {
                    reward.Claim();
                }
                chapterRewardSave.lastClaimedIndex = index;
                playerDataVariable.Raise();
                if (chapterRewardConfigVariable.Value.chapterRewardSlots[index].chapter == mapIndex)
                {
                    //van o map do
                }
                else
                {
                    //chuyen sang map moi
                    mapIndex++;
                }
                VisualChestRewardProgress();
                eventCheckChapterReward.Raise();
            }
        }

        private void OnClickBack()
        {
            //close();
            this.gameObject.SetActive(false);
        }

        private void VisualChestRewardProgress()
        {
            int startProcess = (mapIndex - 1) * 3;
            int lastClaimed = chapterRewardSave.lastClaimedIndex;
            int lastClaimable = chapterRewardSave.lastClaimableIndex;

            //Chest 10
            if (startProcess <= lastClaimed)
            {
                chestReward_10.ShowChestOpen();
            }
            else if (startProcess <= lastClaimable)
            {
                //Co the nhan
                chestReward_10.ShowChestUnlocked();
            }
            else
            {
                //khong the nhan
                chestReward_10.ShowChestLocked();
                fillProcessImage.fillAmount = 0f;
            }

            //Chest 20
            if (startProcess + 1 <= lastClaimed)
            {
                //Da dc nhan
                chestReward_20.ShowChestOpen();

            }
            else if (startProcess + 1 <= lastClaimable)
            {
                //Co the nhan
                chestReward_20.ShowChestUnlocked();

            }
            else
            {
                //khong the nhan
                chestReward_20.ShowChestLocked();

            }

            //Chest 30
            if (startProcess + 2 <= lastClaimed)
            {
                //Da dc nhan
                chestReward_30.ShowChestOpen();

            }
            else if (startProcess + 2 <= lastClaimable)
            {
                //Co the nhan
                chestReward_30.ShowChestUnlocked();
                fillProcessImage.fillAmount = 1f;
            }
            else
            {
                //khong the nhan
                chestReward_30.ShowChestLocked();
            }

            if(lastClaimed < lastClaimable)
            {
                claimBtn.gameObject.SetActive(true);
            }    
            else
            {
                claimBtn.gameObject.SetActive(false);
            }    

        }

        private void SpawnIconMap()
        {

            for (int i = 0; i < MapManager.Instance.NumberMap; i++)
            {
                SkeletonGraphic skeMap = Instantiate(skeMapPrefab, parrentIconMap);
                skeMap.skeletonDataAsset = listSkeDataMap.GetSkeDataIndex(i);
                skeMap.Initialize(true);
            }
        }

        private void OnDestroy()
        {
            backBtn.onClick.RemoveListener(OnClickBack);
            claimBtn.onClick.RemoveListener(OnClickClaim);
        }
    }

}