using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitWeapon : BaseWeapon, IWeapon
{
    private float rotationTime;

    public float journeyTime = 10f;

    // The time at which the animation started.
    private float startTime;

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
        StartCoroutine("LaunchOrbit");
        startTime = Time.time;
    }

    /*void Update()
    {
        var basePos = PlaneController.Instance.transform.position;
        // The center of the arc
        Vector3 center = basePos + Vector3.left * 0.1f;

        // Interpolate over the arc relative to center
        Vector3 riseRelCenter = basePos + Vector3.up - center;
        Vector3 setRelCenter = basePos + Vector3.down - center;

        // The fraction of the animation that has happened so far is
        // equal to the elapsed time divided by the desired time for
        // the total journey.
        float fracComplete = (Time.time - startTime) / journeyTime;

        transform.position = Vector3.Slerp(riseRelCenter, setRelCenter, fracComplete);
        transform.position += center;
        if(fracComplete >= 1)
        {
            startTime = Time.time;
        }
    }*/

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
        var curPos = basePos + Vector3.up * dir*2f;
        var curvePoint = basePos + Vector3.left * dir *0.1f;
        var target = basePos + Vector3.down * dir * 2f;
        while (true)
        {
            if (PlaneController.Instance.transform.position != basePos) {
                var offset = PlaneController.Instance.transform.position - basePos;
                basePos = PlaneController.Instance.transform.position;
                curPos = basePos + Vector3.up * dir * 2f;
                curvePoint = basePos + Vector3.left * dir * 0.1f;
                target = basePos + Vector3.down * dir * 2f;
                base.transform.position += offset;
                yield return new WaitForEndOfFrame();
                continue;
            }
            var lastPos = transform.position;
            selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * 1.5f;
            if (selfFrameCnt < 1f)
            {
                var startRelativeCenter = curPos - curvePoint;
                var endRelativeCenter = target - curvePoint;
                
                base.transform.position = basePos + Vector3.Slerp(startRelativeCenter, endRelativeCenter, selfFrameCnt);
                float angleFromTwoPosition = GetZangleFromTwoPosition(lastPos, transform.position);
                base.transform.SetEulerAnglesZ(angleFromTwoPosition);
            } else
            {
                dir = -1*dir;
                curPos = basePos + Vector3.up * dir * 2f;
                curvePoint = basePos + Vector3.left * dir * 0.1f;
                target = basePos + Vector3.down * dir * 2f;
                selfFrameCnt = 0;
            }
            
            yield return 0;
        }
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
