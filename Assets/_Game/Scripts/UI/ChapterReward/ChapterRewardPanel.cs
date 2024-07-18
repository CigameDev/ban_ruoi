using DanielLochner.Assets.SimpleScrollSnap;
using EazyEngine.UI;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Data;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeReference] ShowRewardChapterReward showRewardChapterReward;
        [SerializeField] ChestReward chestReward_10, chestReward_20, chestReward_30;
        [SerializeField] GameEvent eventCheckChapterReward;

        private SimpleScrollSnap simpleScrollSnap;
        private PlayerDataVariable playerDataVariable;
        private ChapterRewardSave chapterRewardSave;
        private int mapIndex;
        public int MapIndex => mapIndex;
        private int countReward;

        private List<InfoReward> listInfoReward = new();

        private void Awake()
        {
            simpleScrollSnap = GetComponentInChildren<SimpleScrollSnap>();
            playerDataVariable = chapterRewardConfigVariable.playerDataVariable;
            countReward = chapterRewardConfigVariable.Value.chapterRewardSlots.Count;
            SpawnIconMap();
        }
        private void OnEnable()
        {
            chapterRewardSave = chapterRewardConfigVariable.saveDataProcess;
            mapIndex = GetMapIndex();
            CheckShowClaimBtn();
            VisualChestRewardProgress();

            simpleScrollSnap.StartingPanel = mapIndex - 1;
            simpleScrollSnap.GoToPanel(mapIndex - 1);
            SetNameMap(mapIndex);
        }
        private void Start()
        {
            backBtn.onClick.AddListener(OnClickBack);
            claimBtn.onClick.AddListener(OnClickClaim);

            VisualChestRewardProgress();

            simpleScrollSnap.OnPanelCentered.AddListener(OnPanelCentered);

            listInfoReward.Add(chestReward_10.InfoReward);
            listInfoReward.Add(chestReward_20.InfoReward);
            listInfoReward.Add(chestReward_30.InfoReward);
            chestReward_10.chapterRewardPanel = this;
            chestReward_20.chapterRewardPanel = this;
            chestReward_30.chapterRewardPanel = this;
        }


        private void OnPanelCentered(int arg0, int arg1)
        {
            SetNameMap(arg0 + 1);// arg0 => map 1
        }

        private int GetMapIndex()
        {
            int chapter = chapterRewardConfigVariable.Value.chapterRewardSlots[chapterRewardSave.lastClaimedIndex + 1].chapter;
            chapter = chapter > MapManager.Instance.NumberMap ? MapManager.Instance.NumberMap : chapter;
            return chapter;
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

                if (index == countReward - 1)
                {
                    Debug.Log("Nhan het qua roi");
                }
                else
                {
                    if (chapterRewardConfigVariable.Value.chapterRewardSlots[index + 1].chapter == mapIndex)
                    {
                        //van o map do
                    }
                    else
                    {
                        //chuyen sang map moi
                        if (mapIndex < MapManager.Instance.NumberMap)
                        {
                            mapIndex++;
                            simpleScrollSnap.GoToPanel(mapIndex - 1);
                        }
                    }
                }
                showRewardChapterReward.SetReward(chapterRewardConfigVariable.Value.chapterRewardSlots[index].rewards);
                showRewardChapterReward.gameObject.SetActive(true);
                VisualChestRewardProgress();
                CheckShowClaimBtn();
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
            int wave10 = chapterRewardConfigVariable.Value.chapterRewardSlots[startProcess].wave;
            int wave20 = chapterRewardConfigVariable.Value.chapterRewardSlots[startProcess + 1].wave;
            int wave30 = chapterRewardConfigVariable.Value.chapterRewardSlots[startProcess + 2].wave;
            chestReward_10.VisualMilestoneText(mapIndex, wave10);
            chestReward_20.VisualMilestoneText(mapIndex, wave20);
            chestReward_30.VisualMilestoneText(mapIndex, wave30);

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

        public void CheckShowClaimBtn()
        {
            if (chapterRewardSave.lastClaimedIndex >= chapterRewardSave.lastClaimableIndex)
            {
                claimBtn.gameObject.SetActive(false);
            }
            else
            {
                claimBtn.gameObject.SetActive(true);
            }
        }
        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                HideAllInfoReward();
            }
        }

        public void HideAllInfoReward()
        {
            for (int i = 0; i < listInfoReward.Count; i++)
            {
                if (listInfoReward[i].gameObject.activeSelf)
                {
                    listInfoReward[i].gameObject.SetActive(false);
                }
            }
        }
        public List<IReward> GetListReward(int index)
        {
            List<IReward> listReward = new List<IReward>();
            int startProcess = (mapIndex - 1) * 3;
            listReward = chapterRewardConfigVariable.Value.chapterRewardSlots[startProcess + index].rewards.ToList();
            return listReward;
        }
        private void OnDestroy()
        {
            backBtn.onClick.RemoveListener(OnClickBack);
            claimBtn.onClick.RemoveListener(OnClickClaim);
        }
    }

}