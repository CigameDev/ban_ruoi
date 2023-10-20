using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwistController : AtkParternController
{
    [SerializeField] private UbhShotCtrl bulletSlot1;

    [SerializeField] private UbhShotCtrl bulletSlot2;

    [SerializeField] private UbhShotCtrl bulletSlot3;

    [SerializeField] private UbhShotCtrl bulletSlot4;

    [SerializeField] private UbhShotCtrl bulletSlot5;

    [SerializeField] private UbhShotCtrl bulletSlot6;

    [SerializeField] private UbhShotCtrl bulletSlot7;

    [SerializeField] private GameObject bulletMediumLinear;

    [SerializeField] private GameObject bulletMediumL;

    [SerializeField] private GameObject bulletMediumR;

    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void UpdateLevel(int level)
    {
        base.UpdateLevel(level);
        var ETwistShot1 = bulletSlot1._ShotList[0]._ShotObj.GetComponent<ETwistShot>();
        var ETwistShot2 = bulletSlot2._ShotList[0]._ShotObj.GetComponent<ETwistShot>();
        var ETwistShot3 = bulletSlot4._ShotList[0]._ShotObj.GetComponent<ETwistShot>();
        var ETwistShot4 = bulletSlot5._ShotList[0]._ShotObj.GetComponent<ETwistShot>();
        var linearShot = bulletSlot3._ShotList[0]._ShotObj.GetComponent<UbhLinearShot>();
        switch (level)
        {
            case 1:
            default:
                bulletSlot1.gameObject.SetActive(true);
                bulletSlot2.gameObject.SetActive(true);
                bulletSlot3.gameObject.SetActive(false);
                bulletSlot4.gameObject.SetActive(false);
                bulletSlot5.gameObject.SetActive(false);
                break;
            case 2:
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(false);
                bulletSlot5.gameObject.SetActive(false);
                break;
            case 3:
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(true);
                bulletSlot5.gameObject.SetActive(true);
                break;
            case 4:
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(true);
                bulletSlot5.gameObject.SetActive(true);
                ETwistShot1.SetBulletPrefab(bulletMediumR);
                ETwistShot2.SetBulletPrefab(bulletMediumL);
                break;

            case 5:
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(true);
                bulletSlot5.gameObject.SetActive(true);
                ETwistShot1.SetBulletPrefab(bulletMediumR);
                ETwistShot2.SetBulletPrefab(bulletMediumL);
                ETwistShot3.SetBulletPrefab(bulletMediumR);
                ETwistShot4.SetBulletPrefab(bulletMediumL);
                break;
            case 6:
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(true);
                bulletSlot5.gameObject.SetActive(true);
                linearShot.SetBulletPrefab(bulletMediumLinear);
                ETwistShot1.SetBulletPrefab(bulletMediumR);
                ETwistShot2.SetBulletPrefab(bulletMediumL);
                ETwistShot3.SetBulletPrefab(bulletMediumR);
                ETwistShot4.SetBulletPrefab(bulletMediumL);
                break;

            case 7:
                linearShot.SetBulletPrefab(bulletMediumLinear);
                ETwistShot1.SetBulletPrefab(bulletMediumR);
                ETwistShot2.SetBulletPrefab(bulletMediumL);
                ETwistShot3.SetBulletPrefab(bulletMediumR);
                ETwistShot4.SetBulletPrefab(bulletMediumL);
                bulletSlot2.gameObject.SetActive(true);
                bulletSlot3.gameObject.SetActive(true);
                bulletSlot4.gameObject.SetActive(true);
                bulletSlot5.gameObject.SetActive(true);
                bulletSlot6.gameObject.SetActive(true);
                bulletSlot7.gameObject.SetActive(true);
                break;
        }
    }
}
