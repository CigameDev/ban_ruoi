using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOutZone : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    protected void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("OutZone"))
        {
            base.gameObject.Recycle();
        }
    }
}
