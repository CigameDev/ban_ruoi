using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float damage;

    private void OnTriggerEnter2D(Collider2D c)
    {
        if(c.CompareTag("Player"))
        {
            //c.GetComponent<PlaneController>().OnHit(damage);
        }    
    }
}
