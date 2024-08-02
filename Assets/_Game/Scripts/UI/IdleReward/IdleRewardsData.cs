using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.UI
{
    [System.Serializable]
    public class IdleRewardsData
    {
        public int idleSecondsMax = 8 * 60 * 60;

        public List<IdleRewardsConfig> idleRewardsConfigs;

        public int GetGoldEveryTwoHours()
        {
            int mapUnlocked = GameDatabase.instance.playerDataVariable.Value.dataMap.mapUnlocked;
            if(idleRewardsConfigs != null)
            {
                IdleRewardsConfig idleRewardsConfig = idleRewardsConfigs.FirstOrDefault(x => x.chapter == mapUnlocked);
                if (idleRewardsConfig == null)
                {
                    idleRewardsConfig = idleRewardsConfigs.Last();
                }
                foreach (IdleRewardProduce idleRewardProduce in idleRewardsConfig.idleProduceRewards)
                {
                    if (idleRewardProduce.reward is ItemInventoryReward invenReward && invenReward.item == GameDatabase.instance.goldItem)
                    {
                        return (int)(idleRewardProduce.rateOnSecond * 7200);
                    }
                }
            }    
            return 1000;
        }    
    }


    [System.Serializable]
    public class IdleRewardsConfig
    {
        public int chapter;
        public List<IdleRewardProduce> idleProduceRewards;
    }

    [System.Serializable]
    public class IdleRewardProduce
    {
        public float rateOnSecond;
        [SerializeReference] public IRewardCanModify reward;
    }

    [System.Serializable]
    public class IdleRewardCalculate : IModifyReward
    {
        public float rateOnSecond;
        public float maxTimeCalculate;
        public DateTime lastDateTime;
        public DateTime timeCalculate = DateTime.MinValue;

        public DateTime TimeCalculate =>
            timeCalculate == DateTime.MinValue ? WorldTimeAPI.Now : timeCalculate;

        public float extraTime;
        public float existsAmount;
        private float oddTime;
        public float OddTime => oddTime;
        private float oddProduct;
        public float OddProduct => oddProduct;

        public int GetAmount(int amount)
        {
            var newAmount =
                (
                    Mathf.Min(maxTimeCalculate, (float)TimeCalculate.Subtract(lastDateTime).TotalSeconds)
                    + extraTime) *
                rateOnSecond + existsAmount;
            var roundAmount = Mathf.FloorToInt((float)newAmount);
            oddProduct = (float)(newAmount - roundAmount);
            oddTime = rateOnSecond <= 0 ? 0 : ((float)((newAmount - roundAmount) / rateOnSecond));
            return roundAmount;
        }

        public IModifyReward Clone()
        {
            return new IdleRewardCalculate()
            {
                rateOnSecond = rateOnSecond,
                maxTimeCalculate = maxTimeCalculate,
                lastDateTime = lastDateTime,
                extraTime = extraTime,
                existsAmount = existsAmount,
                oddTime = oddTime,
                oddProduct = oddProduct,
                timeCalculate = timeCalculate
            };
        }

        public float GetRemainTime()
        {
            return rateOnSecond <= 0 ? -1 : (1f / rateOnSecond) - OddTime;
        }

        public float GetRemainProduct()
        {
            return oddProduct;
        }

        public string GetSpeed()
        {
            return $"{Math.Round((rateOnSecond / (60f * 60f)), 2).ToString(CultureInfo.CurrentCulture)}/h";
        }
    }

    [System.Serializable]
    public class IdleRewardDataSave
    {
        public DateTime lastDateTimeClaim = DateTime.MinValue;
        public List<IdleRewardClaimInfo> claimInfo = new();

    }


    public class IdleRewardClaimInfo
    {
        public DateTime timeStartIdle = DateTime.MinValue;
        public DateTime lastDateTimeCalculate = DateTime.MinValue;
        public float canClaimAmount;
    }
}