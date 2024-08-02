using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface ICondition
    {
        bool IsMeetCondition();
        void RegisterListenConditionChanged(Action callback);
        void UnRegisterConditionChanged(Action callback);
    }

    public interface IConditionInfoCheck : ICondition
    {
        void SetInfoCheck(object checkInfo);
    }
    
    [System.Serializable]
    public abstract class BaseCondition : IConditionInfoCheck
    {
        protected Action callbackConditionStateChanged;
        protected object _infoCheck;
        public virtual void SetInfoCheck(object checkInfo)
        {
            _infoCheck = checkInfo;
        }

        public abstract bool IsMeetCondition();
        protected int countListen = 0;

        public virtual void RegisterListenConditionChanged(Action callback)
        {
            callbackConditionStateChanged += callback;
            countListen++;
            if (countListen > 0)
            {
                Active();
            }
        }

        protected abstract void Active();

        public virtual void UnRegisterConditionChanged(Action callback)
        {
            callbackConditionStateChanged -= callback;
            countListen--;
            countListen = Math.Max(0, countListen);
            if (countListen == 0)
            {
                DeActive();
            }
        }

        protected abstract void DeActive();
    }

    [System.Serializable]
    public class ConditionOr : BaseCondition
    {
        [SerializeReference]
        public List<ICondition> conditions;
        public override bool IsMeetCondition()
        {
            foreach (var c in conditions)
            {
                if (c.IsMeetCondition()) return true;
            }

            return false;
        }

        protected override void Active()
        {
            foreach (var c in conditions)
            {
                c.RegisterListenConditionChanged(OnConditionChanged);
            }
        }

        private void OnConditionChanged()
        {
            if (IsMeetCondition())
            {
                DeActive();
                callbackConditionStateChanged?.Invoke();
            }
        }

        protected override void DeActive()
        {
            foreach (var c in conditions)
            {
                c.UnRegisterConditionChanged(OnConditionChanged);
            }
        }

        public override void SetInfoCheck(object checkInfo)
        {
            base.SetInfoCheck(checkInfo);
            foreach (var c in conditions)
            {
                if (c is IConditionInfoCheck conditionInfoCheck)
                {
                    conditionInfoCheck.SetInfoCheck(checkInfo);
                }
            }
        }
    }
    
    [System.Serializable]
    public class ConditionAnd : BaseCondition
    {
        [SerializeReference]
        public List<ICondition> conditions;
        public override bool IsMeetCondition()
        {
            foreach (var c in conditions)
            {
                if (!c.IsMeetCondition()) return false;
            }

            return true;
        }

        protected override void Active()
        {
            foreach (var c in conditions)
            {
                c.RegisterListenConditionChanged(OnConditionChanged);
            }
        }

        private void OnConditionChanged()
        {
            if (IsMeetCondition())
            {
                DeActive();
                callbackConditionStateChanged?.Invoke();
            }
        }

        protected override void DeActive()
        {
            foreach (var c in conditions)
            {
                c.UnRegisterConditionChanged(OnConditionChanged);
            }
        }

        public override void SetInfoCheck(object checkInfo)
        {
            base.SetInfoCheck(checkInfo);
            foreach (var c in conditions)
            {
                if (c is IConditionInfoCheck conditionInfoCheck)
                {
                    conditionInfoCheck.SetInfoCheck(checkInfo);
                }
            }
        }
    }
}