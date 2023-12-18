using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReflectEdgeController : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("EnemyBullet"))
		{
			
			if (collision.TryGetComponent(out BulletReflect bullet))
            {
				Reflect(collision.transform, bullet);
			}
		}
	}

	private void Reflect(Transform colTrans, BulletReflect bullet)
	{
		Debug.Log($"bullet.reflectCount" + bullet.reflectCount);
		if (bullet.reflectCount >= bullet.maxCount) return;
		
		Debug.Log($"colTrans.rotation {colTrans.rotation.eulerAngles} trc");
		Vector3 dir = bullet.GetDirection();
        var hits = Physics2D.RaycastAll(colTrans.position, dir, 10f);
        Debug.DrawLine(colTrans.position, dir * 10f);
		Debug.Log($"line {hits.Length}");
		if (hits.Length > 0)
        {
			foreach(RaycastHit2D hit in hits)
            {
				if(hit.transform.gameObject.layer == gameObject.layer)
                {
					bullet.startPos = hit.point;
					bullet.reflectCount++;
					Vector3 reflectDir = Vector3.Reflect(dir, hit.normal);
					bullet.reflectDir = reflectDir;
					var rotation = Quaternion.FromToRotation(dir, reflectDir);
					colTrans.AddEulerAnglesZ(rotation.eulerAngles.z);
					Debug.Log($"colTrans.rotation {bullet.startPos} {colTrans.rotation.eulerAngles} sau");
					break;
				} else
                {
					Debug.LogError("fail");
					continue;
                }
				
			}
            
        }
    }
}
