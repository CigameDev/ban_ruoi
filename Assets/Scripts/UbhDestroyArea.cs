using UnityEngine;

public class UbhDestroyArea : UbhMonoBehaviour
{
	[SerializeField]
	private bool _UseCenterCollider;

	[SerializeField]
	private BoxCollider2D _ColCenter;

	[SerializeField]
	private BoxCollider2D _ColTop;

	[SerializeField]
	private BoxCollider2D _ColBottom;

	[SerializeField]
	private BoxCollider2D _ColRight;

	[SerializeField]
	private BoxCollider2D _ColLeft;

	private void Start()
	{
		if (!(_ColCenter == null) && !(_ColTop == null) && !(_ColBottom == null) && !(_ColRight == null) && !(_ColLeft == null))
		{
			UbhManager ubhManager = Object.FindObjectOfType<UbhManager>();
			if (ubhManager != null && ubhManager._ScaleToFit)
			{
				Vector2 a = Camera.main.ViewportToWorldPoint(new Vector2(1f, 1f));
				Vector2 size = a * 2f;
				size.x += 0.5f;
				size.y += 0.5f;
				Vector2 zero = Vector2.zero;
				_ColCenter.size = size;
				_ColTop.size = size;
				Vector2 offset = _ColTop.offset;
				zero.x = offset.x;
				zero.y = size.y;
				_ColTop.offset = zero;
				_ColBottom.size = size;
				Vector2 offset2 = _ColBottom.offset;
				zero.x = offset2.x;
				zero.y = 0f - size.y;
				_ColBottom.offset = zero;
				Vector2 zero2 = Vector2.zero;
				zero2.x = size.y;
				zero2.y = size.x;
				_ColRight.size = zero2;
				zero.x = size.x / 2f + zero2.x / 2f;
				Vector2 offset3 = _ColRight.offset;
				zero.y = offset3.y;
				_ColRight.offset = zero;
				_ColLeft.size = zero2;
				zero.x = 0f - size.x / 2f - zero2.x / 2f;
				Vector2 offset4 = _ColLeft.offset;
				zero.y = offset4.y;
				_ColLeft.offset = zero;
			}
			_ColCenter.enabled = _UseCenterCollider;
			_ColTop.enabled = !_UseCenterCollider;
			_ColBottom.enabled = !_UseCenterCollider;
			_ColRight.enabled = !_UseCenterCollider;
			_ColLeft.enabled = !_UseCenterCollider;
		}
	}

	private void OnTriggerEnter2D(Collider2D c)
	{
		if (!_UseCenterCollider)
		{
			HitCheck(c.transform);
		}
	}

	private void OnTriggerExit2D(Collider2D c)
	{
		if (_UseCenterCollider)
		{
			HitCheck(c.transform);
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!_UseCenterCollider)
		{
			HitCheck(c.transform);
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (_UseCenterCollider)
		{
			HitCheck(c.transform);
		}
	}

	private void HitCheck(Transform colTrans)
	{
		string name = colTrans.name;
		if (name.Contains("EnemyBullet") || name.Contains("PlayerBullet"))
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(colTrans.parent.gameObject);
		}
		else if (!name.Contains("Player"))
		{
			UnityEngine.Object.Destroy(colTrans.gameObject);
		}
	}
}
