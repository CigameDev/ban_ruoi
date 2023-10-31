using DG.Tweening;
using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
	public int point;

	public float maxHp;

	public float hp;

	public float _Hp;

	private Vector3 savePos;

	public Vector3[] path;

	public GameObject item;

	public GameObject coin;

	public int countCoin;

	public bool isMove;

	public bool isRotate;

	public float speedRotate;

	public float speedMove;

	public GenEnemy genEnemy;

	public GameObject explosion;

	private Transform objectPool;

	private float height;

	private float width;

	private void Awake()
	{
		objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
		float x = vector.x;
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		height = x - vector2.x;
		Vector3 vector3 = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0f, 0f));
		float x2 = vector3.x;
		Vector3 vector4 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		width = x2 - vector4.x;
	}

	private void OnEnable()
	{
		genEnemy = base.transform.parent.GetComponent<GenEnemy>();
		path = genEnemy.listPath.ToArray();
		_Hp = maxHp + (float)(genEnemy.level / 10) * (hp / 4f);
		hp = maxHp + (float)(genEnemy.level / 10) * (hp / 4f);
		if (isMove)
		{
			if (speedMove > 0f)
			{
				base.transform.position = path[0];
			}
			else
			{
				base.transform.position = new Vector3(0f, 4.25f, 0f);
			}
			savePos = base.transform.position;
			base.transform.position = new Vector3(0f, height / 2f + 0.5f, 0f);
			Tween tween = base.transform.DOMove(savePos, 2.5f).SetEase(Ease.Linear).OnComplete(ActiveBoss);
		}
		else
		{
			ActiveBoss();
		}
	}

	private void OnDisable()
	{
		if (isMove && speedMove > 0f)
		{
			base.transform.DOKill();
			return;
		}
		EnemyController[] componentsInChildren = base.gameObject.GetComponentsInChildren<EnemyController>();
		EnemyController[] array = componentsInChildren;
		foreach (EnemyController enemyController in array)
		{
			enemyController.transform.DOKill();
			enemyController.transform.localPosition = Vector3.zero;
		}
	}

	private void ActiveBoss()
	{
		if (isMove && speedMove > 0f)
		{
			if (!isRotate)
			{
				base.transform.DOPath(path, speedMove).SetLoops(-1).SetEase(Ease.Linear);
				return;
			}
			base.transform.DOPath(path, speedMove).SetLoops(-1).SetEase(Ease.Linear);
			base.transform.DORotate(new Vector3(0f, 0f, 360f), speedRotate, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1);
		}
		else
		{
			StartCoroutine(ChildCanMove());
		}
	}

	private IEnumerator ChildCanMove()
	{
		EnemyController[] listChilds = base.gameObject.GetComponentsInChildren<EnemyController>();
		EnemyController[] array = listChilds;
		foreach (EnemyController listChild in array)
		{
			yield return new WaitForSeconds(0.1f);
			listChild.MoveStart(10f);
		}
	}

	public void Die()
	{
		Transform root = base.transform.root;
		if (root.GetComponentsInChildren<BossController>().Length == 1)
		{
			if (item.GetComponent<Item>().id == 4)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(item, ExplosionPos(), Quaternion.identity);
				float x = UnityEngine.Random.Range(-12, 12);
				float y = UnityEngine.Random.Range(30, 35);
				gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(x, y));
				gameObject.GetComponent<Rigidbody2D>().AddTorque(4.5f);
			}
			else
			{
				Object.Instantiate(item, ExplosionPos(), Quaternion.identity);
			}
		}
		explosion.Spawn(base.transform.parent, ExplosionPos());
		for (int i = 0; i < countCoin; i++)
		{
			GameObject gameObject2 = coin.Spawn(objectPool, ExplosionPos());
			float x2 = UnityEngine.Random.Range(-12, 12);
			float y2 = UnityEngine.Random.Range(30, 35);
			gameObject2.GetComponent<Rigidbody2D>().AddForce(new Vector2(x2, y2));
			gameObject2.GetComponent<Rigidbody2D>().AddTorque(4.5f);
		}
		base.gameObject.Recycle();
		//PlaneController.Instance.AddCoin(point);
	}

	public Vector3 ExplosionPos()
	{
		Vector3 result = default(Vector3);
		if (isMove)
		{
			result = base.transform.position;
			return result;
		}
		EnemyController[] componentsInChildren = GetComponentsInChildren<EnemyController>(includeInactive: true);
		int num = 0;
		EnemyController[] array = componentsInChildren;
		foreach (EnemyController enemyController in array)
		{
			if (num > componentsInChildren.Length / 2)
			{
				result = enemyController.transform.position;
				if (result.x < -2.5f)
				{
					result.x = -2.5f;
				}
				if (result.x > 2.5f)
				{
					result.x = 2.5f;
				}
				if (result.y < -4.5f)
				{
					result.y = -4.5f;
				}
				if (result.y > 4.5f)
				{
					result.y = 4.5f;
				}
				return result;
			}
			num++;
		}
		return result;
	}
}
