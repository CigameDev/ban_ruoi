using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilityAttackPatternRanger : AbilityAttackPatternController
    {
        public UbhShotCtrl shotCtrl;
        public AbilityBaseUbhShot shotRight;
        private GameObject _originBullet;

        [SerializeReference] public List<IShotBulletCtrl> _shotBulletCtrls;

        private IShotBulletCtrl[] defaultBulletCtrl;

        public IShotBulletCtrl ShotBulletCtrl_Right => defaultBulletCtrl[0];

        private void Awake()
        {
            defaultBulletCtrl = new IShotBulletCtrl[2];
            defaultBulletCtrl[0] = shotRight.shotBulletCtrl;
            _originBullet = shotRight._BulletPrefab;
        }

        public override void UpdateLevel(int level)
        {
            base.UpdateLevel(level);


            shotRight._BulletPrefab = _originBullet;

            var addBulletCtrl = _shotBulletCtrls != null && _shotBulletCtrls.Count > level
                ? _shotBulletCtrls[level]
                : null;

            
            switch (level)
            {
                case 0: break;
                case 1: break;
                case 2: break;
                case 3: break;
                case 4: break;
                case 5:
                    break;
                default: break;
            }

            shotRight.ShotBulletCtrl = addBulletCtrl.Clone();
        }
    }
}