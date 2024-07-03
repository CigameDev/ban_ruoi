using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetExplosionSize : MonoBehaviour
{
    public float minScale;
    public float maxScale;

    public List<Transform> listTransfrom;
    public List<Collider2D> listCollider;

    public List<Vector3> listOriginScale = new();
    public List<float> listOriginRadius = new();

    void Start()
    {
    }

    public void SetExplosionScale()
    {
        for (var i = 0; i < listTransfrom.Count; i++)
        {
            var transf = listTransfrom[i];
            var originScale = new Vector3(1f, 1f, 1f);
            if (i < listOriginScale.Count) originScale = listOriginScale[i];
            transf.localScale = originScale;
            Debug.Log($"ExplosionScale {originScale} {i}");
        }
        for (var i = 0; i < listCollider.Count; i++)
        {
            var circleCollider = (CircleCollider2D)listCollider[i];
            var originRadius = 1f;
            if (i < listOriginRadius.Count) originRadius = listOriginRadius[i];
            circleCollider.radius = originRadius;
        }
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
