using com.ootii.Messages;
using DG.Tweening;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : BaseEnemy
{
	public Sprite[] spriteEnemy;

	public int point;

	public float speedMove;

	public bool canMove;

	public TypePath typePath = TypePath.path;

	public bool isBoss;

	public bool isChildOfBoss;

	public bool isRotate;

	public float speedRotate;

	public int pathIndex;

	public int index;

	public int countCoin;

	public GameObject coin;

	public GameObject explosion;

	public GameObject explosionBulletPlayer;

	public GameObject shooter;

	public List<Vector3> listPath = new List<Vector3>();

	public List<GameObject> Item;

	public PathInWave _path = null;

	public PathData _pathData;

	public WaveData _waveData;

	public bool inFormation;

	private GenEnemy genEnemy;

	private Transform objectPool;

	private float height;

	private float width;

	private int row = 4;

	private Vector3 posOfQueue;

	public bool isAttaking = false;

	private Tween doPathTween;

	const float laneWidth = 5.625f;

	private int _curFormation;

	private List<Vector3> listPathLoop;
	private List<PointData> listPointsLoop;

	private List<WeaponEffect> listOppositeEffect;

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

    protected override void Start()
    {
        base.Start();
    }

    private void OnEnable()
	{
		listPath.Clear();
		if (!isChildOfBoss)
		{
			genEnemy = base.transform.GetComponentInParent<GenEnemy>();
			//if (genEnemy.data.path[genEnemy.level] != -1)
			//{
			//Debug.Log($"{genEnemy.level} sprite {genEnemy.data.typePath[genEnemy.level]} spriteEnemy Length {spriteEnemy.Length}");
			if (spriteEnemy.Length > 0) base.transform.GetChild(0).GetComponentInChildren<SpriteRenderer>().sprite = spriteEnemy[0];
			//}
			_Hp = maxHp*_waveData.hpMul;
			/*_Hp = maxHp + (float)(genEnemy.level / 10) * (maxHp / 3f);
			if (genEnemy.isQueue)
			{
				index = genEnemy.index;
			}
			if (GetComponent<UbhShotCtrl>() != null)
			{
				GetComponent<UbhShotCtrl>().StartShotRoutine();
			}*/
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
			StartCoroutine("Move");
		}
	}

	public void MoveStart(float speed) {
		StartCoroutine("Move");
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
			if(c.GetComponent<MissileEffect>() != null)
			{
				TakeEffect(c.GetComponent<MissileEffect>().weaponEffect);
			}
		} else if (c.tag.Equals("Blast"))
        {
			TakeEffect(c.GetComponent<BlastEffect>().weaponEffect);
        }
		else if (c.tag.Equals("Orbit"))
		{
			TakeEffect(c.GetComponent<BaseWeaponEffect>().weaponEffect);
		}
		else if (c.tag.Equals("Missile"))
		{
			//TakeEffect(c.GetComponent<MissileEffect>().weaponEffect);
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
			if (dmgMultiplier > 0) power += power * dmgMultiplier;
			_Hp -= power;
			if (_Hp <= 0f)
			{
				EnemyDie();
			}
		}
	}

	public void TakeEffect(WeaponEffect effect)
    {

        switch (effect)
        {
			case WeaponEffect.Slow:

				break;
			case WeaponEffect.Frozen:
				TakeFrozenEffect();
				break;
			case WeaponEffect.Corrosive:
				TakeCorrosiveEffect();
				break;
			case WeaponEffect.Shock:
				TakeElectricEffect();
				break;
			case WeaponEffect.Radiant:
				TakeRadiantEffect();
				break;
			case WeaponEffect.Burn:
				break;
        }
    }

	public void EnemyDie()
	{
		isAttaking = false;
		genEnemy.UpdateListEnemies(this);
		base.transform.DOKill();
		base.gameObject.Recycle();
		if (_Hp <= 0f)
		{
			explosion.Spawn(objectPool, base.transform.position);
		}
		MessageDispatcher.SendMessage(this, EventsMessages.ON_ENEMY_DIE, transform, 0f);
		ResetAllEffect();
		_spriteRenderer.color = Color.white;
		return;
		countCoin = -1;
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
		isAttaking = false;
		genEnemy.UpdateListEnemies(this);
		base.transform.DOKill();
		base.gameObject.Recycle();
	}

	public IEnumerator Move()
	{
		yield return new WaitUntil(() => pathIndex > 0);
		/*if (typePath == TypePath.line)
		{
			Tween tween = base.transform.DOMoveY((0f - height) / 2f - 0.5f, speedMove).SetEase(Ease.Linear).OnComplete(EnemyDie);
		}
		else
		{*/
		/*if (typePath != TypePath.path)
		{
			return;
		}*/
		//var _path = Game02ToolEditor.DataManagerLocal.Instance.GetCurrentPath();
		if (!isChildOfBoss)
		{
			/*if (genEnemy.isQueue)
			{
				GetComponentInChildren<ParticleSystem>(includeInactive: true).gameObject.SetActive(value: false);
			}
			else
			{
				GetComponentInChildren<ParticleSystem>(includeInactive: true).gameObject.SetActive(value: true);
			}*/
			var offset = new Vector3(0,0,0);
				if(WaveManager.Instance != null) offset = WaveManager.Instance.GetPreviewPanelOffset();
				for (int i = 0; i < _pathData.points.Count; i++)
				{
					listPath.Add(_pathData.points[i].position + offset);
				}
			
			
			genEnemy.ClearListPath();
		}

		speedMove = 0f;
		Tween tween;
		if (_waveData != null)
		{
			if (_waveData.isPre)
			{
				var des = GetPositionInFormation();
				var desOffset = des - listPath[listPath.Count - 1];
				for (int i = 0; i < listPath.Count; i++)
				{
					listPath[i] = listPath[i] + desOffset;
				}
			}
		}
		if (_pathData.totalTime > 0)
        {
			speedMove = _pathData.totalTime;
			if (speedMultiplier > 0) speedMove *= (1 / speedMultiplier);
			tween = base.transform.DOPath(listPath.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear);
		} else
        {
			for (int i = 0; i < _pathData.points.Count; i++)
			{
				speedMove += _pathData.points[i].speed;
			}

			if (speedMultiplier > 0) speedMove *= (1 / speedMultiplier);
			tween = base.transform.DOPath(listPath.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).OnWaypointChange(TweenChangeSpeed);
			
		}
		doPathTween = tween;
		//BossController x = UnityEngine.Object.FindObjectOfType<BossController>();

		if (_pathData != null && !_pathData.isLoop)
		{
			AfterPath();

		}
		else
		{
			tween.OnComplete(DoLoopPath);
		}
		/*if (_path.isLoop)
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
		}*/
		//}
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

	private void TweenChangeSpeed(int index)
	{
        if (_pathData == null) return;
		if (index >= _pathData.points.Count) return;
        var point = _pathData.points[index];
        float nextPointDistance = CalculateDistance(point.segments);
        float pathDistance = 0f;
        var pathDuration = 0f;
        for (int i = 0; i < _pathData.points.Count; i++)
        {
            pathDistance += CalculateDistance(_pathData.points[i].segments);
            pathDuration += _pathData.points[i].speed;
        }
        var pathVelocity = pathDistance / pathDuration;
        var velocity = nextPointDistance / (point.speed);
        var speed = velocity / pathVelocity;
        //Debug.Log($"change speed {speed} {index}");
        if(speed > 0) DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, speed, 0);
        if (!isRotate)
        {
            if(index < listPath.Count - 2) base.transform.DOLocalRotate(new Vector3(0f, 0f, TinhGoc(listPath[index + 1], listPath[index]) + 90f), 0.1f);
        }
    }

	private void DoLoopPath()
	{
        listPathLoop = new List<Vector3>();
		listPointsLoop = new List<PointData>();
		//Debug.Log($"_pathData.points.Count {_pathData.points.Count}");
        listPathLoop.Add(listPath[listPath.Count - 1]);
		listPointsLoop.Add(_pathData.points[_pathData.points.Count - 1]);
		var offset = new Vector3(0, 0, 0);
        if(WaveManager.Instance != null) offset = WaveManager.Instance.GetPreviewPanelOffset();
        for (var i = _pathData.loopStartIndex - 1; i < listPath.Count; i++)
        {
            listPathLoop.Add(listPath[i]);
			listPointsLoop.Add(_pathData.points[i]);
		}
		//Debug.Log($"loop speed {_pathData.loopSpeed} timeScale {doPathTween.timeScale}");
		transform.position = listPath[listPath.Count - 1];
		DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 1f, 0);
		speedMove = _pathData.loopSpeed;
		for (int i = 0; i < listPointsLoop.Count; i++)
		{
			speedMove += listPointsLoop[i].speed;
		}
		if(_pathData.totalLoopTime > 0)
        {
			Tween tween = base.transform.DOPath(listPathLoop.ToArray(), _pathData.totalLoopTime, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).SetLookAt(0.001f).SetLoops(-1);
		}
        else
        {
			Tween tween = base.transform.DOPath(listPathLoop.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).SetLookAt(0.001f);
			doPathTween = tween;
			doPathTween.OnWaypointChange(TweenChangeSpeedLoop);
			tween.OnComplete(DoLoopPath);
		}
	}

	private void TweenChangeSpeedLoop(int index)
    {
		if (listPointsLoop == null) return;
		if (index >= listPointsLoop.Count) return;
		var point = listPointsLoop[index];
		float nextPointDistance = CalculateDistance(point.segments);
		float pathDistance = 0f;
		var pathDuration = 0f;
		for (int i = 0; i < listPointsLoop.Count; i++)
		{
			pathDistance += CalculateDistance(listPointsLoop[i].segments);
			pathDuration += listPointsLoop[i].speed;
		}
		var pathVelocity = pathDistance / pathDuration;
		var velocity = nextPointDistance / (point.speed);
		var speed = velocity / pathVelocity;
		//Debug.Log($"change speed {speed} {index}");
		if (speed > 0) DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, speed, 0);
		if (!isRotate)
		{
			if (index < listPathLoop.Count - 2) base.transform.DOLocalRotate(new Vector3(0f, 0f, TinhGoc(listPath[index + 1], listPath[index]) + 90f), 0.1f);
		}
	}

	private float CalculateDistance(List<Vector3> list)
	{
		var distance = 0f;
		for (int i = 0; i < list.Count - 1; i++)
		{
			distance += Vector3.Distance(list[i], list[i + 1]);
		}
		return distance;
	}

	private void AfterPath()
	{
		List<FormationInWave> listFormations = new();
		if (_waveData != null)
		{
			listFormations = _waveData.formations;
		}
		if (_waveData == null || _waveData.isSelfDestroy || listFormations == null || listFormations.Count <= 0)
		{
			doPathTween.OnComplete(EnemyDie);
			if (doPathTween.IsComplete())
			{
				EnemyDie();
			}
		}
		else
		{
			doPathTween.OnComplete(() => ToPosition(listFormations));
			
			if (doPathTween.IsComplete())
            {
				ToPosition(listFormations);
			}
		}
	}

	
	private void ToPosition(List<FormationInWave> formations, int i = 0)
	{
		DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 1f, 0);
		var formation = formations[i];
		_curFormation = i;
		FormationData data = formation.formationData;
		var enemyGrid = JsonConvert.DeserializeObject<string[,]>(formation.enemyPositions);
		var enemyPos = $"{ pathIndex }-{ index}";
		//Debug.Log($"{enemyPos} i {i}");
		var colLength = enemyGrid.GetLength(0);
		var rowLength = enemyGrid.GetLength(1);
		var listSelectedEnemies = new List<EnemyGridCell>();
		for (int x = 0; x < colLength; x++)
		{
			for (int y = 0; y < rowLength; y++)
			{
				if (!string.IsNullOrEmpty(enemyGrid[x, y]) && enemyGrid[x, y] != "0")
				{
					var cell = new EnemyGridCell(x, y, enemyGrid[x, y]);
					listSelectedEnemies.Add(cell);
				}
			}
		}
		var enemyCell = listSelectedEnemies.Find(c => c.enemyPos == enemyPos);
		if (enemyCell == null) return;
		var cellWidth = laneWidth / colLength;
		var destination = new Vector3(-laneWidth / 2 + cellWidth * (enemyCell.col ), 5 - cellWidth * (enemyCell.row ), 0f);
		destination += new Vector3(cellWidth / 2, 0, 0);
		var offset = WaveManager.Instance.GetPreviewPanelOffset();
		destination += offset;
		var newPath = new List<Vector3>();
		newPath.Add(listPath[listPath.Count - 1]);
		newPath.Add(destination);
		listPath.Clear();
		listPath = newPath;
		var speed = _path.returnTime;
		if (speedMultiplier > 0) speed *= (1 / speedMultiplier);
		var tween = base.transform.DOPath(listPath.ToArray(), speed, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear).SetLookAt(0.001f);
		if (formations.Count > 1 && i < formations.Count - 1)
        {
			i++;
			
        } else if (formations.Count > 1 && i >= formations.Count - 1)
        {
			i = 0;
		}
		if (formations.Count > 1) StartCoroutine(ShiftFormation(formations, i));
	}

	IEnumerator ShiftFormation(List<FormationInWave> formations, int i)
    {
		var timeShift = inFormation == false ? _waveData.timeShift - _path.spawnInterval * (index - 1) : _waveData.timeShift;
		inFormation = true;
		yield return new WaitForSeconds(timeShift);
		yield return new WaitUntil(() => isAttaking == false);
		ToPosition(formations, i);
    }

	private Vector3 GetPositionInFormation(int i = 0)
	{
		List<FormationInWave> listFormations = new();
		if (_waveData != null)
		{
			listFormations = _waveData.formations;
		}
		if (listFormations == null || listFormations.Count <= 0)
		{
			return new Vector3();
		}
		var formation = listFormations[i];
		_curFormation = i;
		FormationData data = formation.formationData;
		var enemyGrid = JsonConvert.DeserializeObject<string[,]>(formation.enemyPositions);
		var enemyPos = $"{ pathIndex }-{ index}";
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
		if (enemyCell == null) return new Vector3(0,0,0);
		var cellWidth = laneWidth / colLength;
		var destination = new Vector3(-laneWidth / 2 + cellWidth * (enemyCell.col ), 5 - (cellWidth * (enemyCell.row )), 0f);
		destination += new Vector3(cellWidth / 2, 0, 0);
		var offset = WaveManager.Instance.GetPreviewPanelOffset();
		destination += offset;
		return destination;
	}

	public void Attack(AttackPartern partern) {
		isAttaking = true;
		switch (partern.name)
        {
			case AttackParternName.Shoot:
				shooter.Spawn(objectPool, base.transform.position);
				isAttaking = false;
				break;
			case AttackParternName.Charge:
				AttackCharge(partern);
				break;
			case AttackParternName.Crash:
				AttackCrash(partern);
				break;
			case AttackParternName.FlyAndShoot:
				var randomPosX = new System.Random();
				var randomPosY = new System.Random();
				List<Vector3> path = new();
				
				var targetPos =	new Vector3(randomPosX.Next(-2, 2), randomPosY.Next(-2,2), 0);
				var returnPos = Vector3.zero;
				if (_pathData.isLoop)
				{
					doPathTween.Kill();
					returnPos = listPath[listPath.Count - 1];
				}
				else
				{
					returnPos = GetPositionInFormation(_curFormation);
				}
				var chargeTime = partern.chargeTime > 0 ? partern.chargeTime : 1f;
				var returnTime = partern.returnTime > 0 ? partern.returnTime : 1f;
				var tween = base.transform.DOMove(targetPos, chargeTime).SetEase(Ease.Linear).OnComplete(  // charge
					() => {
						shooter.Spawn(objectPool, base.transform.position);	// shoot
						base.transform.DOMove(returnPos, returnTime).OnComplete(() => { // return
							isAttaking = false;
							if (_pathData.isLoop)
							{
								DoLoopPath();
							}
						});
					});
				break;
			default:
				break;
        }
	}

	private void AttackCharge(AttackPartern partern)
    {
		//Debug.Log("Charge");
		if (_pathData.isLoop)
		{
			doPathTween.Kill();
		}
		var chargeTime = partern.chargeTime > 0 ? partern.chargeTime : 1f;
		if (speedMultiplier > 0) chargeTime *= (1 / speedMultiplier);
		var tweenCharge = base.transform.DOMove(new Vector3(transform.position.x, transform.position.y - Camera.main.orthographicSize*1.5f, 0), chargeTime).SetEase(Ease.InQuint);
		tweenCharge.OnComplete(()=>OnChargeComplete(partern));
    }

	private void OnChargeComplete(AttackPartern partern)
    {
		//Debug.Log("OnComplete1");
		var returnTime = partern.returnTime > 0 ? partern.returnTime : 1f;
		if (speedMultiplier > 0) returnTime *= (1 / speedMultiplier);
		Vector3 returnPos = GetPositionInFormation(_curFormation);
		if (returnPos.Equals(Vector3.zero))
		{
			returnPos = listPath[listPath.Count - 1];
		}
		transform.position = returnPos + new Vector3(0, Camera.main.orthographicSize, 0);
		base.transform.DOMove(returnPos, returnTime).SetEase(Ease.OutQuad).OnComplete(() => {
			isAttaking = false;
			if (_pathData.isLoop)
			{
				Invoke(nameof(DoLoopPath), 0f);
			}
		}).SetDelay(_path.returnTime);
	}

	private void AttackCrash(AttackPartern partern)
    {
		var chargeTime = partern.chargeTime > 0 ? partern.chargeTime : 1f;
		if (speedMultiplier > 0) chargeTime *= (1 / speedMultiplier);
		var returnTime = partern.returnTime > 0 ? partern.returnTime : 1f;
		if (speedMultiplier > 0) returnTime *= (1 / speedMultiplier);
		var targetPos = PlaneController.Instance != null && PlaneController.Instance.gameObject.activeInHierarchy ? PlaneController.Instance.transform.position : new Vector3(0, -3.5f, 0);
		var randomCrashPosX = new System.Random();
		var tweenCrash = base.transform.DOMove(targetPos, chargeTime).SetEase(Ease.InQuint);
		tweenCrash.OnComplete(() => { 
			isAttaking = false;
			Vector3 returnPos = Vector3.zero;
			if (_pathData.isLoop)
			{
				returnPos = transform.position;
			}
			else
			{
				returnPos = GetPositionInFormation(_curFormation);
			}
			base.transform.DOMove(returnPos, returnTime).SetEase(Ease.OutQuad);
		});
	}

	public void UpdateHP(float HpMul)
    {
		_Hp = maxHp * HpMul;
	}
}
