using BehaviorDesigner.Runtime;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateSharedVector3 : BehaviorTreeUpdateFloatShareVar
{
    public SharedVector3 vector3Variable;
    // Start is called before the first frame update
    void Start()
    {
        vector3Variable = (SharedVector3)Tree.GetVariable(varName);
        SetVector3(transform.position);
    }

    private void OnEnable()
    {
        SetVector3(transform.position);
    }

    // Update is called once per frame
    public void SetVector3(Vector3 value)
    {
        if (vector3Variable != null)
        {
            vector3Variable.SetValue(value);
        }
    }
}
