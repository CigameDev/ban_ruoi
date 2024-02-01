using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using MEC;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
using StateMachine = Ilumisoft.VisualStateMachine.StateMachine;

namespace SpaceShip.Core
{
    public class AbilityShooterRuntimeController : MonoBehaviour,IDamager
    {
        private GameObject _owner;
        private PlaneController _planeController;
        [Unity.Collections.ReadOnly] public List<UbhShotCtrl> _shotControllers;
        public float damageMulti = 1f;
        public float abiExtraRawDamage;
        private float _ownerDamage;
        public List<ValueModified> valueModifieds = new();
        public List<IAbilitySubController> abilitySubControllers = new();
        public StateMachine stateMachine;
        
        private void Awake()
        {
            _shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
        }

        public void RefreshShotControllerList()
        {
            _shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
            foreach (var s in _shotControllers)
            {
                s.StopShotRoutine();
                s.StartShotRoutine();
            }
        }
        public void Init(GameObject owner)
        {
            _owner = owner;
            _planeController = owner.GetComponent<PlaneController>();
            // SetOwner(_planeController.GetOwner());
            Refresh();
        }

        public void Refresh()
        {
            RefreshUpgrade();
            SetOwner(_planeController.GetOwner());
            // _ownerDamage = _planeController.GetCurrentDamage();
            foreach (var shot in _shotControllers)
            {
                // shot.isCalculateDamage = true;
                // shot.Power = (_ownerDamage + GetFinalDamage()) * damageMulti;
                // shot.Power = GetFinalDamage(_ownerDamage * damageMulti + abiExtraRawDamage);
                shot.SetOwner(GetOwner());
            }
        }

        public void RegisterShotCtrl(UbhShotCtrl shotCtrl)
        {
            _shotControllers.Add(shotCtrl);
        }

        public void UnRegisterShotCtrl(UbhShotCtrl shotCtrl)
        {
            _shotControllers.RemoveAll(x => x == shotCtrl);
        }

        private float GetFinalDamage(float damage)
        {
            // var startDamage = (_ownerDamage + rawDamage) * damageMulti ;
            var startDamage = damage;
            var sortModified = valueModifieds.OrderByDescending(x => x.priority);
            foreach (var mod in sortModified)
            {
                startDamage = mod.GetValue(startDamage);
            }

            return startDamage;
        }

        public void AddDamageModified(ValueModified valueModified)
        {
            valueModifieds.Add(valueModified);
        }

        public void RemoveDamageModified(object owner)
        {
            valueModifieds.RemoveAll(x => x.owner == owner);
        }

        private void OnEnable()
        {
            // foreach (var shot in _shotControllers)
            // {
            // 	shot.OnBulletReady += OnBulletReady;
            // }
        }

        private void OnDisable()
        {
            // foreach (var shot in _shotControllers)
            // {
            // 	shot.OnBulletReady -= OnBulletReady;
            // }
        }

        private void OnBulletReady(UbhShotCtrl shotCtrl, UbhBullet ubhBullet)
        {
            // ubhBullet.onBulletHit = OnBulletHitTarget;
        }

        private bool OnBulletHitTarget(IBulletTarget targetHit, UbhBullet bullet)
        {
            return false;
        }

        private List<IAbilityUpgradeController> _abilityUpgradeControllers = new();

        public void Add(IAbilityUpgradeController newUpgradeController)
        {
            _abilityUpgradeControllers.Add(newUpgradeController);
            Refresh();
        }

        private void RefreshUpgrade()
        {
            var sortUpgrade = _abilityUpgradeControllers.OrderBy(x => x.GetPriority()).ToList();
            for (int i = sortUpgrade.Count - 1; i >= 0; i--)
            {
                sortUpgrade[i].DownGrade();
            }

            for (int i = 0; i < sortUpgrade.Count; i++)
            {
                sortUpgrade[i].Upgrade();
            }
        }

        public void AddAbilitySubController(IAbilitySubController subController)
        {
            abilitySubControllers.Add(subController);
        }

        public void RemoveAbilityController(IAbilitySubController subController)
        {
            abilitySubControllers.Remove(subController);
        }


        private void RefreshSubController()
        {
            var subCtrls = abilitySubControllers;
            for (int i = subCtrls.Count - 1; i >= 0; i--)
            {
                subCtrls[i].DeActive();
            }

            for (int i = 0; i < subCtrls.Count; i++)
            {
                subCtrls[i].Active();
            }
        }


        public CharacterStatComponent owner;
        
        
        private void LoadOwner()
        {
            if (owner == null)
            {
                // var statsCompAgent = GetComponent<CharacterStatComponentAgent>();
                // if (statsCompAgent)
                // {
                //     statsCompAgent.SetParent(owner);
                //     owner = statsCompAgent;
                // }
            }
        }
    
        public CharacterStatComponent GetOwner()
        {
            LoadOwner();
            return owner;
        }

        public void SetOwner(CharacterStatComponent characterStatComponent)
        {
            if (owner != null && owner is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
            {
                ownerAgent.SetParent(characterStatComponent);
            }
            else
            {
                owner = characterStatComponent;
            }
        }
    }

