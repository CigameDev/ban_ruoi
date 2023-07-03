using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
	public Sprite[] spriteEnemy;

	public int point;

	public float speedMove;

	public bool canMove;

	public TypePath typePath;

	public float maxHp;

	public float _Hp;

	public bool isBoss;

	public bool isChildOfBoss;

	public bool isRotate;

	public float speedRotate;

	public int index;

	public int countCoin;

	public GameObject coin;

	public GameObject explosion;

	public GameObject explosionBulletPlayer;

	private GenEnemy genEnemy;

	private Transform objectPool;

	public List<Vector3> listPath = new List<Vector3>();

	private float height;

	private float width;

	private int row = 4;

	private Vector3 posOfQueue;

	public List<GameObject> Item;

	private void Awake()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
		float x = vector.x;
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		height = x - vector2.x;
		Vector3 vector3 = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0f, 0f));
		float x2 = vector3.x;
		Vector3 vector4 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		width = x2 - vector4.x;
		objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
	}

	private void OnEnable()
	{
		listPath.Clear();
		if (!isChildOfBoss)
		{
			genEnemy = base.transform.GetComponentInParent<GenEnemy>();
			if (genEnemy.data.path[genEnemy.level] != -1)
			{
				base.transform.GetChild(0).GetComponentInChildren<SpriteRenderer>().sprite = spriteEnemy[genEnemy.data.typePath[genEnemy.level]];
			}
			_Hp = maxHp + (float)(genEnemy.level / 10) * (maxHp / 3f);
			if (genEnemy.isQueue)
			{
				index = genEnemy.index;
			}
			if (GetComponent<UbhShotCtrl>() != null)
			{
				GetComponent<UbhShotCtrl>().StartShotRoutine();
			}
		}
		else
		{
			BossController component = base.transform.parent.GetComponent<BossController>();
			for (int i = 0; i < component.path.Length; i++)
			{
				listPath.Add(component.path[i]);
			}
			UbhShotCtrl[] componentsInChildren = component.GetComponentsInChildren<UbhShotCtrl>();
			UbhShotCtrl[] array = componentsInChildren;
			foreach (UbhShotCtrl ubhShotCtrl in array)
			{
				ubhShotCtrl.StartShotRoutine();
			}
		}
		if (isRotate)
		{
			base.transform.DORotate(new Vector3(0f, 0f, 360f), speedRotate, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1);
		}
		if (canMove && typePath != 0)
		{
			Move(genEnemy.speedMove);
		}
	}

	private void OnDisable()
	{
		base.transform.DOKill();
	}

	private void OnTriggerEnter2D(Collider2D c)
	{
		if (c.tag.Equals("PlayerBullet"))
		{
			Vector3 position = c.transform.position;
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.gameObject);
			if (position != Vector3.zero)
			{
				explosionBulletPlayer.Spawn(objectPool, position);
				BulletController component = c.GetComponent<BulletController>();
				HitEnemy(component._Power);
			}
		}
	}

	public void HitEnemy(float power)
	{
		if (isChildOfBoss)
		{
			BossController component = base.transform.parent.GetComponent<BossController>();
			component.hp -= power;
			if (component.hp <= 0f)
			{
				component.Die();
			}
		}
		else
		{
			_Hp -= power;
			if (_Hp <= 0f)
			{
				EnemyDie();
			}
		}
	}

	public void EnemyDie()
	{
		if (_Hp <= 0f)
		{
			explosion.Spawn(objectPool, base.transform.position);
			switch (UnityEngine.Random.Range(0, 100))
			{
			case 0:
			{
				GameObject gameObject8 = Item[0].Spawn(objectPool, base.transform.position);
				float x8 = UnityEngine.Random.Range(-5, 5);
				float y8 = UnityEngine.Random.Range(30, 35);
				gameObject8.GetComponent<Rigidbody2D>().AddForce(new Vector2(x8, y8));
				gameObject8.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 9:
			{
				GameObject gameObject7 = Item[1].Spawn(objectPool, base.transform.position);
				float x7 = UnityEngine.Random.Range(-5, 5);
				float y7 = UnityEngine.Random.Range(30, 35);
				gameObject7.GetComponent<Rigidbody2D>().AddForce(new Vector2(x7, y7));
				gameObject7.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 15:
			{
				GameObject gameObject6 = Item[2].Spawn(objectPool, base.transform.position);
				float x6 = UnityEngine.Random.Range(-5, 5);
				float y6 = UnityEngine.Random.Range(30, 35);
				gameObject6.GetComponent<Rigidbody2D>().AddForce(new Vector2(x6, y6));
				gameObject6.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 26:
			{
				GameObject gameObject5 = Item[3].Spawn(objectPool, base.transform.position);
				float x5 = UnityEngine.Random.Range(-5, 5);
				float y5 = UnityEngine.Random.Range(30, 35);
				gameObject5.GetComponent<Rigidbody2D>().AddForce(new Vector2(x5, y5));
				gameObject5.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 34:
			{
				GameObject gameObject4 = Item[4].Spawn(objectPool, base.transform.position);
				float x4 = UnityEngine.Random.Range(-5, 5);
				float y4 = UnityEngine.Random.Range(30, 35);
				gameObject4.GetComponent<Rigidbody2D>().AddForce(new Vector2(x4, y4));
				gameObject4.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 40:
			{
				GameObject gameObject3 = Item[5].Spawn(objectPool, base.transform.position);
				float x3 = UnityEngine.Random.Range(-5, 5);
				float y3 = UnityEngine.Random.Range(30, 35);
				gameObject3.GetComponent<Rigidbody2D>().AddForce(new Vector2(x3, y3));
				gameObject3.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 48:
			{
				GameObject gameObject2 = Item[6].Spawn(objectPool, base.transform.position);
				float x2 = UnityEngine.Random.Range(-5, 5);
				float y2 = UnityEngine.Random.Range(30, 35);
				gameObject2.GetComponent<Rigidbody2D>().AddForce(new Vector2(x2, y2));
				gameObject2.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			case 58:
			{
				GameObject gameObject = Item[7].Spawn(objectPool, base.transform.position);
				float x = UnityEngine.Random.Range(-5, 5);
				float y = UnityEngine.Random.Range(30, 35);
				gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(x, y));
				gameObject.GetComponent<Rigidbody2D>().AddTorque(4.5f);
				break;
			}
			}
			for (int i = 0; i < countCoin; i++)
			{
				GameObject gameObject9 = coin.Spawn(objectPool, base.transform.position);
				gameObject9.GetComponent<SpriteRenderer>().sprite = gameObject9.GetComponent<Item>().coin[Random.Range(0, 3)];
				float x9 = UnityEngine.Random.Range(-5, 5);
				float y9 = UnityEngine.Random.Range(30, 35);
				gameObject9.GetComponent<Rigidbody2D>().AddForce(new Vector2(x9, y9));
				gameObject9.GetComponent<Rigidbody2D>().AddTorque(4.5f);
			}
			PlaneController.Instance.AddCoin(point);
		}
		base.transform.DOKill();
		base.gameObject.Recycle();
	}

	public void Move(float speedMove)
	{
		if (typePath == TypePath.line)
		{
			Tween tween = base.transform.DOMoveY((0f - height) / 2f - 0.5f, speedMove).SetEase(Ease.Linear).OnComplete(EnemyDie);
		}
		else
		{
			if (typePath != TypePath.path)
			{
				return;
			}
			if (!isChildOfBoss)
			{
				if (genEnemy.isQueue)
				{
					GetComponentInChildren<ParticleSystem>(includeInactive: true).gameObject.SetActive(value: false);
				}
				else
				{
					GetComponentInChildren<ParticleSystem>(includeInactive: true).gameObject.SetActive(value: true);
				}
				for (int i = 0; i < genEnemy.listPath.Count; i++)
				{
					listPath.Add(genEnemy.listPath[i]);
				}
				genEnemy.ClearListPath();
			}
			Tween tween = base.transform.DOPath(listPath.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).SetLookAt(0.001f);
			BossController x = UnityEngine.Object.FindObjectOfType<BossController>();
			if (x != null)
			{
				tween.SetLoops(-1);
			}
			else if (!genEnemy.isQueue)
			{
				tween.OnComplete(EnemyDie);
			}
			else
			{
				tween.OnComplete(ToLine);
			}
		}
	}

	private void OnReachWayPoint(int i)
	{
		if (!isRotate)
		{
			base.transform.DOLocalRotate(new Vector3(0f, 0f, TinhGoc(listPath[i + 1], listPath[i]) + 90f), 0.1f);
		}
	}

	private float TinhGoc(Vector2 vec2, Vector2 vec1)
	{
		Vector2 to = vec2 - vec1;
		float num = (!(vec2.y < vec1.y)) ? 1f : (-1f);
		return Vector2.Angle(Vector2.right, to) * num;
	}

	public void ToLine()
	{
		posOfQueue = new Vector3((width - 1f) / (float)(genEnemy.data.count[genEnemy.level] * 2 / row - 1) * (float)(index % 4) + 0.5f - width / 2f, height / 2f - (float)(index / 4 + 1), 0f);
		Tween tween = base.transform.DOMove(posOfQueue, 1f).OnComplete(Fall);
		base.transform.DORotate(new Vector3(0f, 0f, -90f), 1f);
	}

	public void Fall()
	{
		StartCoroutine(Falling());
		listPath.Clear();
	}

	private IEnumerator Falling()
	{
		yield return new WaitForSeconds(2.5f);
		Vector3 path = base.transform.position;
		listPath.Add(path);
		int check = 0;
		do
		{
			if (check == 0)
			{
				path = new Vector3(path.x - 1f, path.y - 2f, path.z);
				check = 1;
			}
			else
			{
				path = new Vector3(path.x + 1f, path.y - 2f, path.z);
				check = 0;
			}
			listPath.Add(path);
		}
		while (path.y > (0f - height) / 2f - 0.5f);
		base.transform.DOPath(listPath.ToArray(), 2f, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).SetLookAt(0.001f)
			.OnComplete(EnemyDie);
	}
}
