using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    /// <summary>
    /// interface for find target
    /// </summary>
    public interface IFindTarget
    {
        bool GetTarget(out Vector3 target);
        bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null);
        ISupplyPosition GetLockOn(bool reValidTarget = false);

        public IFindTarget Clone();
    }

    public interface IFindTargetSelfActive : IFindTarget
    {
        public void Active(MonoBehaviour owner);
        public void DeActive();
        public void RegisterOnTargetDetect(UnityAction callback);
        public void UnRegisterOnTargetDetect(UnityAction callback);
    }

}