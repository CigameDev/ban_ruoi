using DanielLochner.Assets.SimpleScrollSnap;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZUnityIAP;

namespace SpaceShip.UI
{

    public class ChapterPackGroup : ShopGroup
    {
        [SerializeField] Transform content;
        [SerializeField] GameObject packItemPrefab;
        [SerializeField] SimpleScrollSnap scrollSnap;
        [SerializeField] GameObject preBtn,nextBtn;

        [SerializeField] BackGroundChapterPackSO backGroundChapterPackSO;

        private bool isInitialized = false;
        private PlayerDataVariable playerDataVariable;
        private int mapUnlocked;
        private void Awake()
        {
            playerDataVariable = GameDatabase.instance.playerDataVariable;
            mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
        }

        protected void OnEnable()
        {
            if (scrollSnap.NumberOfPanels == 0)
            {
                this.gameObject.SetActive(false);
            }
        }
        protected override void Start()
        {
            base.Start();
            scrollSnap.OnPanelCentered.AddListener(OnPanelCentered);
            //if(scrollSnap.NumberOfPanels == 0)
            //{
            //    this.gameObject.SetActive(false);
            //}    
        }
        private void OnPanelCentered(int arg0, int arg1)
        {
            if(arg0 ==0 && arg0 == scrollSnap.NumberOfPanels - 1)
            {
                preBtn.SetActive(false);
                nextBtn.SetActive(false);

            }
            else if(arg0 == 0)
            {
                preBtn.SetActive(false);
                nextBtn.SetActive(true);
            }
            else if( arg0 == scrollSnap.NumberOfPanels -1)
            {
                preBtn.SetActive(true);
                nextBtn.SetActive(false);
            }
            else
            {
                preBtn.SetActive(true);
                nextBtn.SetActive(true);
            }    
        }

        protected override void InitializePackItems(ShopGroupData data)
        {
            if (isInitialized) return;

            base.InitializePackItems(data);

            mapUnlocked = GameDatabase.instance.playerDataVariable.Value.dataMap.mapUnlocked;

            playerDataVariable = GameDatabase.instance.playerDataVariable;
            bool hasChapterpack = false;
            //for (int i = 0; i < 6; i++)//mapUnlocked bat dau tu 1 
            for (int i = 0; i < mapUnlocked ; i++)//mapUnlocked bat dau tu 1 
            {
                if (playerDataVariable.Value.ChapterPackDataSave.IDsPurchased.Contains(data.packs[i].idPack)) continue;
                GameObject packItemObject = Instantiate(packItemPrefab, content);
                PackItem_ChapterPack packItem = packItemObject.GetComponent<PackItem_ChapterPack>();
                packItem.SetPack(data.packs[i]);
                packItem.SetDiscountText(IAPManager.instance.GetDiscountbyId(data.packs[i].idPack));
                var rq = data.packs[i].requirement;
                if(rq != null && rq is IapRequirement iapRequirement)
                {
                    packItem.SetDiscountText(IAPManager.instance.GetDiscountbyId(iapRequirement.idIap));

                }
                packItem.SetBgImage(backGroundChapterPackSO.backgrounds[i % 5]);
                packItem.SetRewardHolderImage(backGroundChapterPackSO.rewardHolders[i % 5]);
                packItem.SetBorderImage(backGroundChapterPackSO.borders[i % 5]);
                hasChapterpack = true;

            }
            isInitialized = true;

            if(!hasChapterpack)
            {
                this.gameObject.SetActive(false);
                return;
            }    

            scrollSnap.StartingPanel = 0;
            scrollSnap.GoToPanel(0);
            preBtn.SetActive(false);
            if(scrollSnap.NumberOfPanels == 1)
            {
                nextBtn.SetActive(false);
            }    

        }

        public void RemoveCurrentPackItem()
        {
            if(scrollSnap.NumberOfPanels > 0)
            {
                int index = scrollSnap.CenteredPanel;
                RemovePackItem(index);
            }

        }    
        public void RemovePackItem(int index)
        {
            if (content.childCount > index)
            {
                scrollSnap.Remove(index);

                if (scrollSnap.Pagination != null)
                {
                    int numberOfPanels = scrollSnap.NumberOfPanels;

                    if (numberOfPanels > 0)
                    {
                        Transform paginationTransform = scrollSnap.Pagination.transform;

                        if (paginationTransform.childCount > 0)
                        {
                            Transform lastToggleTransform = paginationTransform.GetChild(numberOfPanels - 1);
                            if (lastToggleTransform != null)
                            {
                                DestroyImmediate(lastToggleTransform.gameObject);

                                if (paginationTransform.childCount > 0)
                                {
                                    float toggleWidth = (paginationTransform.GetChild(0) as RectTransform).sizeDelta.x;
                                    paginationTransform.position += new Vector3(toggleWidth / 2f, 0, 0);
                                }
                            }
                        }
                    }
                }
                if (content.childCount == 0)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }

        public void NextRreward()
        {
            scrollSnap.GoToNextPanel();
        }    
        public void PreviousReward()
        {
            scrollSnap.GoToPreviousPanel();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            scrollSnap.OnPanelCentered.RemoveListener(OnPanelCentered);

        }
    }

}