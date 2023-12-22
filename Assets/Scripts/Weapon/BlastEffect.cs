using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastEffect : BaseWeaponEffect
{
    public CircleCollider2D effectCollider;

    public ParticleSystem effectParticle;

    public void SetEffectRadius(float radius)
    {
        //var ratio = radius / effectCollider.radius;
        effectCollider.radius = radius;
        var main = effectParticle.main;
        main.startSizeMultiplier *= radius;
    }

    public void DealDamage(float radius)
    {
        RaycastHit2D[] cirlceHitAll = Physics2D.CircleCastAll(transform.position, radius, transform.right*radius);
        DrawCircle(transform.position, Vector3.up, radius, 36);
        //Debug.LogError($"circleHitAll {cirlceHitAll.Length}");

        for(var i = 0; i < cirlceHitAll.Length; i++)
        {
            var hit = cirlceHitAll[i];
            if(hit.collider != null)
            {
                if (hit.collider.tag.Equals("Enemy"))
                {
                    hit.collider.GetComponent<EnemyController>().HitEnemy(_Power);
                    hit.collider.GetComponent<EnemyController>().TakeEffect(weaponEffect);
                }
            }
        }
    }

    void DrawCircle(Vector3 center, Vector3 normal, float radius, int segments)
    {
        float angle = 0f;
        float angleIncrement = 360f / segments;

        Vector3 previousPoint = Vector3.zero;
        Vector3 firstPoint = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float x = center.x + Mathf.Cos(Mathf.Deg2Rad * angle) * radius;
            float z = center.z + Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            Vector3 currentPoint = new Vector3(x, center.y, z);

            if (i > 0)
            {
                Debug.DrawLine(previousPoint, currentPoint);
            }
            else
            {
                firstPoint = currentPoint;
            }

            angle += angleIncrement;
            previousPoint = currentPoint;
        }

        // Vẽ đoạn kết nối giữa điểm cuối và điểm đầu để hoàn thành vòng tròn
        Debug.DrawLine(previousPoint, firstPoint);
    }
}
