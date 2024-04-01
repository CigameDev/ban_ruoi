using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;


public class TestBone : MonoBehaviour
{
    [SerializeField] Transform Aircraft;

    [SerializeField] Transform plane;

    private void Start()
    {
        
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            plane.parent = Aircraft;
            plane.localPosition = Vector3.zero;
            //plane.localPosition = new Vector3(0,0.69f,0);
        }    

        if(Input.GetMouseButtonDown (1))
        {
            plane.parent = null;
        }
    }
}
