using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AimingLineCenter : MonoBehaviour
{
    [SerializeField] private Transform parent;
    [SerializeField] private LineRenderer line;
    [SerializeField] private bool verticalIndicator;
    [SerializeField] private bool disableTween;
    void Start()
    {
        line.SetPosition(0, parent.position);
        line.SetPosition(1, parent.position);
        CastRay(parent.position);
    }

    // Update is called once per frame
    void OnEnable()
    {
        line.SetPosition(0, parent.position);
        line.SetPosition(1, parent.position);
        CastRay(parent.position);
    }

    private void CastRay(Vector3 rayPos)
    {
        line.positionCount = 2;
        var pos = rayPos;
        var dir = Vector3.Cross(parent.up, parent.forward);
        if (verticalIndicator) dir = parent.up;
        var startPos = -1* dir * 10f + pos;
        line.SetPosition(0, startPos);
        if(disableTween)
        {
            line.SetPosition(1, dir * 15f + pos);
        } else
        {
            DOTween.To(x => { startPos = -1 * dir * x + pos; line.SetPosition(1, startPos); }, 10f, -10f, 0.6f);
        }
    }

    public void SetRayWidth(float width)
    {
        line.startWidth = width;
        line.endWidth = width;  
    }

    public void CalculateCamWidth(float splitNumber)
    {
        var camSize = Camera.main.orthographicSize;
        var dimHeightHalf = camSize;
        var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
        var dimWidth = 2 * dimWidthHalf;
        var splitWidth = dimWidth / splitNumber;
        SetRayWidth(splitWidth);
    }
}
