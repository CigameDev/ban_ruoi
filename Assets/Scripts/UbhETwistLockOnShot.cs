using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UbhETwistLockOnShot : ETwistShot
{
    public bool _SetTargetFromTag = true;

    public string _TargetTagName = "Player";

    public Transform _TargetTransform;

    public bool _Aiming;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Shot()
    {
        if (_Shooting)
        {
            return;
        }
        AimTarget();
        if (_TargetTransform == null)
        {
            UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
            return;
        }
        if (_repeat > 0 && countShot >= _repeat)
        {
            base.ShotCtrl.StopShotRoutine();
            base.TriggerCallback();
            return;
        }
        base.Shot();
        countShot++;
        if (_Aiming)
        {
            StartCoroutine(AimingCoroutine());
        }
    }

    protected virtual void AimTarget()
    {
        if (_TargetTransform == null && _SetTargetFromTag)
        {
            _TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
        }
        if (_TargetTransform != null)
        {
            _CenterAngle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
        }
    }

    protected IEnumerator AimingCoroutine()
    {
        while (_Aiming && _Shooting)
        {
            AimTarget();
            yield return 0;
        }
    }

    //protected override IEnumerator ShotCoroutine()
    //{
    //    if (_BulletNum <= 0 || _BulletSpeed <= 0f || _WayNum <= 0)
    //    {
    //        UnityEngine.Debug.LogWarning("Cannot shoot because BulletNum or BulletSpeed or WayNum is not set.");
    //        yield break;
    //    }

    //    if (_Shooting)
    //    {
    //        yield break;
    //    }

    //    _Shooting = true;

    //    int wayIndex = 0;

    //    for (int i = 0; i < _BulletNum; i++)
    //    {
    //        if (0 < i && 0f < _NextLineDelay)
    //        {
    //            yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
    //        }

    //        UbhBullet bullet = GetBullet(transform.position, transform.rotation);

    //        if (bullet == null)
    //        {
    //            break;
    //        }

    //        float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
    //        float angle = UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle);

    //        ShotBullet(bullet, _BulletSpeed, angle, false, null, 0f, true, _WaveSpeed, _WaveRangeSize);

    //        AutoReleaseBulletGameObject(bullet.gameObject);

    //        wayIndex++;
    //    }

    //    FinishedShot();
    //}
}