    [System.Serializable]
    public class ValueModified
    {
        public int priority;
        public float value;
        public ModifiedType modifiedType = ModifiedType.FlatAdd;
        public object owner;

        public StatModifier GetValue(StatType statType,object source)
        {
            switch (modifiedType)
            {
                case ModifiedType.FlatAdd: return new StatModifier(value,StatModType.Flat,statType,source);
                case ModifiedType.Multi: return new StatModifier(value,StatModType.PercentMult,statType,source);
                case ModifiedType.Fixed: return new StatModifier(value,StatModType.Fixed,statType,source);
                default: return new StatModifier(value,StatModType.Flat,statType,source);
            }
        }
        
        
        public float GetValue(float originValue)
        {
            switch (modifiedType)
            {
                case ModifiedType.FlatAdd: return originValue + value;
                case ModifiedType.Multi: return originValue * value;
                case ModifiedType.Fixed: return value;
                default: return originValue + value;
            }
        }

        public ValueModified Clone()
        {
            return new ValueModified()
            {
                priority = this.priority,
                value = this.value,
                modifiedType = this.modifiedType,
            };
        }
    }

    public enum ModifiedType
    {
        FlatAdd,
        Multi,
        Fixed
    }

    public interface IAbilitySubController
    {
        void Init(AbilityShooterRuntimeController abilityShooterRuntimeController);
        void DeActive();
        void Active();

        IAbilitySubController Clone();
    }

    [System.Serializable]
    public abstract class BaseAbilitySubController<T> : IAbilitySubController
        where T : BaseAbilitySubController<T>, new()
    {
        protected AbilityShooterRuntimeController _abilityShooterRuntime;

        public virtual void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            _abilityShooterRuntime = abilityShooterRuntimeController;
        }


        public void Active()
        {
            OnActive();
        }

        public void DeActive()
        {
            OnDeActive();
        }

        protected abstract void OnActive();
        protected abstract void OnDeActive();

        public virtual IAbilitySubController Clone()
        {
            var clone = new T();
            return clone;
        }
    }

    [System.Serializable]
    public class SwitchBulletDependShotRate : BaseAbilitySubController<SwitchBulletDependShotRate>
    {
        public GameObject prefabBullet;
        [MinValue(2)] public int everyNShot = 3;
        private int _countShot;
        private UbhBaseShot _shot;
        private Func<GameObject> _originSupplyBullet;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;

        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.OnFinishedShot += OnShotFinished;
            _originSupplyBullet = _shot.SupplyBullet;
        }

        private void OnShotFinished()
        {
            _countShot++;
            if (_countShot == (everyNShot - 1))
            {
                _shot.SupplyBullet = GetBullet;
                ApplyChangeShotParams();
            }

            if (_countShot >= (everyNShot))
            {
                _shot.SupplyBullet = _originSupplyBullet;
                UndoChangeShotParams();
                _countShot = 0;
            }
        }

