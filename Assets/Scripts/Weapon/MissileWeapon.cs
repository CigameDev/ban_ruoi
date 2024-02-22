using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileWeapon : BaseWeapon, IWeapon
{
    public float launchCD = 5;
    public PlaneController planeController;
    public GameObject [] _missilePrefab;

    private bool _Shooting;

    private int numb = 1;

    private float corrosiveCD = 5f;

    private float frozenCD = 5.1f;

    private float radiationCD = 5.2f;

    private float electricCD = 5.3f;

    private System.Random enemyRandom = new System.Random();

    private WeaponSettings settings;

    // Start is called before the first frame update
    void Start()
    {
        SetEvents();
        ApplySettings();
        StartCoroutine("LaunchMissile");
    }

    void OnEnable()
    {
        SetEvents();
    }

    void OnDisable()
    {
        RemoveEvents();
        _Shooting = false;
    }



    public void DealDamage(Transform target)
    {
        if (target == null) return;
        if (planeController == null) return;
        for (var i = 0; i < numb; i++)
        {
            var bullet = GetBullet(planeController.transform.position + new Vector3(0, -0.25f, 0), planeController.transform.rotation) ;
            var missileEffect = bullet.GetComponent<MissileEffect>();
            missileEffect.SetWeaponEffect(weaponEffect);
            
            var missile = bullet.GetComponent<UbhBullet>();
            if(missile.TryGetComponent(out MissileProjectile missileProjectile))
            {
                if(i % 2 == 1)
                    missileProjectile.oppositePos = -1;
                else
                    missileProjectile.oppositePos = 1;
            } 
            missile.Shot(angle: UbhUtil.GetAngleFromTwoPosition(planeController.transform, target.transform, UbhUtil.AXIS.X_AND_Y), speed: 15, homing: true, homingTarget: target.transform, homingAngleSpeed: 20f, accelSpeed: 0f, accelTurn: 0f, wave: false, waveSpeed: 0f, waveRangeSize: 1f, pauseAndResume: false, pauseTime: 1f, resumeTime: 1f, axisMove: UbhUtil.AXIS.X_AND_Y);
        }
    }
    public void RemoveEvents()
    {
    }

    public void SetEvents()
    {
        planeController = PlaneController.Instance;
    }

    IEnumerator LaunchMissile()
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
            var target = FindTarget();
            DealDamage(target);
            yield return new WaitForSeconds(launchCD);
        }
    }

    private Transform FindTarget()
    {
        Transform target = null;
        GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
        if (genObj == null) return target;
        var genEnemy = genObj.GetComponent<GenEnemy>();
        if(genEnemy != null)
        {
            
            var listEnemies = genEnemy.GetListEnemies();
            var rand = listEnemies.Count - 1 >= 0? enemyRandom.Next(0, listEnemies.Count): -1;
            if(listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform;
        }
        return target;
    }

    private UbhBullet GetBullet(Vector3 position, Quaternion rotation)
    {
        int missileIndex = 0;
        switch(weaponEffect)
        {
            case WeaponEffect.Radiant:
                break;
            case WeaponEffect.Corrosive:
                missileIndex = 1;
                break;
            case WeaponEffect.Frozen:
                missileIndex = 2;
                break;
            case WeaponEffect.Shock:
                missileIndex = 3;
                break;
        }
        var bullet = _missilePrefab[missileIndex];
        GameObject gameObject = UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(bullet, position, rotation, false);
        if (gameObject == null)
        {
            return null;
        }
        UbhBullet ubhBullet = gameObject.GetComponent<UbhBullet>();
        ubhBullet.owner = weaponStats;
        return ubhBullet;
    }

    public void UpdateMissileQty(int qty)
    {
        numb = qty;
    }

    public override void SetWeaponEffect(WeaponEffect effect)
    {
        ApplySettings();
        var planeStatComp = planeController.GetComponent<CharacterStatComponent>(); // apply stat damage base and multiply
        UpdateBaseStats(planeStatComp);
        weaponStats.AddBuff(settings.missileStatModifiers);
        base.SetWeaponEffect(effect);
        switch (effect)
        {
            case WeaponEffect.Corrosive:
                launchCD = corrosiveCD;
                break;
            case WeaponEffect.Frozen:
                launchCD = frozenCD;
                break;
            case WeaponEffect.Radiant:
                launchCD = radiationCD;
                break;
            case WeaponEffect.Shock:
                launchCD = electricCD;
                break;
        }
    }

    private void ApplySettings()
    {
        settings = GameServiceManager.Instance.weaponSettings;
        corrosiveCD = settings.missileCorrosiveCD;
        frozenCD = settings.missileFrozenCD;
        radiationCD = settings.missileRadiationCD;
        electricCD = settings.missileElectricCD;
        
    }
}
