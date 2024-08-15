using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.ootii.Messages;
using MEC;
using MoreMountains.Tools;
using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Events;
using StateMachine = Ilumisoft.VisualStateMachine.StateMachine;

namespace SpaceShip.Core
{
    public class AbilityShooterRuntimeController : MonoBehaviour, IDamager, MMEventListener<SelectCardEventData>,
        MMEventListener<CommandAbilityAction>
    {
        private IAbilityOwner _owner;
        // private CharacterStatComponent _characterStatsOwner;

        public CharacterStatComponent StatsHolder
        {
            get
            {
                if (owner == null)
                {
                    owner = GetComponent<CharacterStatComponent>();
                }

                return owner;
            }
        }
        
        [Unity.Collections.ReadOnly] public List<UbhShotCtrl> _shotControllers;
        public float damageMulti = 1f;
        public float abiExtraRawDamage;
        private float _ownerDamage;
        public List<ValueModified> valueModifieds = new();
        public List<IAbilitySubController> abilitySubControllers = new();
        public StateMachine stateMachine;
        private bool _isActive;
        private bool _upgradingApply;
        private IUpdateData[] _cacheUpdateData;
        private bool delayRefresh;

        public bool Active
        {
            get { return _isActive; }
            set
            {
                if (_isActive == value) return;
                delayRefresh = false;
                if (value && _isActive != true)
                {
                    GetComponent<CharacterStatComponentAgent>()?.RaiseEndLife();
                    delayRefresh = true;
                }

                _isActive = value;
                Refresh();
            }
        }

        private void Awake()
        {
            var charStatsAgent = GetComponent<CharacterStatComponentAgent>();
            if (charStatsAgent == null)
            {
                gameObject.AddComponent<CharacterStatComponentAgent>();
            }

            _shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
            foreach (var shotCtrl in _shotControllers)
            {
#if UNITY_EDITOR
                if (shotCtrl._StartOnAwake)
                {
                    Debug.LogWarning("Ability's Shot Ctrl will be automatic set _StartOnAwake to false");
                }
#endif
                shotCtrl._StartOnAwake = false;
                shotCtrl.StopShotRoutine();
            }
        }


        public virtual void RefreshShotControllerList()
        {
            // _shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
            // Debug.Log($"Ability Refresh Controller {_shotControllers.Count}");
            foreach (var s in _shotControllers)
            {
                s.SetOwner(GetOwner());
                // s._StartOnAwake = Active;
                s.StopShotRoutine();
                if (!_upgradingApply && Active)
                {
                    s.StartShotRoutine();
                    // StartCoroutine(DoDelayAction(s._StartOnAwakeDelay, () =>
                    // {
                    // }));
                }
            }

            onAbilityReady?.Invoke();
        }

        private void StopAllCurrentShotCtrl()
        {
            foreach (var s in _shotControllers)
            {
                s.StopShotRoutine();
            }
        }

        private IEnumerator DoDelayAction(float delay, UnityAction action)
        {
            yield return new WaitForSeconds(delay);
            action?.Invoke();
        }

        public void Init(IAbilityOwner owner)
        {
            _owner = owner;
            SetOwner(owner.GetCharacterStats());
            // SetOwner(_planeController.GetOwner());
            Refresh();
        }

        public void Refresh()
        {
            StopAllCoroutines();
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(IERefresh());
            }
        }

        protected virtual IEnumerator IERefresh()
        {
            if (delayRefresh)
            {
                for (int i = 0; i < 3; i++)
                {
                    yield return new WaitForEndOfFrame();
                }
            }

            // SetOwner(_characterStatsOwner);
            if (!Active)
            {
                foreach (var s in _shotControllers)
                {
                    s.StopShotRoutine();
                }
                yield return DownGradeCurrentUpgrades();
            }
            else
            {
                yield return RefreshUpgrade();
            }


            // _ownerDamage = _planeController.GetCurrentDamage();
            yield return new WaitForEndOfFrame();
            RefreshShotControllerList();
            if (_cacheUpdateData != null)
            {
                foreach (var updateData in _cacheUpdateData)
                {
                    updateData.UpdateData();
                }
            }
            if (Active) onAbilityReady?.Invoke();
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

            MessageDispatcher.AddListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
            MMEventManager.AddListener<SelectCardEventData>(this);
            MMEventManager.AddListener<CommandAbilityAction>(this);
            // MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
            // GameDatabase.Instance.gameStateVariable.AddListener(OnGameStateChanged);
        }

