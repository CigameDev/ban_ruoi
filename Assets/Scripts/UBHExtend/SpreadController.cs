using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpreadController : AtkParternController
{
    [SerializeField] private UbhShotCtrl bulletSlot1;

    [SerializeField] private UbhShotCtrl bulletSlot2;

    // Start is called before the first frame update
    void Start()
    {
        var settings = GameServiceManager.Instance.atkParternSettings;
        
        bulletSlot1._ShotList[0]._AfterDelay = settings.fireRateSpread;
        bulletSlot2._ShotList[0]._AfterDelay = settings.fireRateSpread;
    }

    // Update is called once per frame
    public override void UpdateLevel(int level)
    {
        base.UpdateLevel(level);
        var EnWayShot1 = bulletSlot1._ShotList[0]._ShotObj.GetComponent<ENwayShot>();
        var EnWayShot2 = bulletSlot2._ShotList[0]._ShotObj.GetComponent<ENwayShot>();
        switch (level)
        {
            case 1:
            default:
                bulletSlot1.gameObject.SetActive(true);
                bulletSlot2.gameObject.SetActive(false);
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 3;
                bulletSlot1.transform.localPosition = Vector3.zero;
                break;
            case 2:
                bulletSlot2.gameObject.SetActive(true);
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 2;
                bulletSlot2._ShotList[0]._ShotObj._BulletNum = 2;
                bulletSlot1.transform.localPosition += new Vector3(-0.05f, 0f, 0f);
                bulletSlot2.transform.localPosition += new Vector3(0.05f, 0f, 0f);
                if (EnWayShot2 != null)
                {
                    EnWayShot2.isRightSide = true;
                }

                if (EnWayShot1 != null)
                {
                    EnWayShot1.isLeftSide = true;
                }
                break;
            case 3:
                EnWayShot1._BulletNum = 5;
                EnWayShot1.isLeftSide = false;
                bulletSlot1.transform.localPosition = Vector3.zero;
                bulletSlot2.gameObject.SetActive(false);
                break;
            case 4:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 5;
                bulletSlot1.transform.localPosition = Vector3.zero;
                bulletSlot2.gameObject.SetActive(false);
                if (EnWayShot1 != null)
                {
                    EnWayShot1.upgradeLevel = 4;
                }
                break;

            case 5:
                bulletSlot2.gameObject.SetActive(true);
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 3;
                bulletSlot2._ShotList[0]._ShotObj._BulletNum = 3;
                bulletSlot1.transform.localPosition += new Vector3(-0.05f, 0f, 0f);
                bulletSlot2.transform.localPosition += new Vector3(0.05f, 0f, 0f);
                if (EnWayShot1 != null)
                {
                    EnWayShot1.upgradeLevel = 5;
                }
                if (EnWayShot2 != null)
                {
                    EnWayShot2.isRightSide = true;
                }

                if (EnWayShot1 != null)
                {
                    EnWayShot1.isLeftSide = true;
                }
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
