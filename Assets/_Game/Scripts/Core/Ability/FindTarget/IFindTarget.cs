using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    /// <summary>
    /// interface for find target
    /// </summary>
    public interface IFindTarget
    {
        bool GetCurrentTarget(out Vector3 target);
        bool GetTarget(out Vector3 target,Transform requestOwner);
        bool GetTargetTransform(out Transform targetTransform,Transform requestOwner, List<Transform> excludeList = null);
        ISupplyPosition GetLockOn(Transform requestOwner,bool reValidTarget = false);

        public IFindTarget Clone();
    }

    public interface IFindTargetSelfActive : IFindTarget
    {
        public void Active(MonoBehaviour owner);
        public void DeActive();
        public void RegisterOnTargetDetect(UnityAction callback);
        public void UnRegisterOnTargetDetect(UnityAction callback);
    }

    [System.Serializable]
    public abstract class BaseFindTarget<T> : IFindTarget  where T : BaseFindTarget<T>,new ()
    {
        public abstract bool GetCurrentTarget(out Vector3 target);

        public abstract bool GetTarget(out Vector3 target, Transform requestOwner);

        public abstract bool GetTargetTransform(out Transform targetTransform, Transform requestOwner,
            List<Transform> excludeList = null);
        public abstract ISupplyPosition GetLockOn(Transform requestOwner, bool reValidTarget = false);

        public virtual IFindTarget Clone()
        {
            var clone = new T();
            return clone;
        }

        
    }
    
}