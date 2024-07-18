using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContrainPosChildParent : MonoBehaviour
{
    public Transform parentTransform;
    private Vector3 lastPos;
    // Start is called before the first frame update
    void FixedUpdate()
    {
        Debug.Log($"transform.position {transform.position}");
        lastPos = transform.position;
    }

    private void OnDisable()
    {
        parentTransform.position = lastPos;
    }
}
