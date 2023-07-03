using UnityEngine;

public class EdgeController : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("EnemyBullet") || collision.tag.Equals("PlayerBullet"))
		{
			HitCheck(collision.transform);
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
}
