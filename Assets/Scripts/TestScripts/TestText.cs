using DamageNumbersPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestText : MonoBehaviour
{
    public DamageNumber damageNumber; 
    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            SpawnDropItemText(damageNumber, Vector3.zero, "hahaha");
        }    
    }

    private void SpawnDropItemText(DamageNumber prefab,Vector3 pos,string text)
    {
        var popup = prefab.Spawn(pos, text);
    }    
}
