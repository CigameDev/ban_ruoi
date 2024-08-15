using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using System;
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
        public int playerLevel = 0;
    }

    [System.Serializable]
    public class DataTalentTree
    {
        public int idTalentUnlocked = 0;
        public int lastIDLearnedNormal = -1;
        public List<int> listIDTalentLearned = new();

    }
    [System.Serializable]
    public class IapPackDataSave
    {
        public List<string> IDsPurchased = new();
        public void AddId(string packId)
        {
            if (IDsPurchased.Contains(packId)) return;
            IDsPurchased.Add(packId);
        }

    }

    [System.Serializable]
    public class StarterPackDataSave
    {
        public DateTime timeActive = DateTime.MinValue;
        public bool IsPurchased = false;
        public bool isActive = false;//vuot qua map 1 hoac thua lan dau moi active
        public bool isTimeOut = false;

        public bool autoShow = true;

        public void Activate()
        {
            timeActive = WorldTimeAPI.Now;
            isActive = true;
        }

        public double GetSecondsRemain()
        {
            TimeSpan timeElapsed = WorldTimeAPI.Now - timeActive;
            double s = timeElapsed.TotalSeconds;
            double secondsRemaining = 3 * 24 * 3600 - s;
            return Math.Max(secondsRemaining, 0);
        }
        public bool IsShowStarerPack()
        {
            if (!isActive || isTimeOut || IsPurchased)
            {
                return false;
            }
            if (!isTimeOut)
            {
                double seconds = GetSecondsRemain();
                if (seconds <= 0)
                {
                    isTimeOut = true;
                    return false;
                }
            }
            return true;
        }

        public void ActiveStarterPack()
        {
            if (isActive) return;
            isActive = true;
            timeActive = WorldTimeAPI.Now;

        }
    }

    [System.Serializable]
    public class GemShopDataSave
    {
        public List<string> IDsPurchased = new();

        public bool CheckPurchasedById(string id)
        {
            //co trong list thi da duoc mua
            return IDsPurchased.Contains(id);
        }

        public void AddId(string id)
        {
            if (IDsPurchased.Contains(id)) return;
            IDsPurchased.Add(id);
        }
    }

    [System.Serializable]
    public class DataResetGoldShop
    {
        public DateTime lastTime = DateTime.MinValue;

        public bool IsReset()
        {
            DateTime now = WorldTimeAPI.Now;
            if (now.Date > lastTime.Date)
            {
                lastTime = now;
                return true;
            }
            return false;
        }

        public void SetLastTime()
        {
            lastTime = lastTime.AddDays(-1);
        }
    }

    [System.Serializable]
    public class SaveInfoEnergy
    {
        public DateTime lastTimeChangeEnergy = DateTime.MinValue;
        public DateTime firstTimeLoginEnergyPanel = DateTime.MinValue;
        public int remainAds;
        public int remainGem;

        
        public void UpdateInfo(int energyCurrent,int energyIncrease)
        {
             int maxEnergy = GameDatabase.instance.energySO.maxEnergy;
             float secondsToRecoverEnergy = GameDatabase.instance.energySO.recoverTimeEnergy * 60f; 

            if (energyCurrent + energyIncrease >= maxEnergy)
            {
                lastTimeChangeEnergy = WorldTimeAPI.Now;
            }
            else
            {
                if (energyCurrent >= maxEnergy)
                {
                    lastTimeChangeEnergy = WorldTimeAPI.Now;
                }
                else if (lastTimeChangeEnergy.AddSeconds(secondsToRecoverEnergy * energyIncrease) < WorldTimeAPI.Now)
                {
                    //technical only period regular add 1 energy run here
                    //case recover natural
                    double timeToNextEnergy = GetTimeToNextEnergy();
                    if(timeToNextEnergy < secondsToRecoverEnergy)
                    {
                        //not enough 1 energy
                        lastTimeChangeEnergy = WorldTimeAPI.Now.AddSeconds(-timeToNextEnergy);
                    }
                    else
                    {
                        lastTimeChangeEnergy = WorldTimeAPI.Now;
                    }    
                }
                else
                {
                    //case deduct energy
                    //case add energy
                    //do nothing
                }
            }
        }

        public double GetSecondsOfRest()
        {
            DateTime now = WorldTimeAPI.Now;
            TimeSpan timeDifference = now - lastTimeChangeEnergy;
            return timeDifference.TotalSeconds;
        }    

        public int GetRestEnergyRegeneration(int currentEnergy)
        {
            int maxEnergy = GameDatabase.instance.energySO.maxEnergy;
            float secondsToRecoverEnergy = GameDatabase.instance.energySO.recoverTimeEnergy * 60f;

            if (currentEnergy >= maxEnergy) return 0;
            double totalSeconds = GetSecondsOfRest();
            int increaseEnergy = (int)(totalSeconds / secondsToRecoverEnergy);
            if (currentEnergy + increaseEnergy <= maxEnergy) return increaseEnergy;

            return maxEnergy - currentEnergy;

        }

        public double GetTimeToNextEnergy()
        {
            //amount second for next energy
            double secondsToNextEnergy = GameDatabase.instance.energySO.recoverTimeEnergy * 60f - (WorldTimeAPI.Now - lastTimeChangeEnergy).TotalSeconds;
            //if secondsToNextEnergy > 0 return secondsToNextEnergy else return time to recover 1 energy
            return secondsToNextEnergy > 0 ? secondsToNextEnergy : GameDatabase.instance.energySO.recoverTimeEnergy * 60f;    
        }

        public bool IsResetRemain()
        {
            DateTime now = WorldTimeAPI.Now;
            if (now.Date > firstTimeLoginEnergyPanel.Date)
            {
                firstTimeLoginEnergyPanel = now;
                return true;
            }
            return false;
        }    
    }

    [System.Serializable]
    public class DataSaveIdleReward
    {
        public DateTime firstTimeLogin = DateTime.MinValue;

        public int remainingAds = 1;
        public int remainingEnergy = 3;

        public bool IsResetQuickRewardRemaining()
        {
            DateTime now = WorldTimeAPI.Now;
            if(now.Date > firstTimeLogin.Date)
            {
                firstTimeLogin = now;
                remainingAds = 1;
                remainingEnergy = 3;
                return true;
            }    
            return false;
        }
#if UNITY_EDITOR

        [Button]
        public void ResetRemain()
        {
            firstTimeLogin = DateTime.MinValue;
            remainingAds = 1;
            remainingEnergy = 3;
        }
#endif


    }


}