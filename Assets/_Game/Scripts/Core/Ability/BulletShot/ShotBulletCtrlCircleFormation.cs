using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlCircleFormation : BaseShotTiming<ShotBulletCtrlCircleFormation>
    {
        public float _NextLineDelay = 0f;
        public float offset;
        public bool alignDirection;
        public bool randomAngle;
        [ShowIf("@randomAngle")] public float randomMinAngle = 0f;
        [ShowIf("@randomAngle")] public float randomMaxAngle = 360f;
        [ShowIf("@randomAngle")] [SerializeReference]
        public IRandomAngle randomAngleLogic;

        [ShowIf("@!randomAngle")] [Range(0f, 360f)]
        public float _CenterAngle = 180f;

        [ShowIf("@!randomAngle")] public bool evenDistribute;

        [Range(0f, 360f)] [ShowIf("@!evenDistribute && !randomAngle")]
        public float _BetweenAngle = 10f;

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
            if (!randomAngle)
            {
                var angleBetween = evenDistribute ? (360f / shot._BulletNum) : _BetweenAngle;
                float baseAngle = (shot._BulletNum % 2 != 0) ? _CenterAngle : (_CenterAngle - angleBetween / 2f);
                return Quaternion.Euler(0, 0,
                    (indexBullet % 2 != 0)
                        ? (baseAngle + angleBetween * Mathf.Ceil((float)indexBullet / 2f))
                        : (baseAngle - angleBetween * (float)indexBullet / 2f)
                );
            }
            else
            {
                if (randomAngleLogic != null) return Quaternion.Euler(0f, 0f, randomAngleLogic.GetAngle(indexBullet));
                
                return Quaternion.Euler(0f, 0f, Random.Range(randomMinAngle, randomMaxAngle));
            }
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
            clone.randomAngle = randomAngle;
            clone.randomMinAngle = randomMinAngle;
            clone.randomMaxAngle = randomMaxAngle;
            return clone;
        }

        public override void OnStopShot()
        {
        }
    }

    public interface IRandomAngle
    {
        public float GetAngle(int seed);
    }

    [System.Serializable]
    public class RandomFromList : IRandomAngle
    {
        [SerializeReference]
        public List<IRandomAngle> randomAngles;

        private System.Random _random;

        private System.Random Random
        {
            get
            {
                if (_random == null)
                {
                    _random = new System.Random();
                }

                return _random;
            }
        }
        public float GetAngle(int seed)
        {
            // Random.InitState(seed);
            // Debug.Log($"Get Seed angle {seed} {Random.Range(0, randomAngles.Count)}");
            return randomAngles[Random.Next(0, randomAngles.Count)].GetAngle(seed);
        }
    }

    [System.Serializable]
    public class RandomAngleLimit : IRandomAngle
    {
        public float randomMinAngle = 0f;
        public float randomMaxAngle = 360f;

        private System.Random _random;

        private System.Random Random
        {
            get
            {
                if (_random == null)
                {
                    _random = new System.Random();
                }

                return _random;
            }
        }
        public float GetAngle(int seed)
        {
            // Random.InitState(seed);
            // Debug.Log($"Get Seed {seed} {Random.Range(randomMinAngle, randomMaxAngle)}");
            
            return NextFloat(randomMinAngle,randomMaxAngle);
        }
        
        private float NextFloat(float min, float max)
        {
            return (float)(Random.NextDouble() * (max - min) + min);
        }
    }
}