using BehaviorDesigner.Runtime;
using com.ootii.Messages;
using DG.Tweening;
using Sirenix.Serialization;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UbhShotCtrl;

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

	private Rect moveArea;

	private string enemyName;

	private BossData bossData;

	private System.Random randomPoint;

	private EnemyController enemyController;

	public bool canMove = true;

	[Header("Animator")]
	public Animator bossAnimator;

	[Header("Skeleton")]
	public SkeletonUtilityBone skeBone;
	public MeshRenderer meshRenderer;
	public SpriteRenderer spriteRenderer;

	[Header("Behaviour tree")]
	public BehaviorTree behaviorTree;

	[Header("List Attack Parterns")]
	public List<UbhShotCtrl> listShotCtrl;

	private Vector3 targetOriginPos;

	private List<UbhShotCtrl> listShotCtrls = new();

	private PhaseName curPhase = PhaseName.Phase1;

	public UbhShotCtrl curShotCtrl;

	public bool isEliteEnemy;//co phai con elit khong
	public GameObject powerVfx;

	private SkeletonAnimation skeletonAnimation;
	private Vector3 meshOriginalPos = Vector3.zero;

	[SerializeField] private Transform boxShootSkill13_MB002;
	public VfxWarningEliteShoot warningAttackElite;
	[SerializeField] private GameObject sparkVfxElite;

	private void Awake()
	{
		//objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
		objectPool = ObjectPool.instance.transform;
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
		float x = vector.x;
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		height = x - vector2.x;
		Vector3 vector3 = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0f, 0f));
		float x2 = vector3.x;
		Vector3 vector4 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		width = x2 - vector4.x;
		if (skeBone != null) targetOriginPos = skeBone.transform.localPosition;

		skeletonAnimation = GetComponentInChildren<SkeletonAnimation>();
	}

	
    private void Start()
    {
		if(!isEliteEnemy)
		{
            UIManager.Instance.ShowHPEnemy(true);
        }

		//skeletonAnimation.AnimationState.Complete += HandleAnimationComplete;
    }

    

    public void UpdateBossData(string name)
    {
		if (meshRenderer != null) meshOriginalPos = meshRenderer.transform.localPosition;
		enemyName = name;
		var settings = GameServiceManager.Instance.bossSettings;
		var bossNameArr = enemyName.Split(char.Parse("&"));
		var bossName = bossNameArr[0];

		int index = bossName.IndexOf('-');
		string visualNameBoss = bossName.Substring(index + 2);//"Boss 1 - ABC" => "ABC"

		MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_NAMEBOSS, visualNameBoss, -1);

		bossData = settings.listBosses.Find(b => b.name == bossName);
		Vector3 size = new Vector3();
		if (meshRenderer != null)
		{
			size = meshRenderer.bounds.size;
		}
		if (spriteRenderer != null)
		{
			size = spriteRenderer.bounds.size;
		}

		//moveArea = new Rect(bossData.moveAreaStart.x + size.x/2, bossData.moveAreaStart.y - size.y/2, bossData.moveAreaWidth - size.x, bossData.moveAreaHeight - size.y);
		
		ApplyAttackPartern();
	}

	private void OnEnable()
	{
		/*genEnemy = base.transform.parent.GetComponent<GenEnemy>();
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
		}*/

		MessageDispatcher.AddListener(EventsMessages.CALL_MINIONS, OnCallMinions);
		enemyController = GetComponent<EnemyController>();
		/*maxHp = bossData.hp;
		_Hp = maxHp;
		hp = maxHp;
		enemyController.UpdateHP(hp);*/
		//StartCoroutine(BossShot());
		var animState = skeletonAnimation.AnimationState;
		if (skeletonAnimation.Skeleton?.Data.FindAnimation($"Idle_{curPhase}1") != null)
		{
			animState.SetAnimation(0, $"Idle_{curPhase}1", true);
		}
		if (skeletonAnimation.Skeleton?.Data.FindAnimation($"Idle") != null)
		{
			animState.SetAnimation(0, $"Idle", true);
		}
		StartCoroutine(BossStartMove());
		
    }

	public void AddPowerToAtkPartern()
    {
		if(curShotCtrl != null)
        {
			curShotCtrl.power = enemyController.GetPower();
		}
    }

	private IEnumerator BossStartMove()
    {
		yield return new WaitUntil(() => enemyController != null && enemyController.checkCurState != EnemyStates.Move);
		if (behaviorTree != null)
		{
			var sharedCanMove = behaviorTree.GetVariable("canMove");
			sharedCanMove.SetValue(true);
		}
	}

	private void OnDisable()
	{
		MessageDispatcher.RemoveListener(EventsMessages.CALL_MINIONS, OnCallMinions);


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

		/*if (root.GetComponentsInChildren<BossController>().Length == 1)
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
		}*/
		explosion.Spawn(base.transform.parent, ExplosionPos());
		/*for (int i = 0; i < countCoin; i++)
		{
			GameObject gameObject2 = coin.Spawn(objectPool, ExplosionPos());
			float x2 = UnityEngine.Random.Range(-12, 12);
			float y2 = UnityEngine.Random.Range(30, 35);
			gameObject2.GetComponent<Rigidbody2D>().AddForce(new Vector2(x2, y2));
			gameObject2.GetComponent<Rigidbody2D>().AddTorque(4.5f);
		}*/
		var listAnimations = skeletonAnimation.Skeleton.Data.Animations;
		var animState = skeletonAnimation.AnimationState;
		var destroyAnim = listAnimations.Find(a => a.Name.Contains($"Dead"));
		explosion.Spawn(objectPool, base.transform.position);
        if (behaviorTree != null)
        {
            var isDead = behaviorTree.GetVariable("Dead");
            if (isDead != null) isDead.SetValue(true);
            behaviorTree.DisableBehavior();
        }
		animState.ClearTrack(0);
		if (destroyAnim != null)
        {
			
			var track = animState.SetAnimation(0, $"Dead", false);
            animState.AddEmptyAnimation(0, 0.2f, destroyAnim.Duration);
            StartCoroutine(IEAfterDestroy(destroyAnim.Duration));
        }
        else
        {
            base.gameObject.Recycle();
        }
        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
		
		//PlaneController.Instance.AddCoin(point);

		//if (isEliteEnemy)
		//{
		//	UIManager.Instance.ShowHPEnemy(false);
		//}
		UIManager.Instance.ShowHPEnemy(false);

	}

	private IEnumerator IEAfterDestroy(float duration)
    {
		yield return new WaitForSeconds(duration);
		BossRecycle();
	}

	public void BossRecycle()
    {
		base.gameObject.Recycle();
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

	public Vector3 ToArea(bool toCenter = false)
	{
		if (toCenter)
		{
			Vector3 centerPoint = Vector3.Lerp(bossData.moveAreaStart, bossData.moveAreaEnd, 0.5f); ;
			return centerPoint;
		} else {
			var randomX = Random.Range(bossData.moveAreaStart.x, bossData.moveAreaEnd.x);
			var randomY = Random.Range(bossData.moveAreaEnd.y, bossData.moveAreaStart.y);
			Vector3 toPoint = new Vector3(randomX, randomY, 0);
			return toPoint;
		}
	}

	public Vector3 GetGridCenter()
	{
		if (genEnemy == null) genEnemy = UbhUtil.FindInParents<GenEnemy>(gameObject);
		Vector3 size = new Vector3();
		if (meshRenderer != null)
		{
			size = meshRenderer.bounds.size;
		}
		return genEnemy.GetGridCenterPoint() - new Vector3(0, size.y / 3, 0);
	}

	public Vector3 GetGridCellPosition(int col, int row)
	{
		if (genEnemy == null) genEnemy = UbhUtil.FindInParents<GenEnemy>(gameObject);
		Vector3 size = new Vector3();
		if (meshRenderer != null)
		{
			size = meshRenderer.bounds.size;
		}
		return genEnemy.GetGridCellPosition(col, row);
	}

	private IEnumerator BossShot()
	{
		yield return new WaitForSeconds(0.5f);
		yield return new WaitUntil(() => enemyController.checkCurState == EnemyStates.Idle);
		yield return new WaitUntil(() =>
		{
			if (curShotCtrl == null) return true;
			return !curShotCtrl.CheckisShooting();
		});
		ChangeState(EnemyStates.Atk);
		//curShotCtrl = ChooseAtkPartern();
		//bossAnimator.SetTrigger($"skill_{(int)curPhase + 1}_{curShotCtrl.atkParternId}");
		//curShotCtrl.StartShotRoutine();
		if (behaviorTree != null)
		{
			var sharedPhaseId = behaviorTree.GetVariable("phaseId");
			sharedPhaseId.SetValue(curShotCtrl.phase + 1);
			var sharedAtkParternId = behaviorTree.GetVariable("atkParternId");
			sharedAtkParternId.SetValue(curShotCtrl.atkParternId);
			var sharedAtkBool = behaviorTree.GetVariable("canAtk");
			sharedAtkBool.SetValue(true);
		} else
		{
			curShotCtrl.StartShotRoutine();
		}

	}

	public void StartShot()
	{
		if (!curShotCtrl.bossAtkPartern.aming)
		{
			curShotCtrl.allowShot = true;
			curShotCtrl.StopShotRoutine();
			curShotCtrl.StartShotRoutine();
		} else
		{
			StartShotAfterAim();
		}
	}

	public void StartShotAfterAim()
	{
		foreach (ShotInfo shotInfo in curShotCtrl._ShotList)
		{
			shotInfo._ShotObj.ShootAfterAim();
		}
	}

	public void ApplyAttackPartern()
	{
		for (var i = 0; i < bossData.listAtkParterns.Count; i++)
		{
			//var parternObj = Instantiate(bossData.listAtkParterns[i].prefab, transform);
			//var shotCtrl = parternObj.GetComponent<UbhShotCtrl>();
			var atkPartern = bossData.listAtkParterns[i];
			var shotCtrl = listShotCtrl.Find(sCtrl => sCtrl.atkParternId == atkPartern.id && sCtrl.phase == atkPartern.phase);
			shotCtrl.weight = bossData.listAtkParterns[i].Weight;
			shotCtrl.phase = bossData.listAtkParterns[i].phase;
			//shotCtrl.atkParternId = bossData.listAtkParterns[i].id;
			shotCtrl.bossAtkPartern = bossData.listAtkParterns[i];
			shotCtrl.isEnemy = true;
			var shotCtrlSetting = bossData.listAtkParterns[i].shotCtrlSetting;
			shotCtrl.power = bossData.damage;
			foreach (ShotInfo shotInfo in shotCtrl._ShotList)
			{
				
				shotInfo._ShotObj.bossAtkPartern = bossData.listAtkParterns[i];
			}
			listShotCtrls.Add(shotCtrl);
		}
	}

	public void ResetBossShot()
	{
		if (curShotCtrl == null) return;
		curShotCtrl.StopAllCoroutines();
		curShotCtrl.StopShotRoutine();
		ChangeState(EnemyStates.Idle);
		if (skeBone != null) skeBone.transform.localPosition = targetOriginPos;
	}

	public void StopShoot()
	{
		ChangeState(EnemyStates.Idle);
		StopCoroutine(BossShot());
		curShotCtrl.StopAllCoroutines();
	}

	public void ChangeState(EnemyStates state)
	{
		enemyController.ChangeState(state);
	}

	private void OnCallMinions(IMessage msg)
	{
		ChangeState(EnemyStates.Move);
		/*var center = ToArea(true);
		transform.DOMove(center, 1f).OnComplete(() => canMove = false);*/
		canMove = false;
	}

	public UbhShotCtrl ChooseAtkPartern()
	{
		var totalWeight = 0;
		foreach (UbhShotCtrl ubhShotCtrl in listShotCtrls)
		{
			if (ubhShotCtrl.phase != curPhase) continue;
			totalWeight += ubhShotCtrl.weight;
		}
		var randomWeight = UnityEngine.Random.Range(1, totalWeight);
		var select = listShotCtrls[0];
		var compareWeight = 1;
		for (var i = 0; i < listShotCtrls.Count; i++)
		{
			var shotCtrl = listShotCtrls[i];
			if (shotCtrl.phase != curPhase) continue;
			compareWeight += shotCtrl.weight;

			if (randomWeight / compareWeight < 1)
			{
				select = shotCtrl;
				break;
			}
		}
		foreach (UbhShotCtrl ubhShotCtrl in listShotCtrls)
		{
			ubhShotCtrl.weight += 1;
		}
		select.weight = 0;
		return select;
	}

	public void CheckBossHP(float hp)
	{

		var phases = bossData.listPhases;
		for (var i = 0; i < phases.Count; i++)
		{
			var phase = phases[i];
			if (hp <= phase.hpThreshold * maxHp && curPhase != phase.phase)
			{
				curPhase = phase.phase;
				StopShoot();
				MessageDispatcher.SendMessage(EventsMessages.ON_BOSS_CHANGE_PHASE);
				break;
			}
		}
	}

	public PhaseName GetPhase()
	{
		return curPhase;
	}

	public void UpdatePhase(PhaseName phase)
	{
		curPhase = phase;
	}

	public EnemyStates CheckState()
	{
		return enemyController.checkCurState;
	}

	public void StartAim()
	{
		foreach (ShotInfo shotInfo in curShotCtrl._ShotList)
		{
			var baseShot = shotInfo._ShotObj;
			baseShot.StartAiming();
		}
	}

	public void StopAim()
	{
		foreach (ShotInfo shotInfo in curShotCtrl._ShotList)
		{
			var baseShot = shotInfo._ShotObj;
			baseShot.StopAiming();
		}
	}

	public void DisableAimingLine()
    {
		foreach (ShotInfo shotInfo in curShotCtrl._ShotList)
		{
			var baseShot = shotInfo._ShotObj;
			baseShot.DisableAimLine();
		}
	}

	public void FixTargetPosition()
    {
		if (skeBone != null) skeBone.transform.localPosition = targetOriginPos;
	}

	public BossData GetBossData()
    {
		return bossData;
    }

	public float GetBossHP()
    {
		return enemyController._Hp;
    }

	public float GetMaxHP()
	{
		return enemyController.maxHp;
	}

	public void ResetSkePosition()
    {
		if (meshRenderer == null) return;
		meshRenderer.transform.DOLocalMove(meshOriginalPos, 0.3f);
    }
	public void MoveByDirection( Vector2 direction,float speed)
	{
		transform.Translate(direction *speed *Time.deltaTime);
	}

	public void TriggerPowerVfx(bool isShow)
	{
		if (!powerVfx) return;
		powerVfx.SetActive(isShow);
	}

	public void Rotate(Transform target,float rotateSpeed)
	{
		Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
		transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
	}

	public void RotateTransform(Transform target,float duration)
	{
		transform.DOLookAt(target.position, duration);
	}	

	public void RecyclePooling()
	{
        base.gameObject.Recycle();
	}	
	public void PlayExplosionVfx()
	{
        explosion.Spawn(base.transform.parent, transform.position);
    }
	public bool CheckMinionsExist()
    {
		var hasMinions = false;
		var listEnemies = GenEnemy.Instance.GetListEnemies();

		if (listEnemies.Count > 1)
        {
			hasMinions = true;
        }
		return hasMinions;
    }

	public void SpawnSpinePsywave_MB02()
	{
		if (boxShootSkill13_MB002 == null) Debug.LogError("Xem lai ,vi tri spawn bi null");
		VfxManager.instance.SpawnSpineMB02Psywave(new Vector2(boxShootSkill13_MB002.position.x,boxShootSkill13_MB002.position.y +0.5f));
	}	

	public void ShowWarningAttakElite(bool isShow)
	{
		if (warningAttackElite == null)
		{
			Debug.LogError("Warning Elite bi null,xem lai di");
			return;
		}	
		warningAttackElite.gameObject.SetActive(isShow);
	}

	public void ShowSparkEliteVfx()
	{
        if (warningAttackElite == null)
        {
            Debug.LogError("Spark Elite bi null,xem lai di");
            return;
        }
        sparkVfxElite.SetActive(true);
	}	

	public void TriggerAnimWarningWithName(string nameAnim,float timeScale,bool isLoop)
	{
		warningAttackElite.SetAnimation(nameAnim, timeScale,isLoop);
	}	
}
