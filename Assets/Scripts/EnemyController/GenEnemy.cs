using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using System.Linq;
using com.ootii.Messages;
using Newtonsoft.Json;
using DG.Tweening;
using MEC;
using Spine.Unity;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;
using SpaceShip.Core;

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

	public EnemyGrid enemyGrid;

	private List<EnemyGrid> listEnemyGrid = new();

	private int currentGridIndex;

	public Game02ToolEditor.PathData pathData;

	public bool isEditPath;

	public bool isEditWave;

	public GenTrapEnemy genTrap;

    private int waveCount = 0;

	private List<WaveData> _listWaves;
	private List<WaveData> _listWavesInMap = new();
	private WaveData waveData;
	private int allowCall = 1;
	private List<EnemyController> listEnemies = new();
	private List<BossController> listBoss = new();
	public List<BossController> ListBossActive => listBoss;
	private List<Vector2Int> dieEnemyPositions = new();
	private int allowAtk = 1;

	private int _reinforcement = 0;

	private float minionHp;

	private int allowCallReinforcement;
	private Coroutine coroutineSetupEnemyPreview;
	private bool isTriggerNextWave;

    [HideInInspector] public List<EnemyController> alreadyShieldedEnemies = new();

    public static GenEnemy Instance
	{
		get;
		private set;
	}

	private void Awake()
	{
		Instance = this;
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
		StartCoroutine(WaitWaveLoaded());
		listEnemyGrid.Add(enemyGrid);
        if (Manager.Instance != null)
        {
			waveCount = Manager.Instance.saveData.waveId;

			// Debug.Log(MapManager.Instance._mapData.waveIds.Count + "So wave");
			// Debug.Log(waveCount + "wave");
		}
        
    }


    IEnumerator WaitWaveLoaded()
	{
		if (WaveManager.Instance == null) yield break;
		yield return new WaitUntil(() => { return WaveManager.Instance._waves != null; });
		var waves = WaveManager.Instance._waves;
		_listWaves = waves.waveDatas;
		var firstPath = SetPathsInWave();
		yield return new WaitUntil(() => firstPath != null);
		//SetUpMapData();
	}

	private void OnEnable()
	{
		//StartCoroutine(IESetupMapData());
		//var mapSetup = GameServiceManager.Instance.SetupMap();
		SetUpMapData();
		
		MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnNewWaveStart);
		MessageDispatcher.AddListener(EventsMessages.CALL_MINIONS, OnCallMinions);
	}

	IEnumerator IESetupMapData()
    {
		float x = Time.time;
		//var mapSetup = GameServiceManager.Instance.SetupMap();
		// Debug.Log(mapSetup + "map setup");
		//yield return new WaitUntil(() => mapSetup);
		//Debug.Log(mapSetup + "map setup");
		//Debug.Log(Time.time - x + "Khoang thoi gian bi cham");
		yield return null;
		Invoke(nameof(CallSetupEnemy), 1f);
	}
	public void SetUpMapData()
	{
        var mapSetup = GameServiceManager.Instance.SetupMap();
        Invoke(nameof(CallSetupEnemy), 1f);
    }

    private void OnDisable()
    {
		//DestroyAllChildren();
		DestroyAllEnemies();
		StopAllCoroutines();
		MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnNewWaveStart);
		MessageDispatcher.RemoveListener(EventsMessages.CALL_MINIONS, OnCallMinions);
	}

	private void OnNewWaveStart(IMessage data)
    {
		bool canStart = (bool)data.Data;
		if (!canStart) return;
		CallSetupEnemy();
    }

	int totalEnemy = 0;
	public void CallSetupEnemy()
	{
		GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
		UIManager.Instance?.ShowWaveCount(waveCount +1,_listWavesInMap.Count);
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
				waveData = GameServiceManager.Instance.SetupWave(waveData);
			} else
            {
				if (waveCount >= _listWavesInMap.Count) waveCount = 0;
				if (GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null) waveCount = Manager.Instance.saveData.waveId;
				waveData = _listWavesInMap[waveCount];
			}
			var paths = waveData.paths;
			foreach(var path in paths)
            {
				totalEnemy += path.totalEnemy;
            }
			// Debug.LogWarning(totalEnemy);
			_reinforcement = waveData.reinforcement;
            if (GameDatabase.Instance.ABTestEnabled)
            {
				_reinforcement = 0;
            }
			if(waveData.formations != null && waveData.formations.Count > 0)
            {
				for(var i = 0; i < waveData.formations.Count; i++)
                {
					var formation = waveData.formations[i];
					if (listEnemyGrid.Count <= i)
                    {
						var newGrid = Instantiate(enemyGrid.gameObject, transform);
						var enemyGridComponent = newGrid.GetComponent<EnemyGrid>();
						listEnemyGrid.Add(enemyGridComponent);
                    }
					SetEnemyGrid(formation, listEnemyGrid[i]);
				}
				for(int i = 0; i < listEnemyGrid.Count; i++)
                {
					if(i < waveData.formations.Count)
                    {
						listEnemyGrid[i].gameObject.SetActive(true);
                    } else
                    {
						listEnemyGrid[i].gameObject.SetActive(false);
                    }
                }
			} else
            {
				SetDefaultEnemyGrid(9, 9, enemyGrid);
            }
			
			for (var i = 0; i < paths.Count; i++)
			{
				var path = paths[i];	
				if(path.isBoss)
				{
					path.delayTime = 4.5f;
					//MessageDispatcher.SendMessage(EventsMessages.WAVE_BOSS_START, 0f);

					//UIManager.Instance.ShowWarningPanel(true);
					//VibrationManager.instance.VibrationMedium();
					StartCoroutine(IEWarningBoss(1.5f));
				}
				
				if (i == 0) //only run one time not loop
				{
					var minWaitTime = Mathf.Max(0,paths.Min(x => x.delayTime));
            
					//add extra wait for enemy fly into screen then shot ctrl start shot
					Timing.CallDelayed(minWaitTime + 1f, Segment.Update, () => 
					{
						MessageDispatcher.SendMessage(EventsMessages.WAVE_ENEMY_START);
						// Debug.Log("Wave CallSetupEnemy");
					});
				}
				
				minionHp = 0;
				if (!path.isMinions)
				{
					coroutineSetupEnemyPreview = StartCoroutine(SetupEnemyPreview(path));
				}
			}
            if (genTrap != null)
            {
				
				genTrap.gameObject.SetActive(waveData.isTrap);
                if (waveData.isTrap)
                {
					//add extra wait for enemy fly into screen then shot ctrl start shot
					Timing.CallDelayed(1f, Segment.Update, () =>
					{
						MessageDispatcher.SendMessage(EventsMessages.WAVE_ENEMY_START);
						// Debug.Log("Wave CallSetupEnemy");
					});
					genTrap.SetTrapData(waveData.listTraps, level, waveData.hpMul, waveData.dmgMul);
					level++;
                }

            }
		}
	}
	private IEnumerator IEWarningBoss(float timeDelay)
	{
		yield return new WaitForSeconds(timeDelay);
        UIManager.Instance?.ShowWarningPanel(true);
        VibrationManager.instance?.VibrationMedium();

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
		//Debug.Log();
	}

	private IEnumerator SetupEnemy()
	{
		yield return new WaitForSeconds(0.5f);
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
				
				prefab = enemy[0];
				Vector3 position = base.transform.position;
				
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
			StartCoroutine(StartAttack());
		}
		if (isTriggerNextWave)
		{
			isTriggerNextWave = false;
            yield break;
		}
		yield return new WaitUntil(() => transform.parent.GetComponentInChildren<EnemyController>() == null);
		level++;
		if (waveCount >= _listWavesInMap.Count) waveCount = 0;
		waveCount++;
		Manager.Instance.saveData.waveId = waveCount;
		//
		StartCoroutine(SetupEnemy());
		//CallSetupEnemy();
		ClearListPath();
	}

	private IEnumerator SetupEnemyPreview(PathInWave path)
	{
		isTriggerNextWave = false;
        Vector3 pointWarning = LowestPositionsSpawnEnemy(path);
		float delay = path.delayTime > 0 ? path.delayTime : 1f;
		if(pointWarning.y <= GameConst.Y_MAX_SHOW_WARNINGWAVE)
		{
			if(delay -1 > 0)
			{
                yield return new WaitForSeconds(delay -1f);
                ShowWarningWave(pointWarning);
                yield return new WaitForSeconds(1f);

            }
            else
			{
                ShowWarningWave(pointWarning);
                yield return new WaitForSeconds(delay);
            }
        }
        else
		{
            yield return new WaitForSeconds(delay);
        }
		
		int sumEnemy = 0;
		var totalEnemy = path.totalEnemy;
		GenEnemy[] array = genEnemys;
		foreach (GenEnemy genEnemy in array)
		{
			sumEnemy += totalEnemy;
		}
		var enemyIndex = 0;
		
		while (sumEnemy > 0)
		{
			if (totalEnemy > 0)
			{
				GameObject prefab;
				
				prefab = enemy[0];

				if (!string.IsNullOrEmpty(path.enemyName) && path.enemyName.Contains("&"))
                {
					var enemyPrefab = GetEnemyPrefab(path.enemyName, path.isBoss);
					if (enemyPrefab != null) prefab = enemyPrefab;
				}

				pathData = path.pathData;
				var offset = WaveManager.Instance.GetPreviewPanelOffset();
				/*for (int i = 0; i < pathData.points.Count; i++)
				{
					listPath.Add(pathData.points[i].position + offset);
				}*/
				var enemyPos = $"{ path.index }-{enemyIndex + 1}";
				var spawnPoint = path.spawnPoints[enemyPos];
				var listEnemyCells = GenEnemy.Instance.GetListEnemyCells(0);
				EnemyCell enemyCell = null;
				if(listEnemyCells.Count > 0 && listEnemyCells.ContainsKey(enemyPos)) enemyCell = listEnemyCells[enemyPos];
				
				if (waveData.isPre && enemyCell != null)
				{
					var toGridOffset = enemyCell.transform.position - pathData.points[pathData.points.Count - 1].position;
					spawnPoint = pathData.points[0].position + toGridOffset;
				}
				if (pathData.points != null && pathData.points.Count > 0)
				{
					var enemyObj = prefab.Spawn(base.transform, spawnPoint);
					if (path.isBoss)
					{
						var boss = enemyObj.GetComponent<BossController>();
						boss.UpdateBossData(path.enemyName);
					}
					if (enemyCell != null && enemyCell.enemyColor != EnemyColor.none && !path.isMinions)
					{
						SetEnemyColor(enemyObj, enemyCell.enemyColor);
					}
					var enemy = enemyObj.GetComponent<EnemyController>();
					enemy.isBoss = path.isBoss;
					enemy._waveData = waveData;
					enemy.index = ++enemyIndex;
					enemy.pathIndex = path.index;
					enemy._path = path;
					enemy._pathData = path.pathData;
					enemy.EnemyData = path.enemy;
					var hpMul = waveData.hpMul;
					if (GameDatabase.Instance.ABTestEnabled && !enemy.isBoss)
                    {
						hpMul = waveData.hpMul * GameDatabase.Instance.ABTestHpMul;
					}
					enemy.UpdateHP(hpMul);
					float rdDmgChance = UnityEngine.Random.Range(0f, 1f); 
					if(rdDmgChance<= waveData.reduceDmgMul)
                    {
						enemy.UpdateReduceDamage(0.8f);
					}
					else
                    {
						enemy.UpdateReduceDamage(0f);
					}
					//enemy.UpdateReduceDamage(waveData.reduceDmgMul);
					enemy.UpdateDamage();
					listEnemies.Add(enemy);
					if (minionHp > 0) enemy.SetHPMax(minionHp);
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
			StartCoroutine(StartAttack());
		}

        if (!path.pathData.isLoop)
        {
			StartCoroutine(IdleSlowMoving());
        }

		if (_reinforcement > 0)
		{
			StopCoroutine(StartCallReinforcement(path.index));
			StartCoroutine(StartCallReinforcement(path.index));
		}
		if (path.isMinions) yield break;
        yield return new WaitUntil(() => {
            return listEnemies.Count <= 0 && _reinforcement <= 0;
        });
       

        allowCall++;
		if (allowCall > waveData.paths.Count || path.isBoss) allowCall = 1;
		if (allowCall == 1)
        {
	        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveEnd); //wave end should raise when level has not changed yet
			level++;
			UpdateWaveCount();
			//CallSetupEnemy();
			ClearListPath();
			listEnemies.Clear();
			dieEnemyPositions.Clear();
			StopCoroutine(StartAttack());
			StopCoroutine(StartCallReinforcement(path.index));
			StopCoroutine(IdleSlowMoving());
			MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, true, 0f);
	        
            MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_END, level, 1f);
		}
	}
	public void NextWave()
	{
		//isTriggerNextWave = true;

       // StopCoroutine(coroutineSetupEnemyPreview);

		_reinforcement = 0;
		DestroyAllEnemy();
		if (waveData.isTrap && genTrap != null)
		{
			genTrap.NextTrapWave();
        }
		/*MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, true, 0f);

		MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_END, level, 1f);*/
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

	public void DestroyAllEnemies()
    {
        foreach (EnemyController enemy in listEnemies)
        {
            try
            {
				Destroy(enemy.gameObject);
			}
            catch(Exception ex)
            {
				Debug.Log(ex.Message);
            }
        }
		listEnemies.Clear();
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
		
		if (listEnemies.Count <= 0) yield break;
		var numAtk = UnityEngine.Random.Range(partern.numAttackMin, partern.numAttackMax);
        
        /*yield return new WaitUntil(() => {  // Check to make sure there is no enemy is attacking
			if (listEnemies.Count <= 0) return true;
			while (listEnemies.FindIndex(e => e.isAttaking == true) > -1)
            {
				return false;
            }
			return true;
		});*/
		System.Random enemyRandom = new System.Random();
		var listEnemyAttack = new List<EnemyController>();

		for (var i = 0; i < listEnemies.Count; i++)
		{
			var rand = enemyRandom.Next(0, listEnemies.Count);
			if (listEnemies.Count > 0)
			{
				var enemy = listEnemies[rand];
				if (enemy.checkCurState == EnemyStates.Atk || enemy.checkCurState == EnemyStates.Frozen) continue;
				if (enemy._path.enemyType != EnemyType.Swarm) continue;
				listEnemyAttack.Add(enemy);
				if(listEnemyAttack.Count>=numAtk)
                {
					break;
                }
			}
		}
		foreach(var enemy in listEnemyAttack)
        {
			// Debug.LogError("attack in" + Time.timeSinceLevelLoad);
			enemy.Attack(partern);
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.4f, 0.6f));
		}
		yield return new WaitForSeconds(countdown);
		StopCoroutine(StartAttack());
        StartCoroutine(StartAttack());
    }

	public IEnumerator IdleSlowMoving()
    {
		enemyGrid.ResetPosition();
		yield return new WaitUntil(() =>
		{
			if (listEnemies.Count <= 0) return true;
			while (listEnemies.FindIndex(e => e.checkCurState != EnemyStates.Idle) > -1)
			{
				return false;
			}
			return true;
		});
		
		if(waveData.moveHorizontal) enemyGrid.IdleSlowMoving();
	}
	bool emergencyReinforcement = false;
	public void UpdateListEnemies(EnemyController enemy)
    {
		var foundIndex = listEnemies.FindIndex(e => e.pathIndex == enemy.pathIndex && e.index == enemy.index);

		if (foundIndex > -1)
		{
			Vector2Int diePosition = new Vector2Int(listEnemies[foundIndex].pathIndex, listEnemies[foundIndex].index);
			dieEnemyPositions.Add(diePosition);
			listEnemies.RemoveAt(foundIndex);
			if((float)listEnemies.Count/ (float)totalEnemy<0.3f&&emergencyReinforcement==false)
            {
				// Debug.LogWarning("Enemergency enemy left is" + listEnemies.Count + "/" + totalEnemy + " = " + listEnemies.Count / totalEnemy);
				emergencyReinforcement = true;
            }
		}
    }

	public List<EnemyController> GetListEnemies()
    {
		return listEnemies;
    }

	private IEnumerator StartCallReinforcement(int pIndex)
	{
		if (GameDatabase.Instance.ABTestEnabled)
		{
			_reinforcement = 0;
			yield break;
		}
		allowCallReinforcement = pIndex;
		//Debug.Log("StartCallReinforcement");
		//yield return new WaitForSeconds(waveData.reinfocementTime + waveData.paths[0].returnTime + waveData.paths[0].delayTime);
		while (_reinforcement > 0 && allowCallReinforcement == pIndex)
		{
			//Debug.Log($"callReinforcement {pIndex}");
			yield return new WaitForSeconds(0.5f);
			if (_reinforcement <= 0 || allowCallReinforcement != pIndex) yield break;
			var paths = waveData.paths;
			var grid = listEnemyGrid[currentGridIndex];
			var emptyCols = grid.GetEmptyCols();
			if (emptyCols.Count <= 0) continue;

			
			for(float time =0f; time<waveData.reinfocementTime;time+=0.1f)
            {
				yield return new WaitForSeconds(0.1f);
				if(emergencyReinforcement==true)
                {
					float rdWait = UnityEngine.Random.Range(2f, 3f);
					yield return new WaitForSeconds(rdWait);
					emergencyReinforcement = false;
					break;
                }
			}
			
			//yield return new WaitForSeconds(waveData.reinfocementTime);
			emptyCols = grid.GetEmptyCols();
			foreach (KeyValuePair<int, Dictionary<string, EnemyCell>> cols in emptyCols)
            {
				var i = 0;
				foreach (KeyValuePair<string, EnemyCell> emptyPos in cols.Value)
				{
					var keyArr = emptyPos.Key.Split("-");
					var pathIndex = int.Parse(keyArr[0]);
					var enemyIndex = int.Parse(keyArr[1]);
					var path = paths.Find(p => p.index == pathIndex);
					if (path.enemyType != EnemyType.Swarm)
					{
						//StopCoroutine(StartCallReinforcement());
						//StartCoroutine(StartCallReinforcement());
						continue;
					}
					GameObject prefab;

					prefab = enemy[0];
					if (!string.IsNullOrEmpty(path.enemyName) && path.enemyName.Contains("&"))
					{
						var enemyPrefab = GetEnemyPrefab(path.enemyName, path.isBoss);
						if (enemyPrefab != null) prefab = enemyPrefab;
					}
					pathData = path.pathData;
					var offset = WaveManager.Instance.GetPreviewPanelOffset();
					/*for (int j = 0; j < pathData.points.Count; j++)
					{
						listPath.Add(pathData.points[j].position + offset);
					}*/
					var enemyPos = $"{ path.index }-{enemyIndex}";
					MessageDispatcher.SendMessage(this, EventsMessages.ON_CALL_REINFORCEMENT, enemyPos, 0f);
					var spawnPoint = GetReinforcementSpawnPoint(emptyPos.Value, i);
					var enemyCell = emptyPos.Value;

					if (pathData.points != null && pathData.points.Count > 0)
					{
						var enemyObj = prefab.Spawn(base.transform, spawnPoint + offset);
						if (enemyCell != null && enemyCell.enemyColor != EnemyColor.none)
						{
							SetEnemyColor(enemyObj, enemyCell.enemyColor);
						}
						var enemy = enemyObj.GetComponent<EnemyController>();
						enemy._waveData = waveData;
						enemy.index = enemyIndex;
						enemy.pathIndex = pathIndex;
						enemy._path = path;
						enemy._pathData = path.pathData;
						enemy.UpdateHP(waveData.hpMul);
						enemy.UpdateReduceDamage(0.9f);
						enemy.isReinforcement = true;
						enemy.EnemyData = path.enemy;
						if (enemy.TryGetComponent(out EnemyEliteApplyConfig eliteConfig))
						{
							eliteConfig.UpdateData(path.enemyName);
						}
						listEnemies.Add(enemy);
					}

					i++;
					_reinforcement -= 1;
					if (_reinforcement <= 0) yield break;
					yield return 0;
					//if (i == _reinforcement) break;
				}
				yield return 0;
			}
			yield return 0;
			//_reinforcement -= emptyCols.Count;
			//if (_reinforcement <= 0) yield break;
		}
	}

	public bool CheckIsAtking()
    {
		if (listEnemies.Count <= 0) return true;
		while (listEnemies.FindIndex(e => e.isAttaking == true) > -1)
		{
			return false;
		}
		return true;
	}

	public float GetDmgMul()
    {
		return waveData.dmgMul;
	}

	public void SetEnemyGrid(FormationInWave formation, EnemyGrid grid)
    {
		grid.ResetPosition();
		grid.UpdateGrid(formation.colLength, formation.rowLength);
		for (var enemyIndex = 0; enemyIndex < formation.enemyGridCells.Count; enemyIndex++)
		{
			var enemyCellData = formation.enemyGridCells[enemyIndex];
			grid.SetupCell(enemyCellData);
		}
		grid.UpdateListFormation();
		grid.UpdateEnemyCells(formation.enemyGridCells);
	}

	public void SetDefaultEnemyGrid(int col, int row, EnemyGrid grid)
	{
		grid.ResetPosition();
		grid.UpdateGrid(col, row);
	}

	public Dictionary<string,EnemyCell> GetListEnemyCells(int index)
    {
		currentGridIndex = index;
		return listEnemyGrid[index].enemyCells;
    }

	public Vector3 GetGridCenterPoint()
    {
		return listEnemyGrid[currentGridIndex].GetGridCenterPoint();
	}

	public GameObject GetEnemyPrefab(string enemyName, bool isBossWave)
    {
		
		var enemyNameArr = enemyName.Split("&");
		var enemyNameStr = enemyNameArr[0];
        if (isBossWave)
        {
			var settings = GameServiceManager.Instance.bossSettings;
			var bossData = settings.listBosses.Find(b => b.name == enemyNameStr);
			return bossData != null ? bossData.prefab:null;
		} else
        {
			var settings = GameServiceManager.Instance.s_ListEnemies;
			var enemyData = settings.enemies.Find(b => b.name == enemyNameStr);
			return enemyData != null?enemyData.prefab: null;
		}
    }

	public void OnCallMinions(IMessage msg)
    {
		minionHp = (float)msg.Data;
		var paths = waveData.paths;
		DestroyAllMinions();
		for (var i = 0; i < paths.Count; i++)
		{
			var path = paths[i];
			if (!path.isMinions) continue;
            coroutineSetupEnemyPreview = StartCoroutine(SetupEnemyPreview(path));
        }
        StopCoroutine(StartAttack());
		StartCoroutine(MinionAttack());
	}

	private Vector3 GetReinforcementSpawnPoint(EnemyCell cell, int index)
    {
		var posX = Camera.main.orthographicSize / 2 + 1f;
		var posY = Camera.main.orthographicSize - index * enemyGrid.cellHeight;
		if (cell.col < Mathf.Floor(enemyGrid.maxCol / 2))
        {
			posX *= -1; 
		} else if (cell.col == Mathf.Floor(enemyGrid.maxCol / 2))
        {
			posX = 0;
			posY = Camera.main.orthographicSize*2 - (index * enemyGrid.cellHeight);
		}
		return new Vector3(posX, posY, 0);
    }

	public void DestroyAllMinions()
    {
		for (var i = listEnemies.Count - 1; i >= 0; i--)
		{
			var enemy = listEnemies[i];
			if (!enemy.isBoss)
			{
				enemy.healthManager.configuration.SetHealth(0);
				enemy.EnemyDie(enemy.healthManager);
			}
		}
	}
	public void DestroyAllEnemy()
	{
        for (var i = listEnemies.Count - 1; i >= 0; i--)
        {
            var enemy = listEnemies[i];
            enemy.healthManager.configuration.SetHealth(0);
            enemy.EnemyDie(enemy.healthManager);
        }
		listEnemies.Clear();
    }	
	private IEnumerator MinionAttack() {
		while (listEnemies.Count > 0)
		{
			var countdown = 1f;
			yield return new WaitForSeconds(countdown);
			if (listEnemies.Count <= 0) yield break;

			yield return new WaitUntil(() =>
			{
				if (listEnemies.Count <= 0) return true;
				while (listEnemies.FindIndex(e => e.isAttaking == true) > -1)
				{
					return false;
				}
				return true;
			});
			System.Random enemyRandom = new System.Random();

			
			if (listEnemies.Count > 0)
			{
				var rand = enemyRandom.Next(0, listEnemies.Count - 1);
				var enemy = listEnemies[rand];
				if (enemy.isBoss)
				{
					StopCoroutine(MinionAttack());
					StartCoroutine(MinionAttack());
					yield break;
				}
				else
				{
					enemy.MinionAttack();
				}
			}
			yield return 0;
		}
	}

	private void SetEnemyColor(GameObject enemyObj, EnemyColor enemyColor)
    {
		var enemySkeleton = enemyObj.GetComponentInChildren<SkeletonMecanim>();

		if (enemySkeleton != null)
		{
			switch (enemyColor)
			{
				case EnemyColor.red:
					enemySkeleton.Skeleton.SetSkin("RED");
					break;
				case EnemyColor.green:
					enemySkeleton.Skeleton.SetSkin("GREEN");
					break;
				case EnemyColor.blue:
					enemySkeleton.Skeleton.SetSkin("BLUE");
					break;
				case EnemyColor.yellow:
					enemySkeleton.Skeleton.SetSkin("YELLOW");
					break;
				case EnemyColor.purple:
					enemySkeleton.Skeleton.SetSkin("PURPLE");
					break;
			}
		}
	}

	public Vector3 GetGridCellPosition(int col, int row)
    {
		return listEnemyGrid[currentGridIndex].GetGridCellPosition(col, row);

	}

	public void UpdateWaveCount()
    {
		waveCount++;
		Manager.Instance.saveData.waveId = waveCount;
	}

	public float GetHPMul()
    {
		return waveData.hpMul;
    }

	public float GetAtkMul()
    {
		return waveData.dmgMul;
    }

	public float GetDmgReduceMul()
    {
		return waveData.reduceDmgMul;
	}
	private Vector3 LowestPositionsSpawnEnemy(PathInWave path)
	{
		if (path.spawnPoints == null) return Vector3.zero;
        Vector3 point = path.spawnPoints.ElementAt(0).Value;
        for (int i = 0; i < path.spawnPoints.Count; i++)
        {
            if (path.spawnPoints.ElementAt(i).Value.y < point.y)
            {
                point = path.spawnPoints.ElementAt(i).Value;
            }
        }
		return point;
    }	
    private void ShowWarningWave(Vector3 point)
	{
		if (VfxManager.instance == null) return;
		if (point.y <= GameConst.Y_MAX_SHOW_WARNINGWAVE)
		{
			if (point.x < -2f)
			{
				VfxManager.instance.SpawnWarningWaveLeft(point);

			}
			else if (point.x > 2f)
			{
				VfxManager.instance.SpawnWarningWaveRight(point);
			}
		}
	}
    public void RegisterBossController(BossController bossController)
	{
		listBoss.Add(bossController);
	}

	public void UnRegisterBossController(BossController bossController)
	{
		listBoss.Remove(bossController);
	}

	public List<EnemyController> RandomEnemiesNotShielder(int number)
	{
		List<EnemyController> listNotShielder = listEnemies.Where(enemy => enemy.isShielder == false && !alreadyShieldedEnemies.Contains(enemy)).ToList();
		if(listNotShielder.Count <= number) return listNotShielder;

		List<EnemyController> result = new();
		while(result.Count < number)
		{
			int r  = UnityEngine.Random.Range(0, listNotShielder.Count);
			if (!result.Contains(listNotShielder[r]))
			{
				result.Add(listNotShielder[r]);
			}	
		}	
		return result;
	}
    public void AddShieldedEnemies(List<EnemyController> shieldedEnemies)
    {
        alreadyShieldedEnemies.AddRange(shieldedEnemies);
    }

    public void RemoveShieldedEnemy(EnemyController enemy)
    {
		if(alreadyShieldedEnemies.Contains(enemy))
		{
            alreadyShieldedEnemies.Remove(enemy);
        }
    }

    public void AddToListEnemy(EnemyController controller)
    {
		listEnemies.Add(controller);
    }

	public void RemoveFromListEnemies(EnemyController enemy)
	{
		if (enemy == null) return;
		var foundIndex = listEnemies.FindIndex(e => e.GetInstanceID() == enemy.GetInstanceID());

		if (foundIndex > -1)
		{
			Vector2Int diePosition = new Vector2Int(listEnemies[foundIndex].pathIndex, listEnemies[foundIndex].index);
			dieEnemyPositions.Add(diePosition);
			listEnemies.RemoveAt(foundIndex);
		}
	}

	public int GetEnemiesCountInWave(int waveId)
    {
		var count = 0;
		var waveData = _listWavesInMap.Find(w => w.id == waveId);
		if(waveData != null)
        {
			if (waveData.isTrap)
            {
				count = waveData.listTraps[0].numberOfTraps;
			} else
            {
				foreach(PathInWave path in waveData.paths)
                {
					count += path.totalEnemy;
                }
            }
        }
		return count;
	}

	public Transform GetBossTransform()
    {
		Transform bossTransform = null;
		var boss = listEnemies.FirstOrDefault(e => e.isBoss);
		if(boss != null)
        {
			bossTransform = boss.transform;
        }
		return bossTransform;
    }
}