        private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }

        private GameObject GetBullet()
        {
            return prefabBullet;
        }

        protected override void OnDeActive()
        {
            if (_shot != null)
            {
                _shot.OnFinishedShot -= OnShotFinished;
                _shot.SupplyBullet = _originSupplyBullet;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (SwitchBulletDependShotRate)base.Clone();
            clone.prefabBullet = this.prefabBullet;
            clone.everyNShot = this.everyNShot;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
    
    [System.Serializable]
    public class ShotExtraDependShotRate : BaseAbilitySubController<ShotExtraDependShotRate>
    {
        [MinValue(2)] public int everyNShot = 1;
        private int _countShot;
        private UbhBaseShot _shot;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        private bool _waitEndShot;
        public float delayTime = 0.3f;
        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.AlterFinishedShot += OnShotFinished;
        }

        private Action _callbackMemory;
        private void OnShotFinished(Action finishCallback)
        {
            _countShot++;
            
            
            if (_waitEndShot)
            {
                _waitEndShot = false;
                UndoChangeShotParams();
                _countShot = 0;
                _callbackMemory?.Invoke();
                _callbackMemory = null;
                return;
            }
            
            if (!_waitEndShot && _countShot == (everyNShot - 1))
            {
                _callbackMemory = finishCallback;
                ApplyChangeShotParams();
                _waitEndShot = true;
                Timing.CallDelayed(delayTime, Segment.Update, () =>
                {
                    _shot.Shot(true);
                });
            }
            else
            {
                finishCallback?.Invoke();
            }

            
        }

        private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }
        protected override void OnDeActive()
        {
            if (_shot != null)
            {
                _shot.AlterFinishedShot -= OnShotFinished;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (ShotExtraDependShotRate)base.Clone();
            clone.everyNShot = this.everyNShot;
            clone.delayTime = this.delayTime;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            return clone;
        }
    }

    [System.Serializable]
    public class AddSubShooterDependShotAfterTime : BaseAbilitySubController<AddSubShooterDependShotAfterTime>
    {
        public GameObject prefabShooter;
        public float delay = 1f;
        private UbhBaseShot _shot;
        private UbhBaseShot _subShot;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        [SerializeReference] public List<IBulletBehavior> bulletBehaviors;

        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.OnFinishedShot += OnShotFinished;
            _subShot = Object.Instantiate(prefabShooter, _shot.transform).GetComponent<UbhBaseShot>();
            _subShot.OnBulletReady += OnBulletReady;
            foreach (var m in modifiedShotParams)
            {
                m.DoModified(_subShot);
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            foreach (var b in bulletBehaviors)
            {
                bullet.AddBulletBehavior(b.Clone());
            }
        }

        private void OnShotFinished()
        {
            var sequence = DOTween.Sequence();
            sequence.AppendInterval(delay).AppendCallback(() => { _subShot.Shot(); });
        }

        private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }

        protected override void OnDeActive()
        {
            if (_subShot != null)
            {
                _shot.OnFinishedShot -= OnShotFinished;
                _subShot.OnBulletReady -= OnBulletReady;
                Object.Destroy(_subShot.gameObject);
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (AddSubShooterDependShotAfterTime)base.Clone();
            clone.prefabShooter = this.prefabShooter;
            clone.delay = this.delay;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            clone.bulletBehaviors = bulletBehaviors.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
    
    [System.Serializable]
    public class SubControllerIncreaseLifeTimeBullet : BaseAbilitySubController<SubControllerIncreaseLifeTimeBullet>
    {
        public ValueModified valueModified;
        private List<int> _originValue;
        private List<UbhBaseShot> _shots;
        // [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;

        protected override void OnActive()
        {
            _shots = new List<UbhBaseShot>();
            // _shots = _abilityShooterRuntime.GetComponentsInChildren<UbhBaseShot>(true).ToList();
            foreach (var sCtrl in _abilityShooterRuntime._shotControllers)
            {
                foreach (var s in sCtrl._ShotList)
                {
                    if (s._ShotObj != null)
                    {
                        _shots.Add(s._ShotObj);
                        _shots[^1].OnBulletReady += OnBulletReady;
                    }
                }
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            bullet.ChangeBulletLifeThisLife((int)valueModified.GetValue(bullet.bulletLife));
        }



        /*private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }

        private GameObject GetBullet()
        {
            return prefabBullet;
        }*/

        protected override void OnDeActive()
        {
            foreach (var s in _shots)
            {
                s.OnBulletReady -= OnBulletReady;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (SubControllerIncreaseLifeTimeBullet)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }

    public interface IModifiedShotParam
    {
        public void DoModified(UbhBaseShot shot);
        public void UnDoModified(UbhBaseShot shot);

        public IModifiedShotParam Clone();
    }

    public abstract class BaseModifiedShotParam<T> : IModifiedShotParam where T : BaseModifiedShotParam<T>, new()
    {
        public abstract void DoModified(UbhBaseShot shot);

        public abstract void UnDoModified(UbhBaseShot shot);

        public virtual IModifiedShotParam Clone()
        {
            var clone = new T();
            return clone;
        }
    }

    [System.Serializable]
    public class ModifiedShotBulletNum : BaseModifiedShotParam<ModifiedShotBulletNum>
    {
        public ValueModified valueModified;
        private int _originValue;

        public override void DoModified(UbhBaseShot shot)
        {
            int newValue = (int)valueModified.GetValue(shot._BulletNum);
            _originValue = shot._BulletNum;
            if (shot is ISpreadConfig spreadConfig)
            {
                spreadConfig.UpdateWayNum(newValue,true);
            }
            else
            {
                shot._BulletNum = newValue;
            }
            
        }

        public override void UnDoModified(UbhBaseShot shot)
        {
            if (shot is ISpreadConfig spreadConfig)
            {
                spreadConfig.UpdateWayNum(_originValue,true);
            }
            else
            {
                shot._BulletNum = _originValue;
            }
        }

        public override IModifiedShotParam Clone()
        {
            var clone = (ModifiedShotBulletNum)base.Clone();
            clone.valueModified = valueModified;
            return clone;
        }
    }

    [System.Serializable]
    public class ModifiedShotParam : BaseModifiedShotParam<ModifiedShotParam>
    {
        public ValueModified valueModified;
        private float _originValue;
        public ShotParam targetParam;
        private CharacterStatComponentAgent _modHelper;
        public override void DoModified(UbhBaseShot shot)
        {
            switch (targetParam)
            {
                case ShotParam.Damage:
                    _modHelper = LogicUtils.AddBuffStat(shot.gameObject, valueModified, StatType.damage, this);
                    // float newValue = (int)valueModified.GetValue(shot.damage);
                    // _originValue = shot.damage;
                    // shot.damage = newValue;
                    break;
                default:
                    break;
            }
        }

        public override void UnDoModified(UbhBaseShot shot)
        {
            switch (targetParam)
            {
                case ShotParam.Damage:
                    // shot.damage = _originValue;
                    _modHelper.RemoveStatModified(this);
                    break;
                default:
                    break;
            }
        }

        public override IModifiedShotParam Clone()
        {
            var clone = (ModifiedShotParam)base.Clone();
            clone.valueModified = valueModified;
            clone.targetParam = targetParam;
            return clone;
        }

        public enum ShotParam
        {
            Damage
        }
    }
}