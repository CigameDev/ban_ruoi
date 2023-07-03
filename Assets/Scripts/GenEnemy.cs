using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenEnemy : MonoBehaviour
{
	public DataEnemy data;

	public GameObject[] enemy;

	public GameObject[] enemyFreestyle;

	public int level;

	public List<Vector3> listPath = new List<Vector3>();

	public float speedMove;

	public int index;

	public bool isQueue;

	public int count;

	public Path path;

	private float height;

	private float width;

	public GenEnemy[] genEnemys;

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
	}

	private void OnEnable()
	{
		Invoke("CallSetupEnemy", 1f);
	}

	public void CallSetupEnemy()
	{
		genEnemys = base.transform.root.GetComponentsInChildren<GenEnemy>();
		if (PlayerPrefs.GetInt("Mode") == 0)
		{
			StartCoroutine(SetupEnemy());
		}
		else
		{
			StartCoroutine(SetupEnemy2());
		}
	}

	private IEnumerator SetupEnemy()
	{
		yield return new WaitUntil(() => genEnemys[0].level == genEnemys[1].level);
		if (data.count.Count <= level)
		{
			Manager.Instance.isEndGame = true;
			UIManager.Instance.OnWinGame();
		}
		else
		{
			count = data.count[level];
			speedMove = data.speedMove[level];
			isQueue = data.isQueue[level];
			UIManager.Instance.OnCompleteLevel();
		}
		yield return new WaitForSeconds(0.5f);
		if (Manager.Instance.isEndGame)
		{
			yield break;
		}
		int sumEnemy = 0;
		GenEnemy[] array = genEnemys;
		foreach (GenEnemy genEnemy in array)
		{
			sumEnemy += genEnemy.count;
		}
		while (sumEnemy > 0)
		{
			if (count > 0)
			{
				GameObject prefab;
				if (data.idEnemy[level] == 0)
				{
					int num = UnityEngine.Random.Range(0, 2);
					prefab = enemy[num];
				}
				else
				{
					prefab = enemy[data.idEnemy[level]];
				}
				Vector3 position = base.transform.position;
				if (position.x < 0f)
				{
					index = (-count + data.count[level]) * 2;
				}
				else
				{
					index = (-count + data.count[level]) * 2 + 1;
				}
				switch (data.typePath[level])
				{
				case 0:
				{
					float x = UnityEngine.Random.Range((0f - width) / 2f + 0.5f, width / 2f - 0.5f);
					if (data.path[level] < 0)
					{
						prefab.Spawn(base.transform, new Vector3(x, height / 2f + 0.5f, 0f));
					}
					else
					{
						for (int num7 = 0; num7 < path.listPath[data.path[level]].Length; num7++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][num7].x, path.listPath[data.path[level]][num7].y, 0f));
						}
						prefab.Spawn(base.transform, base.transform.position);
					}
					count--;
					break;
				}
				case 1:
				{
					Vector3 position2 = base.transform.position;
					if (position2.x > 0f)
					{
						for (int k = 0; k < path.listPath[data.path[level]].Length; k++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][k].x, path.listPath[data.path[level]][k].y - 0.2f * (float)(data.count[level] - count), 0f));
						}
					}
					else
					{
						for (int l = 0; l < path.listPath[data.path[level]].Length; l++)
						{
							listPath.Add(new Vector3(0f - path.listPath[data.path[level]][l].x, path.listPath[data.path[level]][l].y - 0.2f * (float)(data.count[level] - count), 0f));
						}
					}
					prefab.Spawn(base.transform, base.transform.position);
					count--;
					break;
				}
				case 2:
				{
					Vector3 position3 = base.transform.position;
					if (position3.x > 0f)
					{
						for (int m = 0; m < path.listPath[data.path[level]].Length; m++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][m].x, path.listPath[data.path[level]][m].y, 0f));
						}
					}
					else
					{
						for (int n = 0; n < path.listPath[data.path[level]].Length; n++)
						{
							listPath.Add(new Vector3(0f - path.listPath[data.path[level]][n].x, path.listPath[data.path[level]][n].y, 0f));
						}
					}
					prefab.Spawn(base.transform, base.transform.position);
					count--;
					break;
				}
				case 3:
				{
					Vector3 position5 = base.transform.position;
					if (position5.x > 0f)
					{
						for (int num5 = 0; num5 < path.listPath[data.path[level]].Length; num5++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][num5].x, path.listPath[data.path[level]][num5].y, 0f));
						}
					}
					else
					{
						for (int num6 = 0; num6 < path.listPath[data.path[level]].Length; num6++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][num6].x, 0f - path.listPath[data.path[level]][num6].y, 0f));
						}
					}
					prefab.Spawn(base.transform, base.transform.position);
					count--;
					break;
				}
				case 4:
				{
					Vector3 position4 = base.transform.position;
					if (position4.x > 0f)
					{
						for (int num3 = 0; num3 < path.listPath[data.path[level]].Length; num3++)
						{
							listPath.Add(new Vector3(path.listPath[data.path[level]][num3].x, path.listPath[data.path[level]][num3].y, 0f));
						}
					}
					else
					{
						for (int num4 = 0; num4 < path.listPath[data.path[level]].Length; num4++)
						{
							listPath.Add(new Vector3(0f - path.listPath[data.path[level]][num4].x, 0f - path.listPath[data.path[level]][num4].y, 0f));
						}
					}
					prefab.Spawn(base.transform, base.transform.position);
					count--;
					break;
				}
				case 5:
				{
					float num2 = (width / 2f - path.listPath[data.path[level]][0].x) / (float)data.count[level];
					for (int j = 0; j < path.listPath[data.path[level]].Length; j++)
					{
						listPath.Add(new Vector3(path.listPath[data.path[level]][j].x + num2 * (float)(data.count[level] - count), path.listPath[data.path[level]][j].y, 0f));
					}
					prefab.Spawn(base.transform, base.transform.position);
					count--;
					break;
				}
				}
			}
			yield return new WaitForSeconds(data.timeDelay[level]);
			sumEnemy = 0;
			GenEnemy[] array2 = genEnemys;
			foreach (GenEnemy genEnemy2 in array2)
			{
				sumEnemy += genEnemy2.count;
			}
			ClearListPath();
		}
		yield return new WaitUntil(() => transform.parent.GetComponentInChildren<EnemyController>() == null);
		level++;
		StartCoroutine(SetupEnemy());
		ClearListPath();
	}

	private IEnumerator SetupEnemy2()
	{
		Vector3 position = base.transform.position;
		if (position.x > 0f)
		{
			yield return new WaitForSeconds(2f);
		}
		float startTime = Time.time;
		while (true)
		{
			int random = UnityEngine.Random.Range(0, 4);
			GameObject enemyObj = enemyFreestyle[random];
			Vector3 position2 = base.transform.position;
			float randomX = (!(position2.x > 0f)) ? UnityEngine.Random.Range(0f, width / 2f - 0.5f) : UnityEngine.Random.Range((0f - width) / 2f + 0.5f, 0f);
			float deltaTime = (Time.time - startTime) / 200f;
			if (deltaTime > 1.5f)
			{
				speedMove = 1.5f;
			}
			else
			{
				speedMove = 3f - deltaTime;
			}
			enemyObj.Spawn(base.transform, new Vector3(randomX, height / 2f + (float)UnityEngine.Random.Range(1, 4), 0f));
			if (deltaTime > 0.5f)
			{
				yield return new WaitForSeconds(2f);
			}
			else
			{
				yield return new WaitForSeconds(2f);
			}
		}
	}

	public void ClearListPath()
	{
		listPath.Clear();
	}

	public void DestroyAllChildren()
	{
		StopAllCoroutines();
		IEnumerator enumerator = base.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Transform transform = (Transform)enumerator.Current;
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = (enumerator as IDisposable)) != null)
			{
				disposable.Dispose();
			}
		}
		ClearListPath();
	}
}
