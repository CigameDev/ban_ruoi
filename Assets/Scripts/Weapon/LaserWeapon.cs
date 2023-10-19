using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserWeapon : BaseWeapon, IWeapon
{
    public GameObject laserPrefab;

    public float cdTime;

    private bool _Shooting;

    public void DealDamage(Transform target)
    {
        var laserObj = PlaneController.Instance.laser;
        var laserEffect = laserObj.GetComponent<LaserBeam>();
        laserEffect.SetWeaponEffect(weaponEffect);
        PlaneController.Instance.isLaserCountDown = true;
        PlaneController.Instance.LaserstartTime = Time.time;
        PlaneController.Instance.AddLaser();
        Invoke("StopLaser", 1.5f);
        
    }

    public void RemoveEvents()
    {

    }

    public void SetEvents()
    {
    }

    // Start is called before the first frame update
    void Start()
    {
        SetEvents();
        StartCoroutine("FireLaser");
    }

    void OnDisable()
    {
        RemoveEvents();
        StopCoroutine("FireLaser");
        _Shooting = false;
    }


    IEnumerator FireLaser()
    {
        if (Manager.Instance.isEndGame) yield break;
        if (_Shooting)
        {
            yield break;
        }
        _Shooting = true;
        while (true)
        {
            if (!_Shooting) break;
            DealDamage(transform);
            yield return new WaitForSeconds(cdTime);
        }
    }

    void StopLaser()
    {
        PlaneController.Instance.isLaserCountDown = true;
    }
}
