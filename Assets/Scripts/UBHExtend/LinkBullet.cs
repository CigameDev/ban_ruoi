using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinkBullet : MonoBehaviour
{
    public UbhBullet firstPoint;
    public UbhBullet secondPoint;
    [SerializeField] private LineRenderer line;
    [SerializeField] private LineRenderer lineContract;

    public float rotateSpeed = 1f;
    public float targetAngle = 180f;

    public bool enableRay;
    public bool isRotate;

    public LinkBulletAim linkBulletAim;

    [Header("Collider")]
    public ColliderResize colliderResize;

    private Vector3 centerPoint;
    private float currentAngle = 0f;

    // Start is called before the first frame update
    void Start()
    {
        CastRay();
    }

    private void OnEnable()
    {
        currentAngle = 0f;
        enableRay = false;
        isRotate = false;
    }

    private void OnDisable()
    {
        SetRotate(false);
        SetEnableRay(false);
        linkBulletAim.ResetRay();
        RecyclePoint();
    }

    private void FixedUpdate()
    {
        RotateLinkBullet();
        CastRay();
    }

    private void CastRay()
    {
        if (!enableRay) return;
        line.positionCount = 2;
        
        line.SetPosition(0, firstPoint.transform.position);
        line.SetPosition(1, secondPoint.transform.position);
        lineContract.positionCount = 2;
        lineContract.SetPosition(0, firstPoint.transform.position);
        lineContract.SetPosition(1, secondPoint.transform.position);
    }

    public void RotateLinkBullet()
    {
        if (firstPoint == null || secondPoint == null || !firstPoint.gameObject.activeSelf || !secondPoint.gameObject.activeSelf) return;
        if (!isRotate) return;
        float angleDelta = Time.deltaTime * rotateSpeed;
        currentAngle += angleDelta;
        if (currentAngle < targetAngle)
        {
            firstPoint.transform.RotateAround(centerPoint, Vector3.back, angleDelta);
            secondPoint.transform.RotateAround(centerPoint, Vector3.back, angleDelta);

            var angleZ = UbhUtil.GetAngleFromTwoPosition(firstPoint.transform, secondPoint.transform, UbhUtil.AXIS.X_AND_Y);
            colliderResize.SetRotate(angleZ);
        } else
        {
            SetRotate(false);
            SetEnableRay(false);
            linkBulletAim.ResetRay();
            RecyclePoint();
        }
    }

    private void RecyclePoint()
    {
        firstPoint.Recycle();
        secondPoint.Recycle();
        Debug.Log("secondPoint Recycle");
    }

    public void SetSecondPoint(UbhBullet point)
    {
        secondPoint = point;
        
        //
        
    }

    public void SetAiming()
    {
        Debug.Log($"SetAiming {firstPoint.transform.position}");
        linkBulletAim.CastRay(firstPoint.transform.position, secondPoint.transform.position);
        var distance = Vector3.Distance(firstPoint.transform.position, secondPoint.transform.position);
        centerPoint = (firstPoint.transform.position + secondPoint.transform.position) / 2f;
        colliderResize.SetColliderWidth(0.5f, distance);
        colliderResize.SetColliderOffsetY(distance / 2);
    }

    public void SetRotate(bool rotate)
    {
        isRotate = rotate;
    }

    public void SetEnableRay(bool enable)
    {
        enableRay = enable;
        line.positionCount = 0;
        line.enabled = enable;
        lineContract.positionCount = 0;
        lineContract.enabled = enable;
    }
}
