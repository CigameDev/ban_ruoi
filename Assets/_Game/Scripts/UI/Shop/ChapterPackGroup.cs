using DanielLochner.Assets.SimpleScrollSnap;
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

        private bool isInitialized = false;
        private PlayerDataVariable playerDataVariable;
        private int mapUnlocked;
        private void Awake()
        {
            playerDataVariable = GameDatabase.instance.playerDataVariable;
            mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
            if(mapUnlocked < 2)
            {
                this.gameObject.SetActive(false);
            }    
        }    

        protected override void InitializePackItems(ShopGroupData data)
        {
            if(isInitialized) return;

            base.InitializePackItems(data);
            
            mapUnlocked = GameDatabase.instance.playerDataVariable.Value.dataMap.mapUnlocked;

            for (int i = 0; i < mapUnlocked -1; i++)//mapUnlocked bat dau tu 1 
            {
                GameObject packItemObject = Instantiate(packItemPrefab, content);
                PackItem packItem = packItemObject.GetComponent<PackItem>();
                packItem.SetPack(data.packs[i]);
            }
            scrollSnap.StartingPanel = 0;


            isInitialized = true;
        }
    }
	
}