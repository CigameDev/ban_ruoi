using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;
using Sirenix.Serialization;
using SpaceShip.SO_Data;
using Unity.VisualScripting;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SpaceShip.Core
{
    [System.Serializable]
    public abstract class AbilityUpgradeController<T> : IAbilityUpgradeController
        where T : AbilityUpgradeController<T>, new()
    {
        protected AbilityShooterRuntimeController _abilityRuntimeCtrl;
        public int priority;
        private bool _isUpgraded;


        public virtual void Init()
        {
        }

        public virtual void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            _abilityRuntimeCtrl = abilityShooterRuntimeController;
            _isUpgraded = false;
        }

        public virtual void Upgrade()
        {
            DoUpgrade();
            _isUpgraded = true;
        }

        protected abstract void DoUpgrade();

        public virtual void DownGrade()
        {
            if (!_isUpgraded) return;
            DoDownGrade();
        }

        public int GetPriority()
        {
            return priority;
        }

        public void SetPriority(int priority)
        {
            this.priority = priority;
        }

        protected abstract void DoDownGrade();


        public virtual IAbilityUpgradeController Clone()
        {
            var controller = new T();
            controller.priority = priority;
            return controller;
        }
    }

    public interface IAbilityUpgradeController
    {
        IAbilityUpgradeController Clone();

        void Init(AbilityShooterRuntimeController abilityShooterRuntimeController);

        void Upgrade();

        void DownGrade();
        int GetPriority();

        void SetPriority(int priority);
    }

    #region upgrade shot ctrl

    [System.Serializable]
    public class AbilityUpgradeShotCtrlParam : AbilityUpgradeController<AbilityUpgradeShotCtrlParam>
    {
        public ValueModified valueModified;
        public ShotCtrlParam targetParam = ShotCtrlParam.DelayShot;
        private List<UbhBaseShot> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    float originValue = 0f;
                    bool isModify = true;
                    switch (targetParam)
                    {
                        case ShotCtrlParam.DelayShot:
                            originValue = shot._AfterDelay;
                            shot._AfterDelay = valueModified.GetValue(originValue);
                            break;
                        case ShotCtrlParam.ConditionRate:
                            if (shot._ShotObj is ConditionShooter conditionShooter)
                            {
                                originValue = conditionShooter.rate;
                                conditionShooter.rate = valueModified.GetValue(originValue);
                            }

                            break;
                        case ShotCtrlParam.AutoRelease:
                            originValue = shot._ShotObj._AutoReleaseTime;
                            shot._ShotObj._AutoReleaseTime = valueModified.GetValue(originValue);
                            break;
                        default:
                            isModify = false;
                            break;
                    }

                    if (isModify)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shot._ShotObj);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    var indexShot = _baseShots.FindIndex(x => x == shot._ShotObj);
                    if (indexShot > -1)
                    {
                        switch (targetParam)
                        {
                            case ShotCtrlParam.DelayShot:
                                shot._AfterDelay = _originValue[indexShot];
                                break;
                            case ShotCtrlParam.ConditionRate:
                                if (shot._ShotObj is ConditionShooter conditionShooter)
                                {
                                    conditionShooter.rate = _originValue[indexShot];
                                }

                                break;
                            case ShotCtrlParam.AutoRelease:
                                shot._ShotObj._AutoReleaseTime = _originValue[indexShot];
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        Debug.LogError("Should found shot");
                    }

                    _baseShots.RemoveAt(indexShot);
                    _originValue.RemoveAt(indexShot);
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotCtrlParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.targetParam = this.targetParam;
            return clone;
        }

        public enum ShotCtrlParam
        {
            DelayShot,
            ConditionRate,
            AutoRelease
        }
    }

    #endregion

    #region upgrade shooter

    [System.Serializable]
    public class AbilityUpgradeShooterBetweenDelay : AbilityUpgradeController<AbilityUpgradeShooterBetweenDelay>
    {
        public ValueModified valueModified;
        private List<ILinearConfig> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<ILinearConfig>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is ILinearConfig shotLinear)
                    {
                        _originValue.Add(shotLinear.GetBetweenDelay());
                        _baseShots.Add(shotLinear);
                        shotLinear.UpdateBetweenDelay(valueModified.GetValue(shotLinear.GetBetweenDelay()));
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].UpdateBetweenDelay(_originValue[i]);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterBetweenDelay)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }

    [System.Serializable]
    public class AbilityUpgradeShooterWayNum : AbilityUpgradeController<AbilityUpgradeShooterWayNum>
    {
        public ValueModified valueModified;
        private List<ISpreadConfig> _baseShots = new();
        private List<int> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<ISpreadConfig>();
            _originValue = new List<int>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is ISpreadConfig spreadConfig)
                    {
                        _originValue.Add(spreadConfig.GetCurrentWayNum());
                        _baseShots.Add(spreadConfig);
                        spreadConfig.UpdateWayNum((int)valueModified.GetValue(spreadConfig.GetCurrentWayNum()), true);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].UpdateWayNum(_originValue[i], true);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterWayNum)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }

    [System.Serializable]
    public class AbilityUpgradeShooterBulletNumber : AbilityUpgradeController<AbilityUpgradeShooterBulletNumber>
    {
        public ValueModified valueModified;
        private List<UbhBaseShot> _baseShots = new();
        private List<int> _changeAmount;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _changeAmount = new List<int>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    _changeAmount.Add((int)valueModified.GetValue(shot._ShotObj._BulletNum) - shot._ShotObj._BulletNum);
                    _baseShots.Add(shot._ShotObj);
                    shot._ShotObj._BulletNum += _changeAmount[^1];
                    if (shot._ShotObj is ENwayShot wNwayShot)
                    {
                        wNwayShot._WayNum = shot._ShotObj._BulletNum;
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i]._BulletNum -= _changeAmount[i];
                if (_baseShots[i] is ENwayShot wNwayShot)
                {
                    wNwayShot._WayNum = _baseShots[i]._BulletNum;
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterBulletNumber)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }


    [System.Serializable]
    public class AbilityUpgradeShooterLaserParam : AbilityUpgradeController<AbilityUpgradeShooterLaserParam>
    {
        public ValueModified valueModified;
        public LaserParam laserParam;
        private List<ILaserConfig> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<ILaserConfig>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is ILaserConfig shotLaser)
                    {
                        bool valid = true;
                        float originValue = 0f;
                        switch (laserParam)
                        {
                            case LaserParam.Duration:
                                originValue = shotLaser.GetCurrentLaserDuration();
                                shotLaser.UpdateLaserDuration(valueModified.GetValue(originValue));
                                break;
                            case LaserParam.SizeWidth:

                                break;
                            default:
                                valid = false;
                                break;
                        }

                        if (valid)
                        {
                            _originValue.Add(originValue);
                            _baseShots.Add(shotLaser);
                        }
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                switch (laserParam)
                {
                    case LaserParam.Duration:
                        _baseShots[i].UpdateLaserDuration(_originValue[i]);
                        break;
                    case LaserParam.SizeWidth:
                        // _baseShots[i].UpdateLaserDuration(_originValue[i]);
                        break;
                    default:
                        return;
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterLaserParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.laserParam = this.laserParam;
            return clone;
        }


        public enum LaserParam
        {
            Duration,
            SizeWidth
        }
    }

    [System.Serializable]
    public class AbilityUpgradeShooterParam : AbilityUpgradeController<AbilityUpgradeShooterParam>
    {
        public ValueModified valueModified;
        public ShooterParam shooterParam;
        private List<UbhBaseShot> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    bool valid = true;
                    float originValue = 0f;
                    switch (shooterParam)
                    {
                        case ShooterParam.ThunderDuration:
                            if (shot._ShotObj is ThunderShooter thunderShooter)
                            {
                                originValue = thunderShooter.duration;
                                thunderShooter.duration = valueModified.GetValue(originValue);
                            }

                            break;
                        default:
                            valid = false;
                            break;
                    }

                    if (valid)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shot._ShotObj);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                switch (shooterParam)
                {
                    case ShooterParam.ThunderDuration:
                        ((ThunderShooter)_baseShots[i]).duration = _originValue[i];
                        break;
                    default:
                        return;
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.shooterParam = this.shooterParam;
            return clone;
        }

        public enum ShooterParam
        {
            ThunderDuration
        }
    }

    [System.Serializable]
    public class AbilityUpgradeShooterFindTarget : AbilityUpgradeController<AbilityUpgradeShooterFindTarget>
    {
        [SerializeReference] public ISelectPosition selectPosition;
        private List<ICustomFindTarget> _baseShots = new();
        private List<ISelectPosition> _originSelectPositions;

        protected override void DoUpgrade()
        {
            _baseShots = new List<ICustomFindTarget>();
            _originSelectPositions = new List<ISelectPosition>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is ICustomFindTarget iFindTarget)
                    {
                        _originSelectPositions.Add(iFindTarget.GetCurrentSelectTargetPattern());
                        _baseShots.Add(iFindTarget);
                        iFindTarget.UpdateSelectTargetPattern(
                            (ISelectPosition)SerializationUtility.CreateCopy(selectPosition));
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].UpdateSelectTargetPattern(_originSelectPositions[i]);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterFindTarget)base.Clone();
            clone.selectPosition = (ISelectPosition)SerializationUtility.CreateCopy(selectPosition);
            return clone;
        }
    }


    [System.Serializable]
    public class AbilityUpgradeShooterChangeState : AbilityUpgradeController<AbilityUpgradeShooterChangeState>
    {
        public string state;
        private List<UbhShotCtrl> _baseShots = new();
        private List<string> _originState;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhShotCtrl>();
            _originState = new List<string>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                if (shotCtrl.stateMachine != null)
                {
                    _baseShots.Add(shotCtrl);
                    _originState.Add(shotCtrl.stateMachine.CurrentState);
                    shotCtrl.stateMachine.ForceEnterState(state);
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].stateMachine.ForceEnterState(_originState[i]);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterChangeState)base.Clone();
            clone.state = state;
            return clone;
        }
    }

    [System.Serializable]
    public class AbilityUpgradeChangeState : AbilityUpgradeController<AbilityUpgradeChangeState>
    {
        public string state;
        private string _originState;

        protected override void DoUpgrade()
        {
            if (_abilityRuntimeCtrl.stateMachine != null)
            {
                _originState = _abilityRuntimeCtrl.stateMachine.CurrentState;
                _abilityRuntimeCtrl.stateMachine.ForceEnterState(state);
            }
        }

        protected override void DoDownGrade()
        {
            if (_abilityRuntimeCtrl.stateMachine != null)
            {
                _abilityRuntimeCtrl.stateMachine.ForceEnterState(_originState);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeChangeState)base.Clone();
            clone.state = state;
            return clone;
        }
    }

    /*[System.Serializable]
    public class AbilityUpgradeShooterPattern : AbilityUpgradeController<AbilityUpgradeShooterPattern>
    {
        [SerializeReference]
        public IShotPattern shotPattern;
        private List<ISwitchShotPattern> _baseShots = new();
        private List<IShotPattern> _originSelectPositions;

        protected override void DoUpgrade()
        {
            _baseShots = new List<ISwitchShotPattern>();
            _originSelectPositions = new List<IShotPattern>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is ISwitchShotPattern switchShotPattern )
                    {
                        _originSelectPositions.Add(switchShotPattern.GetCurrentShotPattern());
                        _baseShots.Add(switchShotPattern);
                        switchShotPattern.UpdateShotPattern((IShotPattern)SerializationUtility.CreateCopy(shotPattern));
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].UpdateShotPattern(_originSelectPositions[i]);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterPattern)base.Clone();
            clone.shotPattern = (IShotPattern)SerializationUtility.CreateCopy(shotPattern);
            return clone;
        }
    }*/

    #endregion

    [System.Serializable]
    public class AbilityUpgradeBulletDamage : AbilityUpgradeController<AbilityUpgradeBulletDamage>
    {
        public ValueModified valueModified;
        private CharacterStatComponentAgent _statsHolder;

        protected override void DoUpgrade()
        {
            // var mod = valueModified.Clone();
            // mod.owner = this;
            // _abilityRuntimeCtrl.AddDamageModified(mod);
            _statsHolder = LogicUtils.AddBuffStat(_abilityRuntimeCtrl.gameObject, valueModified, StatType.damage, this);
        }

        protected override void DoDownGrade()
        {
            // _abilityRuntimeCtrl.RemoveDamageModified(this);
            if (_statsHolder != null)
            {
                _statsHolder.RemoveStatModified(this);
            }
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeBulletDamage)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }

    #region bullet

    [System.Serializable]
    public class AbilityUpgradeBulletModel : AbilityUpgradeController<AbilityUpgradeBulletModel>
    {
        public GameObject prefabBullet;

        private List<UbhBaseShot> _baseShots = new();

        protected override void DoUpgrade()
        {
            _baseShots.Clear();
            foreach (var shot in _abilityRuntimeCtrl.GetComponentsInChildren<UbhBaseShot>())
            {
                _baseShots.Add(shot);
                shot.SupplyBullet = GetBulletPrefab;
            }
            // foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            // {
            //     foreach (var shot in shotCtrl._ShotList)
            //     {
            //     }
            // }
        }

        private GameObject GetBulletPrefab()
        {
            return prefabBullet;
        }

        protected override void DoDownGrade()
        {
            foreach (var shot in _baseShots)
            {
                if (shot.SupplyBullet == GetBulletPrefab)
                {
                    shot.SupplyBullet = null;
                }
            }

            _baseShots.Clear();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeBulletModel)base.Clone();
            clone.prefabBullet = this.prefabBullet;
            return clone;
        }
    }

    [System.Serializable]
    public class AbilityUpgradeBulletBehavior : AbilityUpgradeController<AbilityUpgradeBulletBehavior>
    {
        [SerializeReference] public IBulletBehavior bulletBehavior;

        private List<UbhBaseShot> _baseShots = new();
        private IBulletBehavior _cacheBulletBehavior;

        protected override void DoUpgrade()
        {
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    _baseShots.Add(shot._ShotObj);
                    _baseShots[^1].OnBulletReady += OnBulletReady;
                }
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            _cacheBulletBehavior = bulletBehavior.Clone();
            bullet.AddBulletBehavior(_cacheBulletBehavior);
        }


        protected override void DoDownGrade()
        {
            foreach (var shot in _baseShots)
            {
                shot.OnBulletReady -= OnBulletReady;
            }
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeBulletBehavior)base.Clone();
            clone.bulletBehavior = this.bulletBehavior.Clone();
            return clone;
        }
    }

    #endregion

    [System.Serializable]
    public class AbilityUpgradeAddShooter : AbilityUpgradeController<AbilityUpgradeAddShooter>
    {
        public GameObject prefabShooter;
        private List<UbhShotCtrl> _ubhShotCtrls;
        private GameObject _newShooter;

        public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            base.Init(abilityShooterRuntimeController);
            _newShooter = Object.Instantiate(prefabShooter, _abilityRuntimeCtrl.transform);
            _ubhShotCtrls = _newShooter.GetComponents<UbhShotCtrl>().ToList();
            _newShooter.gameObject.SetActive(false);
        }

        protected override void DoUpgrade()
        {
            _newShooter.gameObject.SetActive(true);
            // foreach (var s in _ubhShotCtrls)
            // {
            //     _abilityRuntimeCtrl.RegisterShotCtrl(s);
            // }
            _abilityRuntimeCtrl.RefreshShotControllerList();
        }

        protected override void DoDownGrade()
        {
            for (int i = _ubhShotCtrls.Count - 1; i >= 0; i--)
            {
                _ubhShotCtrls[i].gameObject.SetActive(false);
                _abilityRuntimeCtrl.UnRegisterShotCtrl(_ubhShotCtrls[i]);
            }
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeAddShooter)base.Clone();
            clone.prefabShooter = this.prefabShooter;
            return clone;
        }
    }


    [System.Serializable]
    public class AbilityUpgradeAddSubController : AbilityUpgradeController<AbilityUpgradeAddSubController>
    {
        [SerializeReference] public IAbilitySubController subController;

        public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            base.Init(abilityShooterRuntimeController);
            subController.Init(abilityShooterRuntimeController);
        }

        protected override void DoUpgrade()
        {
            subController.Active();
        }

        protected override void DoDownGrade()
        {
            subController.DeActive();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeAddSubController)base.Clone();
            clone.subController = this.subController.Clone();
            return clone;
        }
    }
}