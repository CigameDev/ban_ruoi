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
    
    [System.Serializable]
    public abstract class BaseCondition : ICondition
    {
        protected Action callbackConditionStateChanged;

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
}