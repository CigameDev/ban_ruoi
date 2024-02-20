using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFormation : BaseShotTiming<ShotBulletCtrlFormation>
    {

        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<BulletNumberToFormationConfig> formationCollection;

        private List<Vector3> lstPos = new();

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);

            if (lstPos.Count > indexBullet && indexBullet >= 0)
            {
                bullet.transform.position = shot.transform.position + lstPos[indexBullet];
            }

            yield return null;
        }

        public override bool IsCoroutineSpawn()
        {
            return false;
        }

        public override void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            base.OnStartShot(abilityBaseUbhShot);
            lstPos = formationCollection.FirstOrDefault(x => x.numberBullet.Contains(shot._BulletNum))?.lstPos;
            if (lstPos == null)
            {
                lstPos = formationCollection.First()?.lstPos;
            }
        }


        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFormation)base.Clone();
            clone.formationCollection = formationCollection;
            return clone;
        }

    }

    [System.Serializable]
    public class BulletNumberToFormationConfig
    {
        public List<int> numberBullet;
        public List<Vector3> lstPos = new();
    }
}