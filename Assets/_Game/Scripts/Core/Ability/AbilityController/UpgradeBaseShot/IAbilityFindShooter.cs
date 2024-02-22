using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IAbilityFindShooter
    {
        public List<UbhBaseShot> GetListShooter(AbilityShooterRuntimeController abilityShooterRuntimeController);
    }

    [System.Serializable]
    public class FindAllShooterActive : IAbilityFindShooter
    {
        public List<UbhBaseShot> GetListShooter(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            return abilityShooterRuntimeController._shotControllers.SelectMany(x => x._ShotList.Where(y => y.isEnable))
                .Select(x => x._ShotObj).ToList();
        }
    }
}