using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemMissile : MonoBehaviour, IDropItemBehaviour
{
    public GameObject missilePrefab;

    public PlaneController planeController;

    private bool _Shooting;

    public int numb = 5;

    public CharacterStatComponent weaponStats;

    private System.Random enemyRandom = new System.Random();

    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        planeController = PlaneController.Instance;
        weaponStats = target;
        DealDamage();

        VfxManager.instance.SpawnPowerUpVfx(PlaneController.Instance.transform.position);
        Debug.Log($"dropItem.dropItemConfig.item.name {dropItem.dropItemConfig.item.Name}");
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/Missile");
        UIManager.Instance.SpawnDropItemText(des);
    }

    public void DealDamage()
    {
        
        if (planeController == null) return;
        for (var i = 0; i < numb; i++)
        {
            var target = FindTarget();
            if (target == null) continue;
            var bullet = GetBullet(planeController.transform.position + new Vector3(0, -0.25f, 0), planeController.transform.rotation);
            var missileEffect = bullet.GetComponent<MissileEffect>();

            var missile = bullet.GetComponent<UbhBullet>();
            if (missile.TryGetComponent(out MissileProjectile missileProjectile))
            {
                if (i % 2 == 1)
                    missileProjectile.oppositePos = -1;
                else
                    missileProjectile.oppositePos = 1;
            }
            missile.Shot(angle: UbhUtil.GetAngleFromTwoPosition(planeController.transform, target.transform, UbhUtil.AXIS.X_AND_Y), speed: 15, homing: true, homingTarget: target.transform, homingAngleSpeed: 20f, accelSpeed: 0f, accelTurn: 0f, wave: false, waveSpeed: 0f, waveRangeSize: 1f, pauseAndResume: false, pauseTime: 1f, resumeTime: 1f, axisMove: UbhUtil.AXIS.X_AND_Y);
        }
    }

    private Transform FindTarget()
    {
        Transform target = null;
        GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
        if (genObj == null) return target;
        var genEnemy = genObj.GetComponent<GenEnemy>();
        if (genEnemy != null)
        {

            var listEnemies = genEnemy.GetListEnemies();
            var rand = listEnemies.Count - 1 >= 0 ? enemyRandom.Next(0, listEnemies.Count) : -1;
            if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform;
        }
        return target;
    }

    private UbhBullet GetBullet(Vector3 position, Quaternion rotation)
    {
        int missileIndex = 0;
        var bullet = missilePrefab;
        GameObject gameObject = UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(bullet, position, rotation, false);
        if (gameObject == null)
        {
            return null;
        }
        UbhBullet ubhBullet = gameObject.GetComponent<UbhBullet>();
        ubhBullet.owner = weaponStats;
        return ubhBullet;
    }
}
