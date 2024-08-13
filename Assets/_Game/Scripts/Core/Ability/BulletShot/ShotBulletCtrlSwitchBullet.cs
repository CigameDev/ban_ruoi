using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlSwitchBullet : IShotBulletCtrl
    {
        public GameObject prefabBullet;
        [MinValue(0)] public int shotNumber = 0;
        public List<int> shotNumbers;
        private bool _waitRestore = false;
        private UbhBaseShot _shot;
        private GameObject _originBullet;
        public bool isReverse;

        public IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return null;
        }

        public bool IsCoroutineSpawn()
        {
            return false;
        }

        public void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
        }

        public void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
        }

        public void OnShotDisabled()
        {
        }

        public void OnFinishShot()
        {
        }

        public IShotBulletCtrl Clone()
        {
            return new ShotBulletCtrlSwitchBullet()
            {
                prefabBullet = prefabBullet,
                shotNumber = shotNumber,
                isReverse = isReverse,
                shotNumbers = shotNumbers,
            };
        }

        public void OnGetBulletDone(UbhBullet bullet, int i)
        {
            Restore();
        }

        public void OnStopShot()
        {
            Restore();
        }

        private void Restore()
        {
            if (_waitRestore)
            {
                _waitRestore = false;
                _shot._BulletPrefab = _originBullet;
                // Debug.Log($"Switch Bullet {_originBullet.gameObject.name} Restore");
            }
        }

        public void OnBeforeSpawnBullet(int indexBullet, AbilityBaseUbhShot abilityBaseUbhShot)
        {
            if (_shot == null) _shot = abilityBaseUbhShot;
            indexBullet = isReverse ? ((_shot._BulletNum - 1) - indexBullet) : indexBullet;
            if (shotNumbers != null && shotNumbers.Count > 0)
            {
                if (shotNumbers.Contains(indexBullet + 1))
                {
                    _originBullet = _shot._BulletPrefab;
                    _shot._BulletPrefab = prefabBullet;
                    _waitRestore = true;
                }
            }
            else if (shotNumber == 0 || (shotNumber - 1) == indexBullet)
            {
                _originBullet = _shot._BulletPrefab;
                _shot._BulletPrefab = prefabBullet;
                _waitRestore = true;
            }
        }
    }
}