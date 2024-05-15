using SpaceShip.Core;
using UnityEngine;

public class FrozenVFXScaler : MonoBehaviour
{
    public Renderer parentRenderer;
    public Renderer selfRenderer;

    public float originRenderSize;
    [Range(0f, 1f)] public float randomMinRadius = 0f;
    [Range(0f, 1f)] public float randomMaxRadius = 0f;

    public float OriginRenderSize => originRenderSize == 0 ? (selfRenderer?.bounds.size.y ?? 1f) : originRenderSize;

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
        parentRenderer = transform.parent.GetComponentInChildren<Renderer>();
        if (parentRenderer != null)
        {
            transform.localScale = Vector3.one;
            float ratio = Mathf.Min(parentRenderer.bounds.size.x,parentRenderer.bounds.size.y) / OriginRenderSize;
            transform.localScale = Vector3.one  * ratio;

            var area = transform.parent.GetComponent<IArea>();
            if (area != null)
            {
                var collider = area.GetCollider();
                var targetPoint = transform.position;
                int count = 0;
                do
                {
                    targetPoint = area.GetCenter() + Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)) *
                        (Vector2.up * area.GetRadius() * Random.Range(randomMinRadius, randomMaxRadius));
                    count++;
                } while (!collider.OverlapPoint(targetPoint) && count < 100);

                transform.position = targetPoint;
            }
        }
    }
}