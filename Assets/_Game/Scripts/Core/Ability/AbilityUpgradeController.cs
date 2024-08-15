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
        public string id;
        protected AbilityShooterRuntimeController _abilityRuntimeCtrl;
        public int priority;
        [SerializeReference]
        public IConditionAbilityUpgrade conditionUpgrade;
        private bool _isUpgraded;
        public bool IsCanUpgrade => conditionUpgrade == null || conditionUpgrade.IsCanUpgrade(_abilityRuntimeCtrl);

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
            if (!IsCanUpgrade) return;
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

        public virtual string GetDescriptionDev()
        {
            return GetType().Name;
        }

        protected abstract void DoDownGrade();

        public virtual void OnDestroy()
        {
            
        }
        public string GetIdentity()
        {
            return id;
        }

        public virtual IAbilityUpgradeController Clone()
        {
            var controller = new T();
            controller.priority = priority;
            controller.conditionUpgrade = conditionUpgrade?.Clone();
            return controller;
        }
    }

    public interface IAbilityUpgradeController
    {
        string GetIdentity();
        IAbilityUpgradeController Clone();

        void Init(AbilityShooterRuntimeController abilityShooterRuntimeController);

        void Upgrade();

        void DownGrade();
        int GetPriority();

        void OnDestroy();

        void SetPriority(int priority);
        string GetDescriptionDev();
    }

}