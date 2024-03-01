using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class SupplyPositionPoint : ISupplyPosition
    {
        public Vector3 point;
        public Vector3 GetPosition()
        {
            return point;
        }

        public bool IsHasValidPosition()
        {
            return point.y != 100f;
        }

        public void RegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public void UnRegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public bool RefreshSupply()
        {
            return false;
        }
    }
}