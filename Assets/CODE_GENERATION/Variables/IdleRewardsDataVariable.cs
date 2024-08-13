using System;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.UI;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AdaptivePerformance.Simulator.Editor;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class IdleRewardsDataEvent : UnityEvent<IdleRewardsData>
    {
    }

    [CreateAssetMenu(
        fileName = "IdleRewardsDataVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "IdleRewardsData",
        order = 120)]
    public class IdleRewardsDataVariable : BaseVariable<IdleRewardsData, IdleRewardsDataEvent>
        , MMEventListener<FeatureUnLock>
        , MMEventListener<ResultWinEvent>
    {
        public GameEvent eventDataReady;
        public SimpleLockFeature simpleLockFeature;
        public float testSpeed = 1;
        public PlayerDataVariable playerDataVariable;
        public PlayerData PlayerData => playerDataVariable.Value;

        public IdleRewardDataSave saveData = null;

        public IdleRewardDataSave SaveData => saveData;
        private List<IRewardCanModify> _rewardsList;
        public List<IRewardCanModify> RewardsList => _rewardsList;
        private DateTime timeHasReward = DateTime.MaxValue;
        public DateTime TimeHasReward => timeHasReward;
        private int _currentChapter = 1;

        public float MaxIdleTime => Value.idleSecondsMax / testSpeed;

        private void OnEnable()
        {
            eventDataReady.AddListener(OnDataReady);
        }


        private void OnDisable()
        {
            eventDataReady.RemoveListener(OnDataReady);
            MMEventManager.RemoveListener<FeatureUnLock>(this);
            MMEventManager.RemoveListener<ResultWinEvent>(this);
        }

        private void OnDataReady()
        {
            saveData = null;
            MMEventManager.AddListener<FeatureUnLock>(this);
            MMEventManager.AddListener<ResultWinEvent>(this);
            LoadData();
        }

        private DateTime TimeNow => WorldTimeAPI.Now;

        private IdleRewardsConfig GetCurrentIdleRewardConfig()
        {
            var bestClearChapter = PlayerData.dataMap.mapUnlocked;
            bestClearChapter = Mathf.Max(1, bestClearChapter);
            var rewardsConfig = Value.idleRewardsConfigs?.LastOrDefault(x => x.chapter <= bestClearChapter);
            return rewardsConfig;
        }

        public List<IReward> GetCurrentQuickRewardConfig()
        {
            IdleRewardsConfig idleRewardsConfig = GetCurrentIdleRewardConfig();
            List<IReward> rewards = new List<IReward>();
            foreach(IdleRewardProduce idleRewardProduce in idleRewardsConfig.idleProduceRewards)
            {
                int quantity = (int)Math.Floor(idleRewardProduce.rateOnSecond * 60 * 60 * 4);
                if(quantity > 0)
                {
                    IReward r = idleRewardProduce.reward.Clone();
                    if(r is IRewardCanModify rewardCanModify)
                    {
                        rewardCanModify.SetModifyCtrl(null);
                    }    
                    if (r is ItemInventoryReward invenReward)
                    {
                        invenReward.amount = quantity;
                        rewards.Add(invenReward);

                    }
                    else if (r is PackageReward packageReward)
                    {
                        packageReward.amount = quantity;
                        rewards.Add(packageReward);
                    }
                }    
               
            }    

            return rewards;
        }    
        [Button]
        public void LoadData()
        {
            Debug.Log("IdleRewardsDataVariable Load");
            saveData = PlayerData.idleRewards;
            _rewardsList = new List<IRewardCanModify>();
            if (saveData == null || saveData.claimInfo.Count == 0)
            {
                UnlockIdleFeature();
            }

            // if (simpleLockFeature != null && !simpleLockFeature.IsAvailable())
            // {
            //     return;
            // }


            // var bestClearChapter = PlayerData.ZoneInfoSave.GetBestZoneIndex();
            var rewardsConfig = GetCurrentIdleRewardConfig();
            _currentChapter = PlayerData.dataMap.mapUnlocked;
            if (rewardsConfig == null)
            {
                rewardsConfig = Value.idleRewardsConfigs[^1];
            }

            timeHasReward = DateTime.MaxValue;
            int count = 0;
            foreach (var r in rewardsConfig.idleProduceRewards)
            {
                var saveInfo = saveData.claimInfo.Count > count ? saveData.claimInfo[count] : new IdleRewardClaimInfo();
                var lastTimeCalculate = saveInfo.lastDateTimeCalculate == DateTime.MinValue
                    ? TimeNow
                    : saveInfo.lastDateTimeCalculate;
                var timeIdle = lastTimeCalculate
                    .Subtract(saveInfo.timeStartIdle == DateTime.MinValue ? TimeNow : saveInfo.timeStartIdle)
                    .TotalSeconds;
                var newMod = new IdleRewardCalculate()
                {
                    rateOnSecond = r.rateOnSecond * testSpeed,
                    lastDateTime = lastTimeCalculate,
                    maxTimeCalculate = Mathf.Max(0, (float)(MaxIdleTime - timeIdle)),
                    // extraTime = saveData.canClaimAmount.Count() > count ? saveData.canClaimAmount[count] : 0f
                    existsAmount = saveInfo.canClaimAmount
                };
                count++;
                r.reward.SetModifyCtrl(newMod);
                _rewardsList.Add(r.reward);

                if (timeHasReward != DateTime.MinValue)
                {
                    if (newMod.GetAmount(-1) > 0)
                    {
                        timeHasReward = DateTime.MinValue;
                    }
                    else
                    {
                        var remain = newMod.GetRemainTime();
                        if (remain >= 0)
                        {
                            if (TimeNow.AddSeconds(remain) < timeHasReward)
                            {
                                timeHasReward = TimeNow.AddSeconds(remain);
                            }
                        }
                        else
                        {
                            timeHasReward = DateTime.MaxValue;
                        }
                    }
                }
            }
        }

        public void UnlockIdleFeature()
        {
            saveData = new IdleRewardDataSave();
            PlayerData.idleRewards = saveData;
            saveData.claimInfo = new List<IdleRewardClaimInfo>();
            saveData.lastDateTimeClaim = TimeNow;
            var currentConfig = GetCurrentIdleRewardConfig();
            foreach (var r in currentConfig.idleProduceRewards)
            {
                saveData.claimInfo.Add(new IdleRewardClaimInfo()
                {
                    timeStartIdle = TimeNow,
                    lastDateTimeCalculate = TimeNow
                });
            }

            // LoadData();
            Debug.Log($"{_rewardsList.Count}");
        }

        [Button]
        public void CalculateRewards()
        {
            if (_rewardsList == null || _rewardsList.Count == 0)
            {
                LoadData();
            }

            foreach (var r in _rewardsList)
            {
                Debug.Log($"Idle Reward Current {r.GetName()} : {r.GetText()}");
            }
        }

        [Button]
        public void ClaimRewards()
        {
            CalculateRewards();
            saveData.claimInfo.Clear();
            foreach (var r in _rewardsList)
            {
                r.GetText(); //trigger calculate
                var mod = ((IdleRewardCalculate)r.GetModifyCtrl());
                var oddTime = mod.OddProduct;
                saveData.claimInfo.Add(new IdleRewardClaimInfo()
                {
                    canClaimAmount = oddTime,
                    // timeStartIdle = TimeNow.AddSeconds(oddTime * mod.rateOnSecond), //convert odd product to time
                    timeStartIdle = TimeNow, //convert odd product to time
                    lastDateTimeCalculate = TimeNow
                });
                Debug.Log($"Idle Reward Current {r.GetName()} : {r.GetText()} OddProduct :{oddTime}");
            }

            saveData.lastDateTimeClaim = TimeNow;
            LoadData(); //recalculate time to has reward
        }

        //calculate reward for claim and lock data
        /*public List<IReward> CalculateRewardsForClaim()
        {
            if (_rewardsList == null || _rewardsList.Count == 0)
            {
                LoadData();
            }

            var rewardLst = new List<IReward>();
            saveData.claimInfo.Clear();
            timeHasReward = DateTime.MaxValue;
            float minRemainTime = -1;
            foreach (var r in _rewardsList)
            {
                var rClone = (IRewardCanModify)r.Clone();
                rewardLst.Add(rClone);
                var mod = (IdleRewardCalculate)rClone.GetModifyCtrl();
                mod.timeCalculate = TimeNow; //lock time calculate
                mod.GetAmount(-1); //trigger calculate
                var oddTime = mod.OddProduct;
                saveData.canClaimAmount.Add(oddTime);
                var timeRemain = mod.GetRemainTime();
                if (minRemainTime == -1 || timeRemain < minRemainTime)
                {
                    minRemainTime = timeRemain;
                }
                // Debug.Log($"Idle Reward Current {r.GetName()} : {r.GetText()} OddTime :{oddTime}");
            }

            timeHasReward = TimeNow.AddSeconds(minRemainTime);

            saveData.lastDateTimeCalculate = TimeNow;
            LoadData(); //reload with new time
            return rewardLst;
        }*/

        [Button]
        private void DoUnlockIdleRewardsFeature()
        {
            MMEventManager.TriggerEvent(new FeatureUnLock()
            {
                idFeature = simpleLockFeature.idFeature
            });
        }


        public void OnMMEvent(ResultWinEvent eventType)
        {
            if (_currentChapter != PlayerData.dataMap.mapUnlocked)
            {
                DoUnlockChapter();
            }
        }

        [Button]
        private void DoUnlockChapter()
        {
            // if (!simpleLockFeature.IsAvailable()) return;
            // PlayerData.dataMap.mapUnlocked += 1;


            for (int i = 0; i < _rewardsList.Count; i++)
            {
                var r = _rewardsList[i];
                r.GetText(); //trigger calculate
                var mod = ((IdleRewardCalculate)r.GetModifyCtrl());
                var oddTime = mod.OddProduct;

                saveData.claimInfo[i].canClaimAmount = mod.GetAmount(-1) + oddTime;
                saveData.claimInfo[i].lastDateTimeCalculate = TimeNow;
                Debug.Log($"Idle Reward Current {r.GetName()} : {r.GetText()} OddProduct :{oddTime}");
            }

            var currentConfig = GetCurrentIdleRewardConfig();

            for (int i = 0; i < currentConfig.idleProduceRewards.Count; i++)
            {
                var r = currentConfig.idleProduceRewards[i];
                var currentData = PlayerData.idleRewards.claimInfo.Count > i
                    ? PlayerData.idleRewards.claimInfo[i]
                    : null;
                if (currentData == null)
                {
                    currentData = new IdleRewardClaimInfo()
                    {
                        timeStartIdle = TimeNow,
                        lastDateTimeCalculate = TimeNow
                    };
                    saveData.claimInfo.Add(currentData);
                }
            }

            LoadData(); //trigger reload reward list
        }

        public void OnMMEvent(FeatureUnLock eventType)
        {
            if (eventType.idFeature == simpleLockFeature.idFeature)
            {
                simpleLockFeature.ProcessUnlock();
                UnlockIdleFeature();
            }
        }

#if UNITY_EDITOR

        #region database

        [FoldoutGroup("Database Import")] [SerializeReference]
        public List<IRewardCanModify> templatesRewards;

        [FoldoutGroup("Database Import")]
        [Button]
        public void LoadDatabase()
        {
            var data = Bgdb_IdleRewards.FindEntities(x => true);
            var newRewardsConfig = new List<IdleRewardsConfig>();
            for (int i = 0; i < data.Count; i++)
            {
                var d = data[i];
                var newConfig = new IdleRewardsConfig()
                {
                    chapter = d.Bgdb_chapter,
                    idleProduceRewards = new List<IdleRewardProduce>()
                };
                newRewardsConfig.Add(newConfig);

                float rate = d.Bgdb_gold / (60f * 60f);
                if (IsCanProduce(rate))
                {
                    newConfig.idleProduceRewards.Add(new IdleRewardProduce()
                    {
                        rateOnSecond = rate,
                        reward = (IRewardCanModify)templatesRewards[0].Clone()
                    });
                }

                rate = d.Bgdb_exp / (60f * 60f);
                if (IsCanProduce(rate))
                {
                    newConfig.idleProduceRewards.Add(new IdleRewardProduce()
                    {
                        rateOnSecond = rate,
                        reward = (IRewardCanModify)templatesRewards[1].Clone()
                    });
                }

                rate = 1f / (d.Bgdb_fragment * 60f);
                if (IsCanProduce(rate))
                {
                    newConfig.idleProduceRewards.Add(new IdleRewardProduce()
                    {
                        rateOnSecond = rate,
                        reward = (IRewardCanModify)templatesRewards[2].Clone()
                    });
                }

                rate = 1f / (d.Bgdb_equipment * 60f);
                if (IsCanProduce(rate))
                {
                    newConfig.idleProduceRewards.Add(new IdleRewardProduce()
                    {
                        rateOnSecond = rate,
                        reward = (IRewardCanModify)templatesRewards[3].Clone()
                    });
                }
            }

            Value.idleRewardsConfigs = newRewardsConfig;
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssetIfDirty(this);
        }

        private bool IsCanProduce(float rate)
        {
            return rate > 0 && (MaxIdleTime * rate > 1);
        }

        #endregion

#endif
    }
}