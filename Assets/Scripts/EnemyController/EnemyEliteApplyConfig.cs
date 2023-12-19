using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEliteApplyConfig : MonoBehaviour
{
    public string enemyName;
    public UbhShotCtrl shotCtrl;
    public List<AimingController> listAimingController = new();
    public List<UbhBaseShot> listShots = new();
    private EnemyEliteAtkConfig _config;
    
    // Start is called before the first frame update
    void Start()
    {
        var shotArray = GetComponentsInChildren<UbhBaseShot>();
        shotCtrl = GetComponentInChildren<UbhShotCtrl>();
        for (var i = 0; i < shotArray.Length; i++)
        {
            listShots.Add(shotArray[i]);
            var aim = shotArray[i].GetComponentInChildren<AimingController>();
            listAimingController.Add(aim);
        }
    }

    private void OnEnable()
    {
        UpdateConfig(_config);
    }

    public void UpdateData(string name)
    {
        enemyName = name;
        var c = GameServiceManager.Instance.s_listEliteAtk.listEliteAtk.Find(e => e.enemyName == name);
        _config = c;
        
    }

    void UpdateConfig(EnemyEliteAtkConfig c)
    {
        
        foreach(UbhBaseShot shot in listShots)
        {
            if(_config.bulletNumber > 0)
            {
                shot._BulletNum = _config.bulletNumber;
            }
            if(_config.bulletSpeed > 0)
            {
                shot._BulletSpeed = _config.bulletSpeed;
            }
            if (_config.bulletPrefab != null)
            {
                shot.SetBulletPrefab(_config.bulletPrefab);
            }
            if (_config.betweenDelay > 0)
            {
                var linearShot = (ILinearConfig)shot.GetComponent(typeof(ILinearConfig));
                linearShot.UpdateBetweenDelay(_config.betweenDelay);
            }
            if (_config.laserDuration > 0)
            {
                var laserShot = (ILaserConfig)shot.GetComponent(typeof(ILaserConfig));
                laserShot.UpdateLaserDuration(_config.laserDuration);
            }
            if(_config.shiftAngle > 0)
            {
                var spreadShot = (ISpreadConfig)shot.GetComponent(typeof(ISpreadConfig));
                spreadShot.UpdateShiftAngle(_config.shiftAngle);
                if (_config.wayNumb > 0)
                {
                    spreadShot.UpdateWayNum(_config.wayNumb);
                }
            }
            if(_config.speedCharge > 0)
            {
                var charge = (IChargeConfig)shot.GetComponent(typeof(IChargeConfig));
                charge.UpdateChargeSpeed(_config.speedCharge);
                
            }
        }

        foreach (AimingController aimingController in listAimingController)
        {
            foreach(AimingController aiming in listAimingController)
            {
                if(_config.reflectCount > 0)
                {
                    aiming.isReflect = true;
                    var aimingReflect = aiming.aimingReflect.GetComponent<AimingLineReflect>();
                    aimingReflect.rayNumbs = _config.reflectCount + 1;
                } else
                {
                    aiming.isReflect = false;
                }
            }
        }
    }
}
