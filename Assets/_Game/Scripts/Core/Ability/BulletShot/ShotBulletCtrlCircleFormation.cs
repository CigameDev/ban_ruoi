using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlCircleFormation : BaseShotTiming<ShotBulletCtrlCircleFormation>
    {
        [Range(0f, 360f)] public float _CenterAngle = 180f;

        [Range(0f, 360f)] [ShowIf("@!evenDistribute")]
        public float _BetweenAngle = 10f;

        public float _NextLineDelay = 0f;

        public bool evenDistribute;
        public float offset;
        public bool alignDirection;

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);

            var dir = GetQuaternionBullet(indexBullet);
            bullet.transform.position = shot.transform.position + dir * shot.transform.up * offset;

            bullet.transform.rotation = alignDirection ? shot.transform.rotation * dir : shot.transform.rotation;

            
            yield return new WaitForSeconds(_NextLineDelay);
        }

        public Quaternion GetQuaternionBullet(int indexBullet)
        {
            var angleBetween = evenDistribute ? (360f / shot._BulletNum) : _BetweenAngle;
            float baseAngle = (shot._BulletNum % 2 != 0) ? _CenterAngle : (_CenterAngle - angleBetween / 2f);
            return Quaternion.Euler(0,0,
                (indexBullet % 2 != 0) ? (baseAngle + angleBetween * Mathf.Ceil((float)indexBullet / 2f)) : (baseAngle - angleBetween * (float)indexBullet / 2f)
                );
        }

        public override bool IsCoroutineSpawn()
        {
            return _NextLineDelay > 0;
        }

        public override void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            base.OnStartShot(abilityBaseUbhShot);
        }


        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlCircleFormation)base.Clone();
            clone._CenterAngle = _CenterAngle;
            clone._BetweenAngle = _BetweenAngle;
            clone._NextLineDelay = _NextLineDelay;
            clone.evenDistribute = evenDistribute;
            clone.offset = offset;
            clone.alignDirection = alignDirection;
            return clone;
        }
    }
}