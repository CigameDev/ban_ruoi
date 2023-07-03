using UnityEngine;

public class Electric : MonoBehaviour
{
	private Transform objectPool;

	public GameObject explosionBulletPlayer;

	private void Start()
	{
		objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("Player"))
		{
			PlaneController.Instance.Die();
		}
		if (collision.tag.Equals("PlayerBullet"))
		{
			explosionBulletPlayer.Spawn(objectPool, collision.transform.position);
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(collision.gameObject);
		}
	}
}
