using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilityAttackPatternBerserker : AbilityAttackPatternController
    {
        public UbhBaseShot shot;
        public List<GameObject> bulletLevels;

        public override void UpdateLevel(int level)
        {
            base.UpdateLevel(level);
            if (bulletLevels == null || bulletLevels.Count == 0) return;

            shot._BulletPrefab =  bulletLevels.Count <= level
                ? bulletLevels[^1]
                : bulletLevels[level];
        }
    }
}