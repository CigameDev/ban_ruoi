using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IFilterShotCtrlAbility
    {
        public IEnumerable<UbhBaseShot> GetValidShot(AbilityShooterRuntimeController _abilityRuntimeCtrl);
    }

    [System.Serializable]
    public class FilterGetAllShot : IFilterShotCtrlAbility
    {
        public IEnumerable<UbhBaseShot> GetValidShot(AbilityShooterRuntimeController _abilityRuntimeCtrl)
        {
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    yield return shot._ShotObj;
                }
            }
        }
    }

    [System.Serializable]
    public class FilterGetShotByIndex : IFilterShotCtrlAbility
    {
        public int indexShotCtrl = -1;
        public TypeIndexCompare typeIndexCompareShotCtrl = TypeIndexCompare.Exactly;
        public int indexBaseShot = -1;
        public TypeIndexCompare typeIndexCompareBaseShot = TypeIndexCompare.Exactly;

        public IEnumerable<UbhBaseShot> GetValidShot(AbilityShooterRuntimeController _abilityRuntimeCtrl)
        {
            for (int i = 0; i < _abilityRuntimeCtrl._shotControllers.Count; i++)
            {
                if (indexShotCtrl == -1 || IsValidIndex(i, indexShotCtrl, typeIndexCompareShotCtrl))
                {
                    for (int j = 0; j < _abilityRuntimeCtrl._shotControllers[i]._ShotList.Count; j++)
                    {
                        if (indexBaseShot == -1 || IsValidIndex(j, indexBaseShot, typeIndexCompareBaseShot))
                        {
                            yield return _abilityRuntimeCtrl._shotControllers[i]._ShotList[j]._ShotObj;
                        }
                    }
                }
            }
        }

        private bool IsValidIndex(int currentIndex, int indexRequire, TypeIndexCompare typeIndexCompare)
        {
            switch (typeIndexCompare)
            {
                case TypeIndexCompare.Greater: return currentIndex > indexRequire;
                case TypeIndexCompare.Less: return currentIndex < indexRequire;
                case TypeIndexCompare.GreatOrEqual: return currentIndex >= indexRequire;
                case TypeIndexCompare.LessOrEqual: return currentIndex <= indexRequire;
                default: return currentIndex == indexRequire;
            }
        }

        public enum TypeIndexCompare
        {
            Exactly,
            Greater,
            GreatOrEqual,
            Less,
            LessOrEqual
        }
    }
}