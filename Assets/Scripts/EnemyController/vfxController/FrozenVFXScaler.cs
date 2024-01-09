using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrozenVFXScaler : MonoBehaviour
{
    public Renderer parentRenderer;
    public Renderer selfRenderer;
    // Start is called before the first frame update
    void Start()
    {
        selfRenderer = GetComponent<Renderer>();
        Resize();
    }

    private void OnEnable()
    {
        Resize();
    }

    void Resize()
    {
        parentRenderer = transform.parent.GetComponent<Renderer>();
        if (parentRenderer != null && selfRenderer != null)
        {
            float ratio = parentRenderer.bounds.size.y / selfRenderer.bounds.size.y;
            transform.localScale *= ratio;
        }
    }
}
