using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinkBulletAim : MonoBehaviour
{
    [SerializeField] private LineRenderer line;
    [SerializeField] private Transform warningSign;
    [SerializeField] private Transform parentBullet;

    public void CastRay(Vector3 firstPos, Vector3 secondPos)
    {
        line.positionCount = 2;
        line.SetPosition(0, firstPos);
        var dir = (secondPos - firstPos).normalized;
        var startPos = firstPos;
        
        DOTween.To(x => { startPos = dir * x + firstPos; line.SetPosition(1, startPos); }, 0, Vector3.Distance(firstPos, secondPos), 0.3f);
        if (warningSign != null && line.positionCount > 1)
        {
            warningSign.position = Vector3.Lerp(firstPos, secondPos, 0.5f);
            warningSign.SetEulerAnglesZ(0 - parentBullet.rotation.z);
        }
    }

    public void ResetRay()
    {
        line.positionCount = 0;
    }
}
