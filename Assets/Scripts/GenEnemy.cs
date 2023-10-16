using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using System.Linq;
using com.ootii.Messages;
using Newtonsoft.Json;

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

	public SamplePath path;

	private float height;

	private float width;

	public GenEnemy[] genEnemys;

	public Game02ToolEditor.PathData pathData;

	public bool isEditPath;

	public bool isEditWave;

	private int waveCount = 0;

	private List<WaveData> _listWaves;
	private List<WaveData> _listWavesInMap = new();
	private WaveData waveData;
	private int allowCall = 1;
	private List<EnemyController> listEnemies = new();
	private int allowAtk = 1;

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

    private void Start()
    {
		StartCoroutine("WaitWaveLoaded");
	}

	IEnumerator WaitWaveLoaded()
	{
		if (WaveManager.Instance == null) yield break;
		yield return new WaitUntil(() => { return WaveManager.Instance._waves != null; });
		var waves = WaveManager.Instance._waves;
		_listWaves = waves.waveDatas;
		SetPathsInWave();
	}

	private void OnEnable()
	{
		
		Invoke("CallSetupEnemy", 1f);
		MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnNewWaveStart);
	}

    private void OnDisable()
    {
		DestroyAllChildren();
		StopAllCoroutines();
		MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnNewWaveStart);
	}

	private void OnNewWaveStart(IMessage data)
    {
		CallSetupEnemy();
    }


	public void CallSetupEnemy()
	{
		genEnemys = base.transform.root.GetComponentsInChildren<GenEnemy>();
		/*if (PlayerPrefs.GetInt("Mode") == 0)
		{
			StartCoroutine(SetupEnemy());
		}
		else
		{
			StartCoroutine(SetupEnemy2());
		}*/
		if(isEditPath)
			StartCoroutine(SetupEnemy());
        else
        {
			if (isEditWave) {
				waveData = MapManager.Instance._waveData;
			} else
            {
				if (waveCount >= _listWavesInMap.Count) waveCount = 0;
				waveData = _listWavesInMap[waveCount];
			}
			var paths = waveData.paths;

			for (var i = 0; i < paths.Count; i++)
			{
				var path = paths[i];				
				StartCoroutine(SetupEnemyPreview(path));
			}
		}
			
	}

	public WaveData SetPathsInWave()
    {
		if (MapManager.Instance == null) return null;
		var mapData = MapManager.Instance._mapData;
		var _waveIds = mapData.waveIds;
		for (int i = 0; i < _waveIds.Count; i++)
		{
			var wave = _listWaves.Find(w => w.id == _waveIds[i]);
			if (wave == null) continue;
			_listWavesInMap.Add(wave);
		}
		_listWavesInMap = _listWavesInMap.OrderBy(w => w.waveGroup).ToList();
		return _listWavesInMap[waveCount];
	}

	private IEnumerator SetupEnemy()
	{
		//yield return new WaitUntil(() => genEnemys[0].level == genEnemys[1].level);
		/*if (data.count.Count <= level)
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
		}*/
		yield return new WaitForSeconds(0.5f);
		/*if (Manager.Instance.isEndGame)
		{
			yield break;
		}*/
		int sumEnemy = 0;
		GenEnemy[] array = genEnemys;
		foreach (GenEnemy genEnemy in array)
		{
			sumEnemy += genEnemy.count;
		}
		count = 20;
		while (sumEnemy > 0)
		{
			if (count > 0)
			{
				GameObject prefab;
				/*if (data.idEnemy[level] == 0)
				{
					int num = UnityEngine.Random.Range(0, 2);
					prefab = enemy[num];
				}
				else
				{
					prefab = enemy[data.idEnemy[1]];
				}*/
				prefab = enemy[0];
				Vector3 position = base.transform.position;
				/*if (position.x < 0f)
				{
					index = (-count + data.count[1]) * 2;
				}
				else
				{
					index = (-count + data.count[1]) * 2 + 1;
				}*/
				//Debug.Log($"level {level} typePath {data.typePath[level]} path {data.path[level]}");
				switch (3)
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
					
					pathData = Game02ToolEditor.DataManagerLocal.Instance.GetCurrentPath();
					
					for (int i = 0; i < pathData.points.Count; i++)
					{
						listPath.Add(pathData.points[i].position);
					}
					if (pathData.points != null && pathData.points.Count > 0)
					{
								var enemyObj = prefab.Spawn(base.transform, pathData.points[0].position);
								var enemy = enemyObj.GetComponent<EnemyController>();
								enemy.index = 1;
								enemy.pathIndex = 1;
								enemy._pathData = pathData;
							}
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
			yield return new WaitForSeconds(0.5f);
			sumEnemy = 0;
			GenEnemy[] array2 = genEnemys;
			foreach (GenEnemy genEnemy2 in array2)
			{
				sumEnemy += genEnemy2.count;
			}
			ClearListPath();
		}
		allowAtk++;
		if (waveData != null && allowAtk > waveData.paths.Count)
		{
			allowAtk = 1;
			StartCoroutine("StartAttack");
		}
		yield return new WaitUntil(() => transform.parent.GetComponentInChildren<EnemyController>() == null);
		level++;
		if (waveCount >= _listWavesInMap.Count) waveCount = 0;
		waveCount++;
		//
		StartCoroutine(SetupEnemy());
		//CallSetupEnemy();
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

	private IEnumerator SetupEnemyPreview(PathInWave path)
	{
		yield return new WaitForSeconds(path.delayTime > 0? path.delayTime: 1f);
		int sumEnemy = 0;
		var totalEnemy = path.totalEnemy;
		//Debug.Log($"{waveData.id} path totalEnemy {path.totalEnemy} {waveCount} path.index-{path.index}");
		GenEnemy[] array = genEnemys;
		foreach (GenEnemy genEnemy in array)
		{
			sumEnemy += totalEnemy;
		}
		//count = 20;
		var enemyIndex = 0;
		while (sumEnemy > 0)
		{
			if (totalEnemy > 0)
			{
				GameObject prefab;
				
				prefab = enemy[0];

				pathData = path.pathData;
				var offset = WaveManager.Instance.GetPreviewPanelOffset();
				for (int i = 0; i < pathData.points.Count; i++)
				{
					listPath.Add(pathData.points[i].position + offset);
				}
				var spawnPoint = pathData.points[0].position;
				if (waveData != null)
				{
					if (waveData.isPre)
					{
						var des = GetPositionInFormation(path.index, enemyIndex + 1);
						var desOffset = des - (pathData.points[pathData.points.Count - 1].position + offset);
						Debug.Log($"{pathData.points[0].position}");
						spawnPoint = pathData.points[0].position + desOffset;
						Debug.Log($"{des} {desOffset} {pathData.points[0].position}");
					}
				}
				if (pathData.points != null && pathData.points.Count > 0)
				{
					var enemyObj = prefab.Spawn(base.transform, spawnPoint + offset);
					var enemy = enemyObj.GetComponent<EnemyController>();
					enemy._waveData = waveData;
					enemy.index = ++enemyIndex;
					enemy.pathIndex = path.index;
					enemy._path = path;
					enemy._pathData = path.pathData;
					listEnemies.Add(enemy);
				}
				totalEnemy--;
			}
			if (path.spawnInterval == -1) yield return null;
			yield return new WaitForSeconds(path.spawnInterval);
			sumEnemy = 0;
			GenEnemy[] array2 = genEnemys;
			foreach (GenEnemy genEnemy2 in array2)
			{
				sumEnemy += totalEnemy;
			}
			ClearListPath();
		}
		allowAtk++;
		if (allowAtk > waveData.paths.Count) {
			allowAtk = 1;
			StartCoroutine("StartAttack");
		}
		yield return new WaitUntil(() => transform.parent.GetComponentInChildren<EnemyController>() == null);
		
		allowCall++;
		if (allowCall > waveData.paths.Count) allowCall = 1;
		if (allowCall == 1)
        {
			level++;
			waveCount++;
			//CallSetupEnemy();
			ClearListPath();
			listEnemies.Clear();
			StopCoroutine("StartAttack");
			MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_END, level, 1f);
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

	public IEnumerator StartAttack()
    {
		var atkParterns = waveData.attackParterns;
		if (atkParterns.Count <= 0) yield break;
		if (listEnemies.Count <= 0) yield break;
		int num = UnityEngine.Random.Range(0, atkParterns.Count);
		var partern = atkParterns[num];
		var countdown = UnityEngine.Random.Range(partern.cdMin, partern.cdMax);
		yield return new WaitForSeconds(countdown);
		if (listEnemies.Count <= 0) yield break;
		var numAtk = UnityEngine.Random.Range(partern.numAttackMin, partern.numAttackMax);
        System.Random enemyRandom = new System.Random();
		
		for (var i = 0; i < numAtk; i++)
        {
			var rand = enemyRandom.Next(0, listEnemies.Count );
			listEnemies[rand].Attack(partern);
        }
        yield return new WaitUntil(() => {
			if (listEnemies.Count <= 0) return true;
			var count = 0f; 
			while (listEnemies.FindIndex(e => e.isAttaking == true) > -1)
            {
				/*count += Time.deltaTime;
				if (count > countdown) return true;*/
				//Debug.Log("still attacking");
				return false;
            }
			return true;
		});
		StopCoroutine("StartAttack");
        StartCoroutine("StartAttack");
    }

	public void UpdateListEnemies(EnemyController enemy)
    {
		var foundIndex = listEnemies.FindIndex(e => e.pathIndex == enemy.pathIndex && e.index == enemy.index);
		if(foundIndex > -1) listEnemies.RemoveAt(foundIndex);
    }

	const float laneWidth = 5.625f;
	private Vector3 GetPositionInFormation(int pathIndex, int index, int i = 0)
	{
		List<FormationInWave> listFormations = new();
		if (waveData != null)
		{
			listFormations = waveData.formations;
		}
		if (listFormations == null || listFormations.Count <= 0)
		{
			return new Vector3();
		}
		var formation = listFormations[i];
		FormationData data = formation.formationData;
		var enemyGrid = JsonConvert.DeserializeObject<string[,]>(formation.enemyPositions);
		var enemyPos = $"{ pathIndex }-{index}";
		var colLength = enemyGrid.GetLength(0);
		var rowLength = enemyGrid.GetLength(1);
		var listSelectedEnemies = new List<EnemyGridCell>();
		for (int x = 0; x < colLength; x++)
		{
			for (int y = 0; y < rowLength; y++)
			{
				if (!string.IsNullOrEmpty(enemyGrid[x, y]) || enemyGrid[x, y] != "0")
				{
					var cell = new EnemyGridCell(x, y, enemyGrid[x, y]);
					listSelectedEnemies.Add(cell);
				}
			}
		}
		var enemyCell = listSelectedEnemies.Find(c => c.enemyPos == enemyPos);
		if (enemyCell == null) return new Vector3(0, 0, 0);
		var cellWidth = laneWidth / colLength;
		var destination = new Vector3(-laneWidth / 2 + cellWidth * (enemyCell.col), 5 - (cellWidth * (enemyCell.row)), 0f);
		destination += new Vector3(cellWidth / 2, 0, 0);
		var offset = WaveManager.Instance.GetPreviewPanelOffset();
		destination += offset;
		return destination;
	}

	public List<EnemyController> GetListEnemies()
    {
		return listEnemies;
    }
}
