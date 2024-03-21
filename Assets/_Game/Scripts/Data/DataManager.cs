using ScriptableObjectArchitecture;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Data
{
	
	public class DataManager : MonoBehaviour
	{
		public static DataManager Instance {  get; private set; }

		public DataSetting settting { get; set; }
		public DataSaveMap map { get; set; }
		public DataCurrency currency {  get; set; }
		public DataTalentTree talentTree {  get; set; }

		[SerializeField] private PlayerDataVariable data;

        private void Awake()
        {
            if(Instance != null)
			{
				Destroy(Instance);
			}	
			else
			{
				Instance = this;
				DontDestroyOnLoad(Instance);
			}	
        }
        void Start()
	    {
			InitDataSeting();
			InitDataMap();
			InitDataCurrency();
			InitDataTalentTree();
		}
		
		private void InitDataSeting()
		{
			settting = data.Value.dataSetting;
            if (settting == null)
            {
                settting = new DataSetting();
				data.Value.dataSetting = settting;
            }

		}	

		private void InitDataMap()
		{
			map = data.Value.dataMap;
			if(map == null)
			{
				map= new DataSaveMap();
				data.Value.dataMap = map;
			}
		}	

		private void InitDataCurrency()
		{
			currency = data.Value.dataCurrency;
			if(currency == null)
			{
				currency= new DataCurrency();
				data.Value.dataCurrency = currency;
			}

			
		}	

		private void InitDataTalentTree()
		{
			talentTree = data.Value.dataTalent;
			if( talentTree == null)
			{
				talentTree  = new DataTalentTree();
				data.Value.dataTalent = talentTree;
			}

		}
		public void SaveData()
		{
            data.Raise();
        }
        private void OnApplicationQuit()
        {
			SaveData();
        }

		public bool IsHasLastSaved()
		{
			return data.Value.IsHasLastSaved();
		}	
    }

    [System.Serializable]
    public class DataSetting
	{
        public bool hasMusic = true;
        public bool hasSoundEffect = true;
        public bool hasVibration = true;
        public bool hasAnimSpeedOnOff = true;
        public int moveMode = 0;

    }

    [System.Serializable]
    public class DataSaveMap
	{
        public int wavePassed = 0;
        public int mapCurrent = 1;
        public int mapUnlocked = 1;

		public bool winAll = false;
    }

    [System.Serializable]
    public class DataCurrency
	{
        public float goldNumber = 2000;
        public int skillPointNumber = 20;
        public int evolutionPointNumber = 20;
        public int playerLevel = 0;
        public int expCurrent = 0;
        public int gem = 0;
        public int energyPoint = 0;
    }

	[System.Serializable]
	public class DataTalentTree
	{
        public int idTalentUnlocked = 0;
        public int lastIDLearnedNormal = -1;
        public List<int> listIDTalentLearned = new();

    }

}