using ScriptableObjectArchitecture;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Data
{

    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance { get; private set; }

        public DataSaveMap map { get; set; }
        public DataCurrency currency { get; set; }
        public DataTalentTree talentTree { get; set; }

        [SerializeField] private PlayerDataVariable _data;
        public PlayerDataVariable data => _data;

        private void Awake()
        {
            if (Instance != null)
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
            InitDataMap();
            InitDataCurrency();
            InitDataTalentTree();
        }

        private void InitDataMap()
        {
            map = _data.Value.dataMap;
            if (map == null)
            {
                map = new DataSaveMap();
                _data.Value.dataMap = map;
            }
        }

        private void InitDataCurrency()
        {
            currency = _data.Value.dataCurrency;
            if (currency == null)
            {
                currency = new DataCurrency();
                _data.Value.dataCurrency = currency;
            }


        }

        private void InitDataTalentTree()
        {
            talentTree = _data.Value.dataTalent;
            if (talentTree == null)
            {
                talentTree = new DataTalentTree();
                _data.Value.dataTalent = talentTree;
            }

        }
        public void SaveData()
        {
            _data.Raise();
        }
        private void OnApplicationQuit()
        {
            // SaveData();
        }

        public bool IsHasLastSaved()
        {
            return _data.Value.IsHasLastSaved();
        }
    }


    [System.Serializable]
    public class DataSaveMap
    {
        public int wavePassed = 0;
        public int mapCurrent = 1;
        public int mapUnlocked = 1;

        public int GetBestMap()
        {
            return mapUnlocked - 1;
        }
    }

    [System.Serializable]
    public class DataCurrency
    {
        public float goldNumber = 0;
        public int skillPointNumber = 20;
        public int evolutionPointNumber = 20;
        public int playerLevel = 0;
        public int expCurrent = 0;
        public int gem = 0;
        public int energyPoint = 0;
        public int remainAdsEnergy = 0;
        public int remainGemEnergy = 0;
        public string lastTimeIncreaseEnergy = "2024/1/1";
    }

    [System.Serializable]
    public class DataTalentTree
    {
        public int idTalentUnlocked = 0;
        public int lastIDLearnedNormal = -1;
        public List<int> listIDTalentLearned = new();

    }

}