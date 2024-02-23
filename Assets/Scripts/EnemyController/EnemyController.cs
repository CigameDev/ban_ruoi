using BehaviorDesigner.Runtime;
using com.ootii.Messages;
using DG.Tweening;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using Newtonsoft.Json;
using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class EnemyController : BaseEnemy, ICharacter, IDamager, ISupplyPosition, IMarkTarget, IArea
{
    public Sprite[] spriteEnemy;

    public int point;

    public float speedMove;

    public bool canMove;

    public TypePath typePath = TypePath.path;

    public bool isBoss;

    public bool isElite;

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

    private Vector3 localPosOrigin;

    private BossController bossController;

    public SkeletonAnimation skeletonAnimation;

    public Animator enemyAnimator;

    public Collider2D enemyCollider;

    public bool isReinforcement;

    public BehaviorTree tree;

    public CharacterEvents characterEvents;

    public DamageEffectManager damageEffectManager;

    public CharacterStatComponent characterStats;

    public HealthManager healthManager;

    private HpElite hpElite;

    private ExposedList<Spine.Animation> listAnimations;
    private Spine.AnimationState animState;
    private Spine.Animation destroyAnim;
    private string deadAnim;

    public bool isDying;
    private Shooter shootCtrl;
    private float power;

    public EnemyData enemyData;

    private StatModifier damageReduceModifier;
    private StatModifier damageModifier;
    private StatModifier hpModifier;
    private EnemyStates prevEnemyState;
    private AttackPartern curAttackPartern;
    private int lastPathIndex;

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
        skeletonAnimation = GetComponentInChildren<SkeletonAnimation>();

        hpElite = GetComponentInChildren<HpElite>();
    }

    protected override void Start()
    {
        base.Start();

        bossController = GetComponent<BossController>();
        SetDeadAnim();
    }


    private void OnEnable()
    {
        if (damageEffectManager != null && damageEffectManager.enabled)
        {
            damageEffectManager.actionOnFrozen += Frozen;
            damageEffectManager.actionOnUnFrozen += UnFrozen;
        }

        if (healthManager != null)
        {
            healthManager.hit += HitedEnemy;
            healthManager.died += EnemyDie;
            healthManager.hitVisualized += HitVisualized;
        }

        listPath.Clear();
        if (enemyCollider == null)
        {
            enemyCollider = GetComponent<Collider2D>();
        }

        enemyCollider.enabled = true;
        genEnemy = UbhUtil.FindInParents<GenEnemy>(gameObject);
        if (!isChildOfBoss)
        {
            //if (genEnemy.data.path[genEnemy.level] != -1)
            //{
            //Debug.Log($"{genEnemy.level} sprite {genEnemy.data.typePath[genEnemy.level]} spriteEnemy Length {spriteEnemy.Length}");
            if (spriteEnemy.Length > 0)
                base.transform.GetChild(0).GetComponentInChildren<SpriteRenderer>().sprite = spriteEnemy[0];
            //}
            //_Hp = maxHp*_waveData.hpMul;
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

        if (isRotate)
        {
            base.transform.DORotate(new Vector3(0f, 0f, 360f), speedRotate, DG.Tweening.RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1);
        }

        if (canMove && typePath != 0)
        {
            StartCoroutine(Move());
        }

        explosionBulletPlayer = Manager.Instance.curentImpackEnemyVfx;
        SetDeadAnim();
        characterEvents.ActionSpawned();
    }

    private void OnDisable()
    {
        OnEndLife?.Invoke();
        OnEndLifeGO?.Invoke(gameObject);
        if (damageEffectManager != null && damageEffectManager.enabled)
        {
            damageEffectManager.actionOnFrozen -= Frozen;
            damageEffectManager.actionOnUnFrozen -= UnFrozen;
        }

        if (healthManager != null)
        {
            healthManager.hit -= HitedEnemy;
            healthManager.died -= EnemyDie;
            healthManager.hitVisualized -= HitVisualized;
        }

        if (damageReduceModifier != null) characterStats.RemoveBuff(damageReduceModifier);
        if (damageModifier != null) characterStats.RemoveBuff(damageModifier);
        if (hpModifier != null) characterStats.RemoveBuff(hpModifier);
        damageModifier = null;
        damageReduceModifier = null;
        hpModifier = null;
        base.transform.DOKill();
    }

    private void SetDeadAnim()
    {
        if (skeletonAnimation != null)
        {
            deadAnim = "Dead";

            listAnimations = skeletonAnimation.Skeleton.Data.Animations;
            animState = skeletonAnimation.AnimationState;
            destroyAnim = listAnimations.Find(a => a.Name.Contains(deadAnim));
        }
    }


    public void MoveStart(float speed)
    {
        StartCoroutine(Move());
    }


    // private Vector3 _triggerEnterPos;
    // private void OnTriggerEnter2D(Collider2D c)
    // {
    // 	_triggerEnterPos = c.transform.position;

    // 	if (c.tag.Equals("PlayerBullet"))
    // 	{
    // 		if (_triggerEnterPos != Vector3.zero)
    // 		{
    // 			//explosionBulletPlayer.Spawn(objectPool, position);
    // 			/*if(isBoss || isElite)
    // 			{
    // 				explosionBulletPlayer.Spawn(objectPool, new Vector3(position.x,position.y +0.5f,position.z));
    // 			}	
    // 			else
    // 			{
    //                 explosionBulletPlayer.Spawn(objectPool, transform.position);
    //             }
    //             shakeTimer = 1f;*/
    // 			//BulletController component = c.GetComponent<BulletController>();
    // 			// if (c.TryGetComponent<UbhBullet>(out var ubhBullet))
    // 			if (c.TryGetComponent<IBulletDealDamage>(out var ubhBullet))
    // 			{
    // 				ubhBullet.HitTarget(this);
    // 				return;
    // 			}
    // 			else
    // 			{
    // 				var bulletPower = PlaneController.Instance.outputDamage;
    // 				HitEnemy(bulletPower);
    // 			}
    // 		}
    // 		if (c.GetComponent<MissileEffect>() != null)
    // 		{
    // 			TakeEffect(c.GetComponent<MissileEffect>().weaponEffect);
    // 		}
    // 		UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.gameObject);
    // 	} else if (c.tag.Equals("Blast"))
    // 	{
    // 		TakeEffect(c.GetComponent<BlastEffect>().weaponEffect);
    // 		if (_triggerEnterPos != Vector3.zero)
    // 		{
    // 			explosionBulletPlayer.Spawn(objectPool, _triggerEnterPos);
    // 		}
    // 		HitEnemy(c.GetComponent<BlastEffect>()._Power);
    // 		Debug.Log($"{c.gameObject.GetInstanceID()} {gameObject.GetInstanceID()} {_Hp}");
    // 	}
    // 	else if (c.tag.Equals("Orbit"))
    // 	{
    // 		TakeEffect(c.GetComponent<BaseWeaponEffect>().weaponEffect);
    // 		if (_triggerEnterPos != Vector3.zero)
    // 		{
    // 			explosionBulletPlayer.Spawn(objectPool, _triggerEnterPos);
    // 		}
    // 		var orbitEffect = c.GetComponent<OrbitEffect>();
    // 		HitEnemy(orbitEffect.GetBaseWeapon()._Power);
    // 	}
    // 	else if (c.tag.Equals("Missile"))
    // 	{
    // 		//TakeEffect(c.GetComponent<MissileEffect>().weaponEffect);
    // 	}
    // }


    // public void HitEnemy(float _power)
    // {
    // 	// if (power == 0)
    // 	// {
    // 	// 	power = PlaneController.Instance.outputDamage;
    // 	// }
    // 	//if (_Hp <= 0) return;
    // 	if (dmgMultiplier > 0) _power += _power * dmgMultiplier;
    // 	if(reduceDamage > 0)
    //     {
    // 		_power *= 1 - reduceDamage;
    // 	}

    // 	if (_power > 0)
    // 	{
    // 		if(isBoss || isElite)
    // 		{
    // 			explosionBulletPlayer.Spawn(objectPool, new Vector3(_triggerEnterPos.x,_triggerEnterPos.y +0.5f,_triggerEnterPos.z));
    // 		}	
    // 		else
    // 		{
    // 			explosionBulletPlayer.Spawn(objectPool, transform.position);
    // 		}
    // 		shakeTimer = 1f;
    // 	}
    // 	_Hp -= _power;
    // 	if (_Hp <= 0f)
    // 	{
    // 		EnemyDie();
    // 	}
    // 	if (isBoss)
    // 	{
    // 		MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_PRE_HB_BOSS, (_Hp + _power) / maxHp, 0.1f);
    // 		MessageDispatcher.SendMessage(this,EventsMessages.CHANGE_CUR_HB_BOSS,_Hp/maxHp, 0);
    // 		//bossController.CheckBossHP(_Hp);
    //     }
    // 	else if(isElite)
    // 	{
    // 		if(hpElite != null)
    // 		{
    // 			hpElite.SetValueHealthBar(_Hp / maxHp);
    // 		}
    // 	}	
    // }


    public void HitedEnemy(DamageCalculator.DamageResult damageResult)
    {
        // Debug.Log($"damageResult {damageResult.damageAmount}");
        characterEvents.ActionHit();
        if (isBoss)
        {
            MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_PRE_HB_BOSS,
                (healthManager.configuration.currentHealth + damageResult.damageAmount) /
                healthManager.configuration.maxHealth, 0.1f);
            MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_CUR_HB_BOSS,
                healthManager.configuration.currentHealth / healthManager.configuration.maxHealth, 0);
        }
        else if (isElite)
        {
            if (hpElite != null)
            {
                hpElite.SetValueHealthBar(healthManager.configuration.currentHealth /
                                          healthManager.configuration.maxHealth);
            }
        }

        if (damageResult.isCritical)
        {
            VfxManager.instance.SpawnVFXCrit(transform.position);
        }
    }

    public void HitVisualized(Vector3 position)
    {
        characterEvents.ActionHitVisualized(position);
    }


    public void EnemyDie(HealthManager health)
    {
        characterEvents.ActionDied();
        isAttaking = false;
        if (isDying || !gameObject.activeSelf) return;

        Manager.Instance.currentEnemyDie++;
        if (Manager.Instance.currentEnemyDie == 10)
        {
            SpawnItem();
        }

        if (Manager.Instance.currentEnemyDie % Manager.Instance.gamePlayConfig.numberEnemyMustDrop == 0)
        {
            SpawnItem();
        }
        else
        {
            /*if (Random.Range(0f, 1f) < Manager.Instance.gamePlayConfig.rateDrop)
            {

            }*/
            SpawnItem();
        }

        isDying = true;
        enemyCollider.enabled = false;
        ChangeState(idleState);
        var dataMessage = new Tuple<string, Transform>($"{pathIndex}-{index}", transform);
        MessageDispatcher.SendMessage(this, EventsMessages.ON_ENEMY_DIE, dataMessage, 0f);

        MMEventManager.TriggerEvent(new EnemyDieEvent()
        {
            enemy = this
        });
        base.transform.DOKill();
        if (tree != null) tree.DisableBehavior();
        if (skeletonAnimation != null)
        {
            animState.ClearTracks();
            if (destroyAnim != null)
            {
                var track = animState.SetAnimation(0, deadAnim, false);
                animState.AddEmptyAnimation(0, 0.2f, destroyAnim.Duration);
                StartCoroutine(IEAfterDestroy(destroyAnim.Duration));
                //track.End += AfterDestroyed;
            }
            else
            {
                base.gameObject.Recycle();
            }
        }
        else if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("destroy");
        }
        else
        {
            base.gameObject.Recycle();
        }

        if (isBoss)
        {
            genEnemy.DestroyAllMinions();
            UIManager.Instance.ShowHPEnemy(false);
        }

        if (bossController != null)
        {
            bossController.Die();
            bossController.ShowSparkEliteVfx(false);
            bossController.DisableAimingLine();
        }

        genEnemy?.UpdateListEnemies(this);
        //ResetAllEffect();
        return;
        countCoin = -1;
        if (healthManager.configuration.currentHealth <= 0f)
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
                gameObject9.GetComponent<SpriteRenderer>().sprite =
                    gameObject9.GetComponent<Item>().coin[UnityEngine.Random.Range(0, 3)];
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

    private void SpawnItem()
    {
        //Manager.Instance.gamePlayConfig.prefabItem.Spawn(null,transform.position);	
        DropItemManager.Instance.SpawnItem(enemyData, transform.position);
    }

    public IEnumerator Move()
    {
        if (listAnimations != null)
        {
            var flyAnim = listAnimations.Find(a => a.Name.Contains("Fly"));
            if (animState != null && flyAnim != null)
            {
                animState.SetAnimation(0, flyAnim, true);
            }
        }

        ChangeState(moveState);

        yield return new WaitUntil(() => pathIndex > 0);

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
            var offset = new Vector3(0, 0, 0);
            if (WaveManager.Instance != null) offset = WaveManager.Instance.GetPreviewPanelOffset();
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
                var enemyPos = $"{pathIndex}-{index}";
                var listEnemyCells = GenEnemy.Instance.GetListEnemyCells(0);
                var enemyCell = listEnemyCells[enemyPos];
                var toGridOffset = enemyCell.transform.position - listPath[listPath.Count - 1];
                if (isBoss && bossController != null)
                {
                    toGridOffset = bossController.ToArea(true) - listPath[listPath.Count - 1];
                    //Debug.Log($"toGridOffset {toGridOffset}");
                }

                for (int i = 0; i < listPath.Count; i++)
                {
                    listPath[i] = listPath[i] + toGridOffset;
                }
            }
        }

        if (_pathData.totalTime > 0)
        {
            speedMove = _pathData.totalTime;
        }
        else
        {
            for (int i = 0; i < _pathData.points.Count; i++)
            {
                speedMove += _pathData.points[i].speed;
            }
        }

        // if (speedMultiplier > 0) speedMove *= (1 / speedMultiplier);
        var easing = _waveData.easing != Ease.Unset ? _waveData.easing : Ease.Linear;
        if (!isReinforcement)
        {
            tween = base.transform.DOPath(listPath.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D)
                .SetEase(easing).OnWaypointChange(TweenChangeSpeed);
            doPathTween = tween;
            //BossController x = UnityEngine.Object.FindObjectOfType<BossController>();

            if (_pathData != null && !_pathData.isLoop)
            {
                AfterPath();
            }
            else
            {
                tween?.OnComplete(DoLoopPath);
            }
        }
        else
        {
            if (_waveData != null)
            {
                ToPosition(_waveData.formations);
            }
        }

        characterEvents.ActionMoving();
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
        posOfQueue =
            new Vector3(
                (width - 1f) / (float)(genEnemy.data.count[genEnemy.level] * 2 / row - 1) * (float)(index % 4) + 0.5f -
                width / 2f, height / 2f - (float)(index / 4 + 1), 0f);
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
        } while (path.y > (0f - height) / 2f - 0.5f);

        base.transform.DOPath(listPath.ToArray(), 2f, PathType.CatmullRom, PathMode.TopDown2D).SetEase(Ease.Linear)
            .SetLookAt(0.001f)
            .OnComplete(() => { EnemyDie(healthManager); });
    }

    private void TweenChangeSpeed(int index)
    {
        if (_pathData == null) return;
        if (index >= _pathData.points.Count) return;
        var point = _pathData.points[index];
        lastPathIndex = index;
        var speed = point.realSpeed;
        //Debug.Log($"change speed {speed} {index}");
        if (speed > 0) DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, speed, 0);
        if (!isRotate)
        {
            if (index < listPath.Count - 1)
            {
                //var angle = TinhGoc(listPath[index + 1], listPath[index]);
                //base.transform.DOLocalRotate(new Vector3(0f, 0f, angle + 90f), 0.1f);
            }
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
        if (WaveManager.Instance != null) offset = WaveManager.Instance.GetPreviewPanelOffset();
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

        if (_pathData.totalLoopTime > 0)
        {
            Tween tween = base.transform
                .DOPath(listPathLoop.ToArray(), _pathData.totalLoopTime, PathType.CatmullRom, PathMode.TopDown2D)
                .SetEase(Ease.Linear).SetLoops(-1);
        }
        else
        {
            Tween tween = base.transform
                .DOPath(listPathLoop.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D)
                .SetEase(Ease.Linear);
            doPathTween = tween;
            doPathTween.OnWaypointChange(TweenChangeSpeedLoop);
            tween.OnComplete(DoLoopPath);
        }

        characterStats.RemoveBuff(damageReduceModifier);
    }

    private void TweenChangeSpeedLoop(int index)
    {
        if (listPointsLoop == null) return;
        if (index >= listPointsLoop.Count) return;
        lastPathIndex = index;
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
        if (speed > 0) DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, speed, 0);
        if (!isRotate)
        {
            if (index < listPathLoop.Count - 1)
            {
                //var angle = new Vector3(0f, 0f, TinhGoc(listPathLoop[index + 1], listPathLoop[index]));
                //base.transform.DOLocalRotate(angle, 0.1f);
            }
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
            if (_waveData != null && isBoss)
            {
                /*doPathTween.OnComplete(BossMove);
                Debug.Log($"doPathTween.IsComplete() {doPathTween.IsComplete()}");
                if (doPathTween.IsComplete())
                {
                    BossMove();
                }*/
            }
            else
            {
                doPathTween.OnComplete(() => { EnemyDie(healthManager); });
                if (doPathTween.IsComplete())
                {
                    EnemyDie(healthManager);
                }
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
        characterStats.RemoveBuff(damageReduceModifier);
        DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 1f, 0);
        var formation = formations[i];
        _curFormation = i;
        FormationData data = formation.formationData;
        //GenEnemy.Instance.SetEnemyGrid(formation);
        var enemyPos = $"{pathIndex}-{index}";
        var listEnemyCells = GenEnemy.Instance.GetListEnemyCells(i);

        var speed = _path.returnTime > 0f ? _path.returnTime : 1f;
        //if (speedMultiplier > 0) speed *= (1 / speedMultiplier);
        if (isReinforcement) speed = GameServiceManager.Instance.enemySettings.reInforcementTime;
        // DoMove Method
        /*var destination = _waveData.formationsDes[i][enemyPos];
        var tween = base.transform.DOMove(destination, speed).SetEase(Ease.Linear).OnComplete(EnemyIdle);*/
        // DOLocalMove Method

        var enemyCell = listEnemyCells[enemyPos];
        transform.SetParent(enemyCell.transform);
        var tween = base.transform.DOLocalMove(Vector3.zero, speed).SetEase(Ease.Linear).OnComplete(EnemyIdle);
        base.transform.DOLocalRotate(new Vector3(0, 0, 0), 0.1f);
        if (formations.Count > 1 && i < formations.Count - 1)
        {
            i++;
        }
        else if (formations.Count > 1 && i >= formations.Count - 1)
        {
            i = 0;
        }

        if (formations.Count > 1) StartCoroutine(ShiftFormation(formations, i));
        if (_path.isMinions) DoLoopCircle();
        characterEvents.ActionStopped();
    }

    IEnumerator ShiftFormation(List<FormationInWave> formations, int i)
    {
        var timeShift = inFormation == false
            ? _waveData.timeShift - _path.spawnInterval * (index - 1)
            : _waveData.timeShift;
        inFormation = true;
        yield return new WaitForSeconds(timeShift);
        yield return new WaitUntil(() => GenEnemy.Instance.CheckIsAtking());
        //Debug.Log($"formation {i}");

        transform.DOKill();
        DOTween.Kill(gameObject);
        ToPosition(formations, i);
    }

    private void DoLoopCircle()
    {
        var dictEnemyCells = GenEnemy.Instance.GetListEnemyCells(0);
        var sortedDict = new SortedDictionary<string, EnemyCell>(dictEnemyCells);

        var enemyPos = $"{pathIndex}-{index}";
        var curCell = sortedDict[enemyPos];
        var circlePath = new List<Vector3>();
        foreach (KeyValuePair<string, EnemyCell> cell in sortedDict)
        {
            var keyArr = cell.Key.Split("-");
            if (pathIndex != int.Parse(keyArr[0])) continue;
            circlePath.Add(cell.Value.transform.position);
        }

        var path = new List<Vector3>();
        var circleIndex = circlePath.FindIndex(p => p == curCell.transform.position);

        var i = 0;
        while (path.Count < circlePath.Count)
        {
            path.Add(circlePath[circleIndex + i]);
            i++;
            if (circleIndex + i >= circlePath.Count)
            {
                i = -circleIndex;
            }
        }

        path.Add(circlePath[circleIndex]);

        ChangeState(moveState);
        Tween tween = base.transform.DOPath(path.ToArray(), 10f, PathType.CatmullRom, PathMode.TopDown2D)
            .SetEase(Ease.Linear).SetLoops(-1);
    }

    private Vector3 GetPositionInFormation(int i = 0)
    {
        _curFormation = i;
        var enemyPos = $"{pathIndex}-{index}";
        /*var destination = _waveData.formationsDes[i][enemyPos];
        return destination;*/
        var listEnemyCells = GenEnemy.Instance.GetListEnemyCells(_curFormation);
        var enemyCell = listEnemyCells[enemyPos];
        return enemyCell.transform.position;
    }

    public void Attack(AttackPartern partern)
    {
        curAttackPartern = partern;
        if (CheckDisarm()) return;
        if (!_pathData.isLoop && checkCurState == EnemyStates.Move ||
            !_pathData.isLoop && checkCurState == EnemyStates.Atk) return;
        isAttaking = true;
        characterEvents.ActionAttacking();
        ChangeState(atkState);
        if (gameObject == null || !gameObject.activeSelf) return;
        if (_pathData.isLoop)
        {
            Debug.Log($"loop {partern.name}");
        }

        switch (partern.name)
        {
            case AttackParternName.Shoot:
                Shoot();
                if (!_pathData.isLoop)
                {
                    ChangeState(idleState);
                }

                isAttaking = false;
                break;
            case AttackParternName.Charge:
                AttackCharge(partern);
                break;
            case AttackParternName.Crash:
                AttackCrash(partern);
                break;
            case AttackParternName.FlyAndShoot:
                AttackFlyAndShoot(partern);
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
        //if (speedMultiplier > 0) chargeTime *= (1 / speedMultiplier);
        var tweenCharge = base.transform
            .DOMove(new Vector3(transform.position.x, transform.position.y - Camera.main.orthographicSize * 1.5f, 0),
                chargeTime).SetEase(Ease.InQuint);
        tweenCharge.OnComplete(() => OnChargeComplete(partern));
    }

    private void OnChargeComplete(AttackPartern partern)
    {
        //Debug.Log("OnComplete1");
        var returnTime = partern.returnTime > 0 ? partern.returnTime : 1f;
        //if (speedMultiplier > 0) returnTime *= (1 / speedMultiplier);
        Vector3 returnPos = GetPositionInFormation(_curFormation);
        if (returnPos.Equals(Vector3.zero))
        {
            returnPos = listPath[listPath.Count - 1];
        }

        transform.position = returnPos + new Vector3(0, Camera.main.orthographicSize, 0);
        //base.transform.DOMove(returnPos, returnTime).SetEase(Ease.OutQuad).OnComplete(() => {
        base.transform.DOLocalMove(Vector3.zero, returnTime).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            isAttaking = false;
            ChangeState(idleState);
            if (_pathData.isLoop)
            {
                Invoke(nameof(DoLoopPath), 0f);
            }
        }).SetDelay(_path.returnTime);
    }

    private void AttackCrash(AttackPartern partern)
    {
        var chargeTime = partern.chargeTime > 0 ? partern.chargeTime : 1f;
        //if (speedMultiplier > 0) chargeTime *= (1 / speedMultiplier);
        var returnTime = partern.returnTime > 0 ? partern.returnTime : 1f;
        //if (speedMultiplier > 0) returnTime *= (1 / speedMultiplier);
        var targetPos = PlaneController.Instance != null && PlaneController.Instance.gameObject.activeInHierarchy
            ? PlaneController.Instance.transform.position
            : new Vector3(0, -3.5f, 0);
        var randomCrashPosX = new System.Random();
        var tweenCrash = base.transform.DOMove(targetPos, chargeTime).SetEase(Ease.InQuint).SetSpeedBased(true);
        tweenCrash.OnComplete(() =>
        {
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

            //base.transform.DOMove(returnPos, returnTime).SetEase(Ease.OutQuad).OnComplete(()=> {
            base.transform.DOLocalMove(Vector3.zero, returnTime).SetEase(Ease.OutQuad)
                .OnComplete(() => { ChangeState(idleState); });
        });
    }

    private void AttackFlyAndShoot(AttackPartern partern)
    {
        var randomPosX = new System.Random();
        var randomPosY = new System.Random();
        List<Vector3> path = new();

        var targetPos = new Vector3(randomPosX.Next(-2, 2), randomPosY.Next(-2, 2), 0);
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
        var tween = base.transform.DOMove(targetPos, chargeTime).SetEase(Ease.Linear).SetSpeedBased(true);
        tween.OnComplete( // charge
            () =>
            {
                Shoot(); // shoot
                //base.transform.DOMove(returnPos, returnTime).OnComplete(() => { // return
                base.transform.DOLocalMove(Vector3.zero, returnTime).OnComplete(() =>
                {
                    isAttaking = false;
                    ChangeState(idleState);
                    if (_pathData.isLoop)
                    {
                        DoLoopPath();
                    }
                });
            });
    }

    public void UpdateHP(float HpMul)
    {
        if (HpMul <= 0) HpMul = 1;
        hpModifier = new StatModifier(HpMul, StatModType.PercentMult, StatType.maxHp, this);
        characterStats.AddBuff(hpModifier);
        if (healthManager != null) healthManager.Init(characterStats);
    }

    public float GetPower()
    {
        if (damageModifier == null)
        {
            damageModifier = new StatModifier(_waveData.dmgMul, StatModType.PercentMult, StatType.damage, this);
            characterStats.AddBuff(damageModifier);
        }

        return characterStats.GetStatValue(StatType.damage);
    }

    public void SetHPMax(float hp) // minions and meteor, relative enemy
    {
        if (healthManager != null)
        {
            healthManager.Init(characterStats);
            healthManager.SetMaxHp(hp);
            healthManager.configuration.Init();
        }
    }

    private void EnemyIdle()
    {
        ChangeState(idleState);
        localPosOrigin = transform.localPosition;
        base.transform.DOLocalRotate(new Vector3(0, 0, 0), 0);
        if (tree != null)
        {
            var canMove = tree.GetVariable("canMove");
            canMove.SetValue(true);
        }
    }

    private IEnumerator IEAfterDestroy(float time)
    {
        yield return new WaitForSeconds(time);
        isDying = false;
        base.gameObject.Recycle();
    }

    public void MinionAttack()
    {
        isAttaking = true;
        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("attack", true);
        }

        Shoot();
        isAttaking = false;
    }

    public void UpdateReduceDamage(float reduceDmg)
    {
        damageReduceModifier = new StatModifier(reduceDmg, StatModType.Flat, StatType.damageReduce, this);
        characterStats.AddBuff(damageReduceModifier);
    }

    public void UpdateDamage()
    {
        if (bossController != null)
        {
            bossController.AddPowerToAtkPartern();
        }
        else
        {
            if (TryGetComponent(out BossController boss))
            {
                bossController = boss;
                bossController.AddPowerToAtkPartern();
            }
        }
    }

    private void Shoot()
    {
        if (shooter == null) return;
        if (shootCtrl == null)
        {
            var shooterObj = Instantiate(shooter, transform);
            if (shooterObj.TryGetComponent(out Shooter shoot))
            {
                shootCtrl = shoot;
                var p = GetPower();
                shootCtrl.UpdateShotPower(p);
                shootCtrl.StartShoot();
            }
        }
        else
        {
            shootCtrl.StartShoot();
        }

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("attack", false);
        }
    }

    public CharacterStatComponent GetCharacterStats()
    {
        return characterStats;
    }

    public HealthManager GetHealthManager()
    {
        return healthManager;
    }

    private void Frozen(CharacterStatComponent source, Vector3 pos)
    {
        if (checkCurState == EnemyStates.Frozen) return;
        if (isBoss) return;
        prevEnemyState = checkCurState;
        ChangeState(frozenState);
        DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 0f, 0);
    }

    private void UnFrozen(CharacterStatComponent source)
    {
        if (isBoss) return;
        ChangeState(EnemyStates.Idle);
        DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 1f, 0);

        switch (prevEnemyState)
        {
            case EnemyStates.Move:
                ChangeState(EnemyStates.Move);
                if (_path.isMinions)
                {
                    DoLoopCircle();
                }
                else
                {
                    if (lastPathIndex + 1 >= listPath.Count) lastPathIndex = 0;
                    var lastPathPoint = _pathData.points[lastPathIndex];
                    listPathLoop = new List<Vector3>();
                    listPointsLoop = new List<PointData>();
                    //Debug.Log($"_pathData.points.Count {_pathData.points.Count}");
                    listPathLoop.Add(lastPathPoint.position);
                    listPointsLoop.Add(lastPathPoint);

                    listPathLoop.Add(transform.position);
                    var curPointData = new PointData()
                    {
                        position = transform.position, index = lastPathPoint.index, realSpeed = lastPathPoint.realSpeed,
                        speed = lastPathPoint.speed
                    };
                    listPointsLoop.Add(curPointData);

                    var offset = new Vector3(0, 0, 0);
                    if (WaveManager.Instance != null) offset = WaveManager.Instance.GetPreviewPanelOffset();

                    for (var i = lastPathIndex + 1; i < listPath.Count; i++)
                    {
                        listPathLoop.Add(listPath[i]);
                        listPointsLoop.Add(_pathData.points[i]);
                    }

                    DOTween.To(() => doPathTween.timeScale, x => doPathTween.timeScale = x, 1f, 0);
                    for (int i = 0; i < listPointsLoop.Count; i++)
                    {
                        speedMove += listPointsLoop[i].speed;
                    }

                    Tween tween = base.transform
                        .DOPath(listPathLoop.ToArray(), speedMove, PathType.CatmullRom, PathMode.TopDown2D)
                        .SetEase(Ease.Linear);
                    tween.OnComplete(() =>
                    {
                        if (_pathData.isLoop)
                        {
                            DoLoopPath();
                        }
                        else
                        {
                            ToPosition(_waveData.formations);
                        }
                    });
                }

                break;
            case EnemyStates.Atk:
                if (curAttackPartern != null) Attack(curAttackPartern);
                break;
            case EnemyStates.Idle:
                ChangeState(EnemyStates.Idle);
                break;
            default:
                ChangeState(EnemyStates.Idle);
                break;
        }
        //DamageAfterFreeze(source);
    }

    private void DamageAfterFreeze(CharacterStatComponent source)
    {
        var damageResult = DamageCalculator.DamageCalculation(source, characterStats);
        //HitedEnemy(damageResult);
        healthManager.TakeDamage(damageResult.damageAmount, transform.position, source.alignmentProvider, damageResult);
    }

    public bool CheckDisarm()
    {
        return damageEffectManager != null && damageEffectManager.isDisarm;
    }

    public CharacterStatComponent GetOwner()
    {
        return characterStats;
    }

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        characterStats = characterStatComponent;
        // Debug.LogError("Enemy controller should not has owner");
    }

    public void OnHit(float power)
    {
        // var hp = _Hp;
        // HitEnemy(power);
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public bool IsHasValidPosition()
    {
        return true;
    }

    private UnityAction OnEndLife;
    private UnityAction<GameObject> OnEndLifeGO;

    public void RegisterOnStopSupply(UnityAction onStopSupply)
    {
        OnEndLife += onStopSupply;
    }

    public void UnRegisterOnStopSupply(UnityAction onStopSupply)
    {
        OnEndLife -= onStopSupply;
    }

    public void RegisterOnEndLife(UnityAction<GameObject> onEndLife)
    {
        OnEndLifeGO += onEndLife;
    }

    public void UnRegisterOnEndLife(UnityAction<GameObject> onEndLife)
    {
        OnEndLifeGO -= onEndLife;
    }


    private List<TargetMarkInfo> _markInfos = new();
    private List<int> channelMark = new();

    public void MarkTarget(int chanel, object source)
    {
        // Debug.Log($"{GetInstanceID()} Request Target By {(source as MonoBehaviour)?.GetInstanceID() ?? source} {chanel} ");
        if (_markInfos.FirstOrDefault(x => x.source == source) != null)
        {
            return;
        }

        _markInfos.Add(new TargetMarkInfo()
        {
            channel = chanel,
            source = source
        });
        if (!channelMark.Contains(chanel))
        {
            channelMark.Add(chanel);
        }
    }

    public void UnMarkTarget(object source)
    {
        // Debug.Log($"{GetInstanceID()} Request Target Remove By {(source as MonoBehaviour)?.GetInstanceID() ?? source} ");
        _markInfos.RemoveAll(x => x.source == source);
        channelMark = _markInfos.Select(x => x.channel).Distinct().ToList();
    }

    public List<TargetMarkInfo> GetCurrentMarkInfos()
    {
        return _markInfos;
    }

    public bool IsMarkByChannel(int channel)
    {
        return channelMark.IndexOf(channel) >= 0;
    }

    public float GetRadius()
    {
        var collider = GetComponent<Collider2D>();
        if (collider is CircleCollider2D ccd)
        {
            return ccd.radius;
        }
        else if (collider is BoxCollider2D bcd)
        {
            return bcd.size.x;
        }

        return 0f;
    }
}


[System.Serializable]
public struct EnemyDieEvent
{
    public EnemyController enemy;
}