using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailCollider : MonoBehaviour
{
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private Collider2D edgeCollider;

    // Update is called once per frame
    void FixedUpdate()
    {
        UpdateTrailCollider();
    }

    void UpdateTrailCollider()
    {
        if (trail.positionCount > 0)
        {
            Vector3[] trailPositions = new Vector3[trail.positionCount];
            trail.GetPositions(trailPositions);

            Bounds bounds = new Bounds(trailPositions[0], Vector3.zero);
            for (int i = 1; i < trailPositions.Length; i++)
            {
                bounds.Encapsulate(trailPositions[i]);
            }

            edgeCollider.transform.position = bounds.center;
            edgeCollider.transform.rotation = trail.transform.rotation;
            edgeCollider.transform.localScale = bounds.size;
        }
    }
}
