using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderResize : MonoBehaviour
{
    public BoxCollider2D m_Collider;

    private void Start()
    {
        if (m_Collider == null)
        {
            m_Collider = GetComponent<BoxCollider2D>();
        }
    }

    public void SetColliderWidth(float width = -1, float height = -1)
    {
        if (width <= 0) width = m_Collider.size.x;
        if (height <= 0) width = m_Collider.size.y;
        m_Collider.size = new Vector3(width, height, 1);
        Debug.Log("Current BoxCollider Size : " + m_Collider.size);
    }

    public void SetColliderOffsetX(float offset)
    {
        m_Collider.offset = new Vector2(offset, m_Collider.offset.y);
    }

    public void SetColliderOffsetY(float offset)
    {
        m_Collider.offset = new Vector2(m_Collider.offset.x, offset);
    }

    public void SetRotate(float angleZ)
    {
        transform.SetEulerAnglesZ(angleZ);
    }
}
