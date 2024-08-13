using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilitySpreadPatternController : AbilityAttackPatternController
    {
        [SerializeField] private UbhShotCtrl bulletSlot1;

        [SerializeField] private UbhShotCtrl bulletSlot2;

        public bool maxLv;
        public int startLevel;
        public int offsetLevel = 2;
    
        private void Awake()
        {
            var settings = GameServiceManager.Instance.atkParternSettings;

            bulletSlot1._ShotList[0]._AfterDelay = settings.fireRateSpread;
            bulletSlot2._ShotList[0]._AfterDelay = settings.fireRateSpread;
        }

        // Start is called before the first frame update
        void Start()
        {
            /*bulletSlot1._ShotList[0]._ShotObj._BulletNum = 1;
            bulletSlot1.gameObject.SetActive(true);
            bulletSlot2.gameObject.SetActive(false);
            bulletSlot1.transform.localPosition = Vector3.zero;
            if (startLevel > 0)
            {
                UpdateLevel(startLevel);
            }

            if (maxLv)
            {
                UpdateLevel(8);
            }*/
        }

        // Update is called once per frame
        public override void UpdateLevel(int level)
        {
            var EnWayShot1 = bulletSlot1._ShotList[0]._ShotObj.GetComponent<ENwayShot>();
            var EnWayShot2 = bulletSlot2._ShotList[0]._ShotObj.GetComponent<ENwayShot>();
            level += offsetLevel;

            level  = Mathf.Min(level, 7);

            Debug.Log($"current level {level}");
            switch (level)
            {
                case 0: 
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 1;
                    bulletSlot1.gameObject.SetActive(true);
                    bulletSlot2.gameObject.SetActive(false);
                    bulletSlot1.transform.localPosition = Vector3.zero;
                    break;
                case 1:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 2;
                    bulletSlot1.gameObject.SetActive(true);
                    bulletSlot2.gameObject.SetActive(false);

                    bulletSlot1.transform.localPosition = Vector3.zero;
                    break;
                case 2:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 3;
                    bulletSlot1.gameObject.SetActive(true);
                    bulletSlot2.gameObject.SetActive(false);

                    bulletSlot1.transform.localPosition = Vector3.zero;
                    break;

                case 3:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 4;

                    break;
                case 4:
                    EnWayShot1._BulletNum = 5;
                    EnWayShot1.isLeftSide = false;
                    bulletSlot1.transform.localPosition = Vector3.zero;
                    bulletSlot2.gameObject.SetActive(false);
                    break;
                /*case 5:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 5;
                    bulletSlot1.transform.localPosition = Vector3.zero;
                    bulletSlot2.gameObject.SetActive(false);
                    if (EnWayShot1 != null)
                    {
                        EnWayShot1.upgradeLevel = 4;
                    }

                    break;*/

                case 5:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 6;
                    /*if (EnWayShot1 != null)
                    {
                        EnWayShot1.upgradeLevel = 5;
                    }*/

                    break;
                case 6:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 7;
                    bulletSlot1.transform.localPosition = Vector3.zero;
                    EnWayShot1.isLeftSide = false;
                    bulletSlot2.gameObject.SetActive(false);
                    break;

                case 7:
                    bulletSlot1._ShotList[0]._ShotObj._BulletNum = 7;
                    bulletSlot1.transform.localPosition = Vector3.zero;
                    EnWayShot1.isLeftSide = false;
                    bulletSlot2.gameObject.SetActive(false);
                    if (EnWayShot1 != null)
                    {
                        EnWayShot1.upgradeLevel = 7;
                    }

                    break;
            }
        }
    }
}