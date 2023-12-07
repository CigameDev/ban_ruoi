using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletReflect : MonoBehaviour
{
    public int maxCount = 3;
    public int reflectCount = 0;
    public Vector3 startPos;
    public Vector3 reflectDir;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        reflectCount = 0;
    }

    private void Update()
    {
        var dir = GetDirection();
        if (reflectCount > 0)
        {
            dir = reflectDir;
            
        }
        Debug.DrawLine(transform.position, dir * 3f, Color.green);
    }

    private void OnEnable()
    {
        reflectCount = 0;
        startPos = transform.position;
    }

    private void OnDisable()
    {
        reflectCount = 0;
        reflectDir = Vector3.zero;
    }

    private void OnDestroy()
    {
        reflectCount = 0;
        reflectDir = Vector3.zero;
    }

    public Vector3 GetDirection()
    {
        if (reflectCount > 0) return reflectDir;
        var dir = (transform.position - startPos);
        return dir;
    }
}
