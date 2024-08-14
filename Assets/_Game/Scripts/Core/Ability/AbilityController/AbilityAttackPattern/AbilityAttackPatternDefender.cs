using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilityAttackPatternDefender : AbilityAttackPatternController
    {
        public UbhShotCtrl shotCtrl;
        public AbilityBaseUbhShot shotRight;
        public AbilityBaseUbhShot shotLeft;
        public List<GameObject> bulletLevels;
        private GameObject _originBullet;
        public GameObject finalBullet;

        [SerializeReference] public List<IShotBulletCtrl> _shotBulletCtrls;

        private IShotBulletCtrl[] defaultBulletCtrl;

        public IShotBulletCtrl ShotBulletCtrl_Right => defaultBulletCtrl[0];
        public IShotBulletCtrl ShotBulletCtrl_Left => defaultBulletCtrl[1];

        [SerializeReference] public ShotBulletCtrlWrapMulti templateBulletCtrl;

        public List<float> delay2Shot;

        private void Awake()
        {
            defaultBulletCtrl = new IShotBulletCtrl[2];
            defaultBulletCtrl[0] = shotRight.shotBulletCtrl;
            defaultBulletCtrl[1] = shotLeft.shotBulletCtrl;
            _originBullet = shotLeft._BulletPrefab;
        }

        public override void UpdateLevel(int level)
        {
            base.UpdateLevel(level);

            var wrapperRight = (ShotBulletCtrlWrapMulti)templateBulletCtrl.Clone();
            var wrapperLeft = (ShotBulletCtrlWrapMulti)templateBulletCtrl.Clone();
            wrapperRight.shotBulletCtrls = new List<IShotBulletCtrl>();
            wrapperLeft.shotBulletCtrls = new List<IShotBulletCtrl>();

            wrapperRight.shotBulletCtrls.Add(ShotBulletCtrl_Right.Clone());
            wrapperLeft.shotBulletCtrls.Add(ShotBulletCtrl_Left.Clone());
            shotLeft._BulletPrefab = _originBullet;
            shotRight._BulletPrefab = _originBullet;

            var addBulletCtrl = _shotBulletCtrls != null && _shotBulletCtrls.Count > level
                ? _shotBulletCtrls[level]
                : null;
            if (addBulletCtrl != null)
            {
                wrapperRight.shotBulletCtrls.Add(addBulletCtrl.Clone());
                wrapperLeft.shotBulletCtrls.Add(addBulletCtrl.Clone());
            }
            
            var delayShot = delay2Shot != null && delay2Shot.Count > level ? delay2Shot[level] : 0;
            shotCtrl._ShotList[0]._AfterDelay = delayShot;
            if (level == 0)
            {
                shotRight._BulletNum = 1;
                shotLeft._BulletNum = 1;
            }
            else if (level == 1)
            {
                shotRight._BulletNum = 2;
                shotLeft._BulletNum = 2;
            }
            else
            {
                shotRight._BulletNum = 3;
                shotLeft._BulletNum = 3;
            }
            switch (level)
            {
                case 0: break;
                case 1: break;
                case 2: break;
                case 3: break;
                case 4: break;
                case 5:
                    shotLeft._BulletPrefab = finalBullet;
                    shotRight._BulletPrefab = finalBullet;
                    break;
                default: break;
            }

            shotLeft.ShotBulletCtrl = wrapperLeft;
            shotRight.ShotBulletCtrl = wrapperRight;
        }
    }
}