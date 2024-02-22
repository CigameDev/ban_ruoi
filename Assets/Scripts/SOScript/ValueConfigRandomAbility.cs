using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ValueConfigRandomAbility", menuName = "ScriptableObjects/ValueConfigRandomAbility")]
public class ValueConfigRandomAbility : ScriptableObject  
{
    public List<float> Values;

    public float GetValueConfig(int index)
    {
        if(Values.Count == 0|| index >= Values.Count || index < 0)
        {
            Debug.LogError("chua co phan tu nao hoac ngoai pham vi");
        }    
        return Values[index];
    }    
}
