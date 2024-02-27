using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using MEC;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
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
                s.SetOwner(GetOwner());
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
            SetOwner(_planeController.GetOwner());
            RefreshUpgrade();
            // _ownerDamage = _planeController.GetCurrentDamage();
            RefreshShotControllerList();
            /*foreach (var shot in _shotControllers)
            {
                // shot.isCalculateDamage = true;
                // shot.Power = (_ownerDamage + GetFinalDamage()) * damageMulti;
                // shot.Power = GetFinalDamage(_ownerDamage * damageMulti + abiExtraRawDamage);
                shot.SetOwner(GetOwner());
            }*/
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

        public List<IAbilityUpgradeController> AbilityUpgradeControllers
        {
            get
            {
                return _abilityUpgradeControllers;
            }
        }

        public AbilityShooterController AbilityShooterController { get; set; }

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
}