        private void OnGameStateChanged()
        {
            switch (GameDatabase.Instance.gameStateVariable.Value.curState)
            {
                case GameState.WaveEnd:
                    StopAllCurrentShotCtrl();
                    //wait end frame for all bullet done recycle
                    Timing.CallDelayed(0f, Segment.EndOfFrame, () => { Active = false; });
                    break;
            }
        }

        private void OnDisable()
        {
            // foreach (var shot in _shotControllers)
            // {
            // 	shot.OnBulletReady -= OnBulletReady;
            // }
            MMEventManager.RemoveListener<SelectCardEventData>(this);
            MMEventManager.RemoveListener<CommandAbilityAction>(this);
            MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
            // MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
            // GameDatabase.Instance.gameStateVariable.RemoveListener(OnGameStateChanged);
            
            
            StopAllCoroutines();
        }

        private void OnDestroy()
        {
            // MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
            // MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);

            for (int i = 0; i < _upgradeControllers.Count; i++)
            {
                _upgradeControllers[i]?.OnDestroy();
            }
        }

        private void OnWaveEnd(IMessage rmessage)
        {
            Timing.CallDelayed(0f, Segment.EndOfFrame, () => { Active = false; });
        }

        private void OnNewWaveStart(IMessage rmessage)
        {
            if (!Active)
            {
                Active = true;
            }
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

        public List<IAbilityUpgradeController> AbilityUpgradeControllers
        {
            get { return _abilityUpgradeControllers; }
        }

        public AbilityShooterController AbilityShooterController { get; set; }

        public void Add(IAbilityUpgradeController newUpgradeController)
        {
            _abilityUpgradeControllers.Add(newUpgradeController);
            Refresh();
        }

        private List<IAbilityUpgradeController> _upgradeControllers;
        private bool _isUpgrade;

        private IEnumerator RefreshUpgrade()
        {
            _upgradeControllers = _abilityUpgradeControllers.OrderBy(x => x.GetPriority()).ToList();
           yield return  DownGradeCurrentUpgrades();
           yield return    UpgradeCurrentUpgrades();
        }

        private IEnumerator DownGradeCurrentUpgrades()
        {
            if (_isUpgrade)
            {
                _upgradingApply = true;
                for (int i = _upgradeControllers.Count - 1; i >= 0; i--)
                {
                    _upgradeControllers[i].DownGrade();
                    yield return new WaitForFixedUpdate();
                }

                _isUpgrade = false;
                _upgradingApply = false;
            }
        }

        private IEnumerator  UpgradeCurrentUpgrades()
        {
            if (!_isUpgrade)
            {
                _upgradingApply = true;
                for (int i = 0; i < _upgradeControllers.Count; i++)
                {
                    _upgradeControllers[i].Upgrade();
                    yield return new WaitForFixedUpdate();
                }

                _isUpgrade = true;
                _upgradingApply = false;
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

        public Action onAbilityReady;

        public void OnMMEvent(SelectCardEventData eventType)
        {
            Timing.CallDelayed(0f, Segment.EndOfFrame, () => { Active = false; });
        }

        public void OnMMEvent(CommandAbilityAction eventType)
        {
            if (Active != eventType.active)
            {
                Active = eventType.active;
            }
        }

        public void RefreshUpdateDataList()
        {
            _cacheUpdateData = GetComponentsInChildren<IUpdateData>(true);
        }
    }

    [System.Serializable]
    public class CommandAbilityAction
    {
        public bool active;
    }
}