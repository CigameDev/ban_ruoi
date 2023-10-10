using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpreadController : MonoBehaviour
{
    [SerializeField] private UbhShotCtrl bulletSlot1;

    [SerializeField] private UbhShotCtrl bulletSlot2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void UpdateLevel(int level)
    {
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
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 4;
                break;
            case 3:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 5;
                break;
            case 4:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 5;
                if(bulletSlot1._ShotList[0]._ShotObj.TryGetComponent(out ENwayShot EnWayShot)){
                    EnWayShot.upgradeLevel = 4;
                }
                break;

            case 5:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 6;
                break;
            case 6:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 7;
                break;

            case 7:
                bulletSlot1._ShotList[0]._ShotObj._BulletNum = 7;
                if (bulletSlot1._ShotList[0]._ShotObj.TryGetComponent(out ENwayShot EnWayShot7))
                {
                    EnWayShot7.upgradeLevel = 7;
                }
                break;
        }
    }
}
