using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserAimingComp : MonoBehaviour
{

    public float aimingDuration = 1f;

    public float warningDuration = 1f;

    public float stopLaser = 0.5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetAimingDuration(float aimingDur, float warningDur, float stopDur)
    {
        aimingDuration = aimingDur;
        warningDuration = warningDur;
        stopLaser = stopDur;
    }

    public void StartLaserAiming(UbhBullet bullet, UbhShotCtrl shotCtrl)
    {
        StartCoroutine(LaserAimingCoroutine(bullet, shotCtrl));
    }

    private IEnumerator LaserAimingCoroutine(UbhBullet bullet, UbhShotCtrl shotCtrl)
    {
        var laser = bullet.GetComponent<LaserBeam>();
        laser.deactiveLaser();
        var aimingController = bullet.GetComponentInChildren<AimingController>(true);
        aimingController.enabled = true; // Start Aiming
        yield return new WaitForSeconds(aimingDuration);
        aimingController.EnableBlink(); // Start Warning
        yield return new WaitForSeconds(warningDuration);
        aimingController.enabled = false; // Stop Aiming        
        //laser.UpdatePower(ShotCtrl.power);
        laser.UpdatePower(shotCtrl.owner.GetStatValue(StatType.damage));
        laser.SetOwner(shotCtrl.owner);
        laser.transform.SetEulerAnglesZ(180);
        laser.gameObject.SetActive(true);
        laser.actvieLaser();
        yield return new WaitForSeconds(stopLaser);
        laser.Reset();
        laser.gameObject.SetActive(value: false);
    }
}
