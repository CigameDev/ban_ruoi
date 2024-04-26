using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetExplosionSize : MonoBehaviour
{
    public float minScale;
    public float maxScale;

    public List<Transform> listTransfrom;
    public List<Collider2D> listCollider;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetExplosionScale()
    {
        var scale = Random.Range(minScale, maxScale);
        foreach(Transform rendererTrans in listTransfrom)
        {
            rendererTrans.localScale *= scale;
        }
        foreach (CircleCollider2D collider in listCollider)
        {
            collider.radius *= scale;
        }
    }
}
