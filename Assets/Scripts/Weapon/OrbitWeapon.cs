using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitWeapon : BaseWeapon, IWeapon
{
    private float rotationTime;
    public void DealDamage(Transform target)
    {
        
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
        //StartCoroutine("LaunchOrbit");
        var basePos = PlaneController.Instance.transform.position;
        var curPos = basePos + Vector3.up ;
        var curvePoint = basePos + Vector3.left;
        var target = basePos + Vector3.down ;
        var path = EvaluateSlerpPoints(curPos, curvePoint, basePos, 20);
        transform.DOPath(path.ToArray(), 2f, PathType.CatmullRom).SetLoops(-1);
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    IEnumerator LaunchOrbit()
    {
        yield return new WaitForEndOfFrame();
        float selfFrameCnt = 0f;
        var dir = 1;
        var basePos = PlaneController.Instance.transform.position;
        var curPos = basePos + Vector3.up * dir;
        var curvePoint = basePos + Vector3.left * dir *2;
        var target = basePos + Vector3.down * dir;
        while (true)
        {
            selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * 1.5f;
            if (selfFrameCnt < 1f)
            {
                Vector3 m1 = Vector3.Lerp(curPos, curvePoint, selfFrameCnt);
                Vector3 m2 = Vector3.Lerp(curvePoint, target, selfFrameCnt);

                float angleFromTwoPosition = GetZangleFromTwoPosition(m1, m2);

                base.transform.position = Vector3.Lerp(m1, m2, selfFrameCnt);
                base.transform.SetEulerAnglesZ(angleFromTwoPosition);
            } else
            {
                dir = -1*dir;
                curPos = basePos + Vector3.up * dir;
                curvePoint = basePos + Vector3.left * dir * 2;
                target = basePos + Vector3.down * dir;
                selfFrameCnt = 0;
            }
            yield return 0;
        }
    }

    List<Vector3> EvaluateSlerpPoints(Vector3 start, Vector3 end, Vector3 center, int count = 10)
    {
        var startRelativeCenter = start - center;
        var endRelativeCenter = end - center;

        var f = 1f / count;
        List<Vector3> list = new(); 
        for (var i = 0f; i < 1 + f; i += f)
        {
            list.Add(Vector3.Slerp(startRelativeCenter, endRelativeCenter, i) + center);
        }
        return list;
    }

    private float GetZangleFromTwoPosition(Vector3 fromTrans, Vector3 toTrans)
    {
        if (fromTrans == null || toTrans == null)
        {
            return 0f;
        }
        Vector3 position = toTrans;
        float x = position.x;
        Vector3 position2 = fromTrans;
        float y = x - position2.x;
        Vector3 position3 = toTrans;
        float y2 = position3.y;
        Vector3 position4 = fromTrans;
        float x2 = y2 - position4.y;
        float angle = Mathf.Atan2(y, x2) * 57.29578f;
        return 0f - UbhUtil.Get360Angle(angle);
    }
}
