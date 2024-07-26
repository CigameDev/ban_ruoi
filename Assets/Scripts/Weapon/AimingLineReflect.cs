using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingLineReflect : MonoBehaviour
{
    [SerializeField] public int rayNumbs;
    [SerializeField] private LineRenderer line;
    [SerializeField] private LayerMask reflectLayer;
    

    private float rotateZ;
    // Start is called before the first frame update
    void Start()
    {
        line.positionCount = rayNumbs + 1;
        line.SetPosition(0, transform.position);
        CastRay(transform.position, transform.up);
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.rotation.z != rotateZ) {
            rotateZ = transform.rotation.z;
            line.SetPosition(0, transform.position);
            CastRay(transform.position, transform.up);
        }
    }

    private void CastRay(Vector3 rayPos, Vector3 rayDir)
    {
        var pos = rayPos;
        var dir = rayDir;
        for(var i = 0; i < rayNumbs; i++)
        {
            var hits = Physics2D.RaycastAll(pos, dir, 20f, reflectLayer);
            if (hits.Length > 0 ) {
                var hit = hits[hits.Length - 1];
                pos = hit.point;
                dir = Vector3.Reflect(dir, hit.normal).normalized;
                line.SetPosition(i + 1, hit.point);
                
            } else
            {
                line.SetPosition(i + 1, dir * 10f);
            }
        }
    }
}
