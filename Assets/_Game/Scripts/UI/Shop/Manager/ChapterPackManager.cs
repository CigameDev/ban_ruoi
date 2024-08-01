using DanielLochner.Assets.SimpleScrollSnap;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class ChapterPackManager : MonoBehaviour
	{
		[SerializeField] private SimpleScrollSnap scrollSnap;

		private PlayerDataVariable playerDataVariable;

		private void Awake()
		{
			playerDataVariable = GameDatabase.instance.playerDataVariable;
		}	
        private void Start()
        {
			SpawnChapterPack();
        }
        public void NextChapterPack()
		{
			scrollSnap.GoToNextPanel();
        }	

		public void PreviousChapterPack()
		{
			scrollSnap.GoToPreviousPanel();
		}	
		public void RemoveItem(int index)
		{
            GameObject item = scrollSnap.Content.GetChild(index).gameObject;
			scrollSnap.Remove(index);
			Destroy(item);
			
        }	
		private void SpawnChapterPack()
		{
			//choi thang map 1 => chapter pack 1
			//choi thang map 3 => chapter pack 3
			//mapUnlocked ngay tu dau da bang 1 => unlocked =2 thi moi mo chapterpack 1
			int mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
			for(int i =0; i< mapUnlocked -1; i++)
			{
				//Spawn
			}
		}	
	}
	
}