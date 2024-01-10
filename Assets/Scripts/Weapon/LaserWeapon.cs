using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserWeapon : BaseWeapon, IWeapon
{
    public GameObject[] laserPrefab;

    public float cdTime;

    public float LasertimeItemActive = 0.6f;

    public float gap = 0.5f;

    private bool _Shooting;

    private List<LaserBeam> listLasers = new();

    private bool isLaserCountDown;

    private float LaserstartTime;

    private float corrosiveCD = 5f;

    private float frozenCD = 5.1f;

    private float radiationCD = 5.2f;

    private float electricCD = 5.3f;

    private WeaponSettings settings;

    private int laserIndex;

    public void DealDamage(Transform target)
    {
        isLaserCountDown = true;
        LaserstartTime = Time.time;
        foreach (LaserBeam laser in listLasers)
        {
            laser.gameObject.SetActive(value: true);
        }
        Invoke("StopLaser", 1.5f);
    }

    public override void SetWeaponEffect(WeaponEffect effect)
    {
        ApplySettings();
        base.SetWeaponEffect(effect);
        switch (effect)
        {
            case WeaponEffect.Corrosive:
                laserIndex = 0;
                cdTime = corrosiveCD;
                break;
            case WeaponEffect.Frozen:
                laserIndex = 1;
                cdTime = frozenCD;
                break;
            case WeaponEffect.Radiant:
                laserIndex = 2;
                cdTime = radiationCD;
                break;
            case WeaponEffect.Shock:
                laserIndex = 3;
                cdTime = electricCD;
                break;
        }
        var laser = laserPrefab[laserIndex];
        var laserObj = Instantiate(laser, PlaneController.Instance.transform);
        var laserEffect = laserObj.GetComponent<LaserBeam>();
        laserEffect.SetWeaponEffect(effect);
        var planeStatComp = PlaneController.Instance.GetComponent<CharacterStatComponent>(); // apply stat damage base and multiply
        UpdateBaseStats(planeStatComp);
        weaponStats.RemoveBuff(settings.laseStatModifiers);
        weaponStats.AddBuff(settings.laseStatModifiers);
        laserEffect.SetOwner(weaponStats);
        laserEffect.UpdatePower(weaponStats.GetStatValue(StatType.damage));
        listLasers.Add(laserEffect);
        SetLaserPosition();
    }

    public void SetLaserPosition()
    {
        
        for(var i = 0; i < listLasers.Count; i++)
        {
            var laser = listLasers[i];
            var xOffset = (i % 2 != 0) ? (gap * Mathf.Ceil((float)i / 2f)) : (0 - gap * (float)i / 2f);
            if(listLasers.Count%2 == 0 && i % 2 == 0)
            {
                xOffset = (gap * Mathf.Ceil((float)(i + 1) / 2f))*-1;
            }
            var yOffset = 0.25f;
            if (i > 1)
            {
                yOffset = 0f;
            }
            laser.SetLauncherActive(xOffset >= 1f);
            laser.transform.localPosition = new Vector3(xOffset, yOffset, 0);
        }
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

    private void Update()
    {
        if (isLaserCountDown)
        {
            //UIManager.Instance.ActiveCountDownLaser(1f - (Time.time - LaserstartTime) / LasertimeItemActive);
            if (Time.time - LaserstartTime >= LasertimeItemActive)
            {
                isLaserCountDown = false;
                ResetLaser();
            }
        }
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

    public void ResetLaser()
    {
        foreach (LaserBeam laser in listLasers)
        {
            laser.Reset();
            laser.gameObject.SetActive(value: false);
        }
    }

    private void ApplySettings()
    {
        settings = GameServiceManager.Instance.weaponSettings;
        LasertimeItemActive = settings.laserActiveTime;
        corrosiveCD = settings.laserCorrosiveCD;
        frozenCD = settings.laserFrozenCD;
        radiationCD = settings.laserRadiationCD;
        electricCD = settings.laserElectricCD;
        gap = settings.laserSpacing;
    }
}
