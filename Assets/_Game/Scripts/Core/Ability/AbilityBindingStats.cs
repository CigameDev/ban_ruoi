using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilityBindingStats : MonoBehaviour,IUpdateData
    {
        private bool _allowPlay = false;
        [SerializeReference] public List<AbilityStatsConfig> abilityStatsConfigs = new();

        private IDamager _statsHolder;

        public IDamager StatsHolder
        {
            get
            {
                if (_statsHolder == null)
                {
                    _statsHolder = statsHolderTrans == null ? GetComponent<IDamager>() : statsHolderTrans.GetComponent<IDamager>();
                }

                return _statsHolder;
            }
        }

        public Transform statsHolderTrans;


        private void Awake()
        {
            _allowPlay = false;
        }

        private void Start()
        {
            _allowPlay = true;
            // PerformBindingStats();
        }

        private void PerformBindingStats()
        {
            Debug.Log("TTT Upgrade Shot ctrl PerformBindingStats");
            if ((abilityStatsConfigs?.Count ?? 0) == 0) return;
            var configs = abilityStatsConfigs.OrderBy(x => x.abiGetValueConfig != null ? 1 : 0).ThenBy(x => x.statType);

            StatType statType = StatType.none;
            var abiStatsHolder = StatsHolder.GetOwner();
            float valueStats = 0;
            foreach (var c in configs)
            {
                if (c.abiGetValueConfig != null)
                {
                    statType = StatType.none;
                    float getValue;
                    if (c.abiGetValueConfig.GetValue(StatsHolder, out getValue))
                    {
                        valueStats = getValue;
                    }
                }
                else if (statType == StatType.none || statType != c.statType)
                {
                    statType = c.statType;
                    valueStats = abiStatsHolder.GetStatValue(statType);
                }

                c.configAbility?.DoConfig(StatsHolder, valueStats, c.abiConfigAction);
            }
        }

        public void UpdateData()
        {
            if (_allowPlay)
            {
                PerformBindingStats();
                _allowPlay = false;
            }
        }
    }

    [System.Serializable]
    public class AbilityStatsConfig
    {
        public StatType statType;
        [SerializeReference] public IAbiGetValueConfig abiGetValueConfig;
        [SerializeReference] public IConfigAbility configAbility;
        [SerializeReference] public IAbiConfigAction abiConfigAction;
    }

    #region IAbiGetValueConfig

    public interface IAbiGetValueConfig
    {
        bool GetValue(IDamager damager, out float value);
    }

    [Serializable]
    public class AbiGetCustomStats : IAbiGetValueConfig
    {
        public string key;

        public bool GetValue(IDamager damager, out float value)
        {
            value = 0f;
            var statsHolder = damager.GetOwner();
            var optionalStats = statsHolder.statSettings.optionValues;
            if (optionalStats != null && optionalStats.ContainsKey(key))
            {
                try
                {
                    value = Convert.ToSingle(optionalStats[key]);
                    return true;
                }
                catch (Exception)
                {
                    Debug.LogError($"Failed Convert Custom stats {key}");
                    return false;
                }
            }

            return false;
        }
    }

    #endregion

    #region config action

    public interface IAbiConfigAction
    {
        void DoConfig(object target, float value);
    }

    [Serializable]
    public class AbiConfigSkillCooldown : IAbiConfigAction
    {
        public void DoConfig(object target, float value)
        {
            if (target is UbhShotCtrl shotCtrl)
            {
                shotCtrl.expectCooldown = value;
            }
        }
    }


    [Serializable]
    public class AbiConfigSkillBulletNumber : IAbiConfigAction
    {
        public void DoConfig(object target, float value)
        {
            if (target is UbhBaseShot shot)
            {
                shot._BulletNum = (int)value;
            }
        }
    }

    #endregion

    #region select target config

    public interface IConfigAbility
    {
        void DoConfig(IDamager damager, float value,
            IAbiConfigAction abiConfigAction);
    }


    [Serializable]
    public class AbiConfigTargetShotCtrl : IConfigAbility
    {
        public UbhShotCtrl shotCtrl;

        public void DoConfig(IDamager damager, float value, IAbiConfigAction abiConfigAction)
        {
            abiConfigAction?.DoConfig(shotCtrl,value);
        }
    }

    [Serializable]
    public class AbiConfigRuntimeCtrlFirstShotCtrl : IConfigAbility
    {
        public void DoConfig(IDamager damager, float value,
            IAbiConfigAction abiConfigAction)
        {
            if (damager is AbilityShooterRuntimeController abilityShooterRuntime)
            {
                var shotCtrl = abilityShooterRuntime._shotControllers?.FirstOrDefault();
                if (shotCtrl != null)
                {
                    abiConfigAction?.DoConfig(shotCtrl, value);
                }
            }
        }
    }

    [Serializable]
    public class AbiConfigRuntimeCtrlAllShot : IConfigAbility
    {
        public void DoConfig(IDamager damager, float value,
            IAbiConfigAction abiConfigAction)
        {
            if (damager is AbilityShooterRuntimeController abilityShooterRuntime)
            {
                foreach (var shotCtrl in abilityShooterRuntime._shotControllers)
                {
                    foreach (var shot in shotCtrl._ShotList)
                    {
                        abiConfigAction.DoConfig(shot._ShotObj, value);
                    }
                }
            }
        }
    }

    #endregion
}