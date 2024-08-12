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
        public List<GameObject> bulletLevels;
        private GameObject _originBullet;
        public GameObject finalBullet;

        [SerializeReference] public List<IShotBulletCtrl> _shotBulletCtrls;

        private IShotBulletCtrl[] defaultBulletCtrl;

        public IShotBulletCtrl ShotBulletCtrl_Right => defaultBulletCtrl[0];

        [SerializeReference] public ShotBulletCtrlWrapMulti templateBulletCtrl;

        public List<float> delay2Shot;

        private void Awake()
        {
            defaultBulletCtrl = new IShotBulletCtrl[2];
            defaultBulletCtrl[0] = shotRight.shotBulletCtrl;
            _originBullet = shotRight._BulletPrefab;
        }

        public override void UpdateLevel(int level)
        {
            base.UpdateLevel(level);

            var wrapperRight = (ShotBulletCtrlWrapMulti)templateBulletCtrl.Clone();
            wrapperRight.shotBulletCtrls = new List<IShotBulletCtrl>();

            wrapperRight.shotBulletCtrls.Add(ShotBulletCtrl_Right.Clone());
            shotRight._BulletPrefab = _originBullet;

            var addBulletCtrl = _shotBulletCtrls != null && _shotBulletCtrls.Count > level
                ? _shotBulletCtrls[level]
                : null;
            if (addBulletCtrl != null)
            {
                wrapperRight.shotBulletCtrls.Add(addBulletCtrl.Clone());
            }
            
            var delayShot = delay2Shot != null && delay2Shot.Count > level ? delay2Shot[level] : 0;
            shotCtrl._ShotList[0]._AfterDelay = delayShot;
            switch (level)
            {
                case 0: break;
                case 1: break;
                case 2: break;
                case 3: break;
                case 4: break;
                case 5:
                    shotRight._BulletPrefab = finalBullet;
                    break;
                default: break;
            }

            shotRight.ShotBulletCtrl = wrapperRight;
        }
    }
}