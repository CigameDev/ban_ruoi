using DanielLochner.Assets.SimpleScrollSnap;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{

    public class ChapterPackGroup : ShopGroup
    {
        [SerializeField] Transform content;
        [SerializeField] GameObject packItemPrefab;
        [SerializeField] SimpleScrollSnap scrollSnap;

        [SerializeField] BackGroundChapterPackSO backGroundChapterPackSO;

        private bool isInitialized = false;
        private PlayerDataVariable playerDataVariable;
        private int mapUnlocked;
        private void Awake()
        {
            playerDataVariable = GameDatabase.instance.playerDataVariable;
            mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
            if (mapUnlocked < 2)
            {
                this.gameObject.SetActive(false);
            }
        }

        protected override void InitializePackItems(ShopGroupData data)
        {
            if (isInitialized) return;

            base.InitializePackItems(data);

            mapUnlocked = GameDatabase.instance.playerDataVariable.Value.dataMap.mapUnlocked;

            //for (int i = 0; i < mapUnlocked -1; i++)//mapUnlocked bat dau tu 1 
            for (int i = 0; i < 6; i++)//mapUnlocked bat dau tu 1 
            {
                GameObject packItemObject = Instantiate(packItemPrefab, content);
                PackItem_ChapterPack packItem = packItemObject.GetComponent<PackItem_ChapterPack>();
                packItem.SetPack(data.packs[i]);
                packItem.SetBgImage(backGroundChapterPackSO.backgrounds[i % 5]);
                packItem.SetRewardHolderImage(backGroundChapterPackSO.rewardHolders[i % 5]);

            }
            scrollSnap.StartingPanel = 0;


            isInitialized = true;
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

        private void Update()
        {
            if (Input.GetMouseButtonDown(1))
            {
                RemovePackItem(0);
            }
        }
    }

}