using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderResizeSplitScreen : MonoBehaviour
{
    public BoxCollider2D m_Collider;
    public float initHeight;

    private void Start()
    {
        if(m_Collider == null)
        {
            m_Collider = GetComponent<BoxCollider2D>();
        }
        if(initHeight == 0 && m_Collider != null)
        {
            initHeight = m_Collider.size.y;
        }
    }

    public void CalculateCamWidth(float splitNumber)
    {
        var camSize = Camera.main.orthographicSize;
        var dimHeightHalf = camSize;
        var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
        var dimWidth = 2 * dimWidthHalf;
        var splitWidth = dimWidth / splitNumber;
        Debug.Log($"dimWidth {dimWidth}");
        SetColliderWidth(splitWidth);
    }

    public void SetColliderWidth(float width)
    {
        m_Collider.size = new Vector3(width, initHeight, 1);
        Debug.Log("Current BoxCollider Size : " + m_Collider.size);
    }
}
