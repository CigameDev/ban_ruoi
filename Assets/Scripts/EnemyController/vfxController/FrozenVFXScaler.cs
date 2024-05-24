using SpaceShip.Core;
using UnityEngine;

public class FrozenVFXScaler : MonoBehaviour
{
    public Renderer parentRenderer;
    public Renderer selfRenderer;

    public float originRenderSize;
    [Range(0f, 1f)] public float randomMinRadius = 0f;
    [Range(0f, 1f)] public float randomMaxRadius = 0f;
    public float minSize = -1f;
    public float maxSize = -1f;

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
        var area = transform.parent.GetComponent<IArea>();
        var colliderSize = area == null ? 0f : Mathf.Min(area.GetRadius().x, area.GetRadius().y);
        parentRenderer = transform.parent.GetComponentInChildren<Renderer>();
        var sizeRender = parentRenderer == null
            ? 0
            : Mathf.Min(parentRenderer.bounds.size.x, parentRenderer.bounds.size.y);
        float size = Mathf.Max(colliderSize, sizeRender);
        transform.localScale = Vector3.one;
        float ratio = size / OriginRenderSize;
        var clampMin = (minSize >= 0 ? Mathf.Max(minSize, ratio) : ratio);
        var clampMax = (maxSize >= 0 ? Mathf.Min(maxSize, clampMin) : clampMin);
        transform.localScale = Vector3.one * clampMax;
        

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