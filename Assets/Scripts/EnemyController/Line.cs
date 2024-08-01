using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Transform tfShielder;
    private Transform tfNormal;

    private float startWidth = 0.1f;
    private float endWidth = 0.1f;


    public bool isUpdate;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
        tfShielder = transform.parent;
    }

    public void SetLine()
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0,tfShielder.position);
        lineRenderer.SetPosition(1,tfNormal.position);
    }

    private void Update()
    {
        if (!isUpdate) return;
        SetLine();
    }

    public void SetTfEnemy(Transform tf)
    {
        tfNormal = tf;
        isUpdate = true;
    }    

    public void SetBossTransform()
    {
        if (GenEnemy.Instance == null) return;
        tfNormal = GenEnemy.Instance.GetBossTransform();
        isUpdate = true;
    }
}
