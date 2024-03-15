using System.Collections;
using SpaceShip.Core;
using UnityEngine;

public class EdgeController : MonoBehaviour
{
	public bool isTop;
	public bool isBottom;
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("EnemyBullet") || collision.tag.Equals("PlayerBullet"))
		{
			if (collision.TryGetComponent<EdgeDontDestroy>(out _))
			{
				return;
			}
			
			if (collision.TryGetComponent<UbhBullet>(out var bullet))
			{
				if (!bullet.IsCanRecycle())
				{
					return;
				}
			}

			if (collision.TryGetComponent<DealDamageAgent>(out var agent))
			{
				if (agent.bullet != null)
				{
					CheckBulletTeamAndWall(agent.bullet.gameObject);
				}
				return;
			}

			CheckBulletTeamAndWall(collision.gameObject);
			/*if((collision.tag.Equals("EnemyBullet") && isBottom) || (collision.tag.Equals("PlayerBullet") && isTop))
            {
				HitCheck(collision.transform);
			} else
            {
				StartCoroutine(DestroyAfter(collision.transform));
            }*/
		}
		if (collision.tag.Equals("Item"))
		{
			collision.GetComponent<Item>().DestroyItem();
		}
	}

	private void CheckBulletTeamAndWall(GameObject targetCheck)
	{
		if((targetCheck.tag.Equals("EnemyBullet") && isBottom) || (targetCheck.tag.Equals("PlayerBullet") && isTop))
		{
			HitCheck(targetCheck.transform);
		} else
		{
			StartCoroutine(DestroyAfter(targetCheck.transform));
		}
	}

	private void HitCheck(Transform colTrans)
	{
		UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(colTrans.gameObject);
	}

	private IEnumerator DestroyAfter(Transform colTrans)
    {
	    if (colTrans.TryGetComponent<UbhBullet>(out var bullet))
	    {
		    if (bullet.gameObject.activeInHierarchy)
		    {
			    bullet.SetDestroyDelay(3f);
		    }
		    yield break;
	    }
	    if (colTrans.TryGetComponent<DealDamageAgent>(out var ddAgent))
	    {
		    if (ddAgent.bullet.gameObject.activeInHierarchy)
		    {
			    ddAgent.bullet.SetDestroyDelay(3f);
		    }
		    yield break;
	    }
		yield return new WaitForSeconds(3f);
		HitCheck(colTrans);
	}
}
