using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileWeapon : BaseWeapon, IWeapon
{
    public float launchCD = 5f;
    public PlaneController planeController;
    public GameObject _missilePrefab;

    private System.Random enemyRandom = new System.Random();

    // Start is called before the first frame update
    void Start()
    {
        SetEvents();
        StartCoroutine("LaunchMissile");
    }

    void OnEnable()
    {
        SetEvents();
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    

    public void DealDamage(Transform target)
    {
        if (target = null) return;
        if (planeController == null) return;
        var bullet = GetBullet(planeController.transform.position, planeController.transform.rotation);
        var missile = _missilePrefab.GetComponent<UbhBullet>();
        missile.Shot(angle: UbhUtil.GetAngleFromTwoPosition(planeController.transform, target.transform, UbhUtil.AXIS.X_AND_Y), speed: 10f, homing: true, homingTarget: bullet.transform, homingAngleSpeed: 20f, accelSpeed: 0f, accelTurn: 0f, wave: false, waveSpeed: 0f, waveRangeSize: 1f, pauseAndResume: false, pauseTime: 1f, resumeTime: 1f, axisMove: UbhUtil.AXIS.X_AND_Y);
    }

    public void RemoveEvents()
    {
        throw new System.NotImplementedException();
    }

    public void SetEvents()
    {
        planeController = PlaneController.Instance;
    }

    IEnumerator LaunchMissile()
    {
        //if (Manager.Instance.isEndGame) yield break;
        while (true)
        {
            yield return new WaitForSeconds(launchCD);
            var target = FindTarget();
            DealDamage(target);
        }
    }

    public void UpdatePool(Transform pool)
    {
        objectPool = pool;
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
            var rand = enemyRandom.Next(0, listEnemies.Count);
            target = listEnemies[rand].transform;
        }
        return target;
    }

    private UbhBullet GetBullet(Vector3 position, Quaternion rotation)
    {
        var bullet = _missilePrefab;
        GameObject gameObject = UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(bullet, position, rotation, false);
        if (gameObject == null)
        {
            return null;
        }
        UbhBullet ubhBullet = gameObject.GetComponent<UbhBullet>();
        return ubhBullet;
    }
}
