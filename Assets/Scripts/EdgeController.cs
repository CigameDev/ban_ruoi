using System.Collections;
using UnityEngine;

public class EdgeController : MonoBehaviour
{
	public bool isTop;
	public bool isBottom;
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("EnemyBullet") || collision.tag.Equals("PlayerBullet"))
		{
			if((collision.tag.Equals("EnemyBullet") && isBottom) || (collision.tag.Equals("PlayerBullet") && isTop))
            {
				HitCheck(collision.transform);
			} else
            {
				StartCoroutine(DestroyAfter(collision.transform));
            }
		}
		if (collision.tag.Equals("Item"))
		{
			collision.GetComponent<Item>().DestroyItem();
		}
	}

	private void HitCheck(Transform colTrans)
	{
		UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(colTrans.gameObject);
	}

	private IEnumerator DestroyAfter(Transform colTrans)
    {
		yield return new WaitForSeconds(3f);
		HitCheck(colTrans);
	}
}
