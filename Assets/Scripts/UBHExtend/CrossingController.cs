using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossingController : AtkParternController
{
    [SerializeField] List<UbhShotCtrl> bulletSlots;

    [SerializeField] UbhShotCtrl bulletSlotLinear;

    [SerializeField] private GameObject bulletMediumLinear;

    [SerializeField] private GameObject bulletMediumCross;
    [SerializeField] private GameObject bulletMediumCrossR;

    [SerializeField] private float targetOffset;

    private List<EHomingShot> homingShots = new();

    private AttackParternSettings settings;

    // Start is called before the first frame update
    void Start()
    {
        for (var i = 0; i < bulletSlots.Count; i++)
        {
            if (bulletSlots[i]._ShotList[0]._ShotObj.TryGetComponent(out EHomingShot homingShot))
            {
                homingShots.Add(homingShot);
            }
        }

        settings = GameServiceManager.Instance.atkParternSettings;
        foreach(UbhShotCtrl shotCtrl in bulletSlots)
        {
            for(var i = 0; i < shotCtrl._ShotList.Count; i++)
            {
                var shotInfo = shotCtrl._ShotList[i];
                shotInfo._AfterDelay = settings.fireRateCrossing;
            }
        }
        bulletSlotLinear._ShotList[0]._AfterDelay = settings.fireRateCrossing;
        UpdateLevel(7);
    }

    // Update is called once per frame
    public override void UpdateLevel(int level)
    {
        settings = GameServiceManager.Instance.atkParternSettings;
        base.UpdateLevel(level);
        homingShots.Clear();
        for (var i = 0; i < bulletSlots.Count; i++)
        {
            if (bulletSlots[i]._ShotList[0]._ShotObj.TryGetComponent(out EHomingShot homingShot))
            {
                homingShots.Add(homingShot);
            }
        }
        
        homingShots[0].SetCurveOffset(settings.offsetCurveLv1);
        homingShots[1].SetCurveOffset(settings.offsetCurveLv1);
        homingShots[2].SetCurveOffset(settings.offsetCurveLv4);
        homingShots[3].SetCurveOffset(settings.offsetCurveLv4);
        homingShots[4].SetCurveOffset(settings.offsetCurveLv7);
        homingShots[5].SetCurveOffset(settings.offsetCurveLv7);

        var linearShot = bulletSlotLinear._ShotList[0]._ShotObj.GetComponent<UbhLinearShot>();
        level = 7;
        switch (level)
        {
            case 1:
            default:
                break;
            case 2:
                homingShots[0].SetBulletPrefab(bulletMediumCross);
                break;
            case 3:
                homingShots[0].SetBulletPrefab(bulletMediumCross);
                homingShots[1].SetBulletPrefab(bulletMediumCrossR);
                break;
            case 4:
                bulletSlots[2].gameObject.SetActive(true);
                bulletSlots[3].gameObject.SetActive(true);

                
                break;

            case 5:
                homingShots[0].SetBulletPrefab(bulletMediumCross);
                homingShots[1].SetBulletPrefab(bulletMediumCross);
                bulletSlots[2].gameObject.SetActive(true);
                bulletSlots[3].gameObject.SetActive(true);

                homingShots[2].SetBulletPrefab(bulletMediumCross);
                break;
            case 6:
                homingShots[0].SetBulletPrefab(bulletMediumCross);
                homingShots[1].SetBulletPrefab(bulletMediumCrossR);
                bulletSlots[2].gameObject.SetActive(true);
                bulletSlots[3].gameObject.SetActive(true);

                homingShots[2].SetBulletPrefab(bulletMediumCross);
                homingShots[3].SetBulletPrefab(bulletMediumCrossR);
                break;

            case 7:
                homingShots[0].SetBulletPrefab(bulletMediumCross);
                homingShots[1].SetBulletPrefab(bulletMediumCrossR);
                bulletSlots[2].gameObject.SetActive(true);
                bulletSlots[3].gameObject.SetActive(true);
                bulletSlots[4].gameObject.SetActive(true);
                bulletSlots[5].gameObject.SetActive(true);
               
                homingShots[2].SetBulletPrefab(bulletMediumCross);
                homingShots[3].SetBulletPrefab(bulletMediumCrossR);
                break;
        }
    }
}
