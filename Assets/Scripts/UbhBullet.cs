using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MEC;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using StateMachine = Ilumisoft.VisualStateMachine.StateMachine;

public class UbhBullet : UbhMonoBehaviour, IBulletDealDamage, IDamager, IBullet
{
    public UbhBullet(IBulletTarget bulletTarget1)
    {
        _bulletTarget = bulletTarget1;
    }

    public bool isTest;

    [BoxGroup("Recycle")]
    [Header("Main Bullet for Main Recycle,require if Sub Bullet Part need trigger destroy bullet effect")]
    public UbhBullet mainBullet;

    [BoxGroup("Recycle")] [Header("Use for Sub Bullet avoid recycle")]
    public bool allowRecycle = true;

    public float dmgMultiply = 1f;
    public float power;
    private bool _isExists;

    public float Power
    {
        get { return power; }
        set
        {
            power = value;
            foreach (var bullet in _ubhBullets)
            {
                bullet.power = value;
            }

            foreach (var shot in _ubhBaseShots)
            {
                shot.damage = value;
            }
        }
    }

    public CharacterStatComponent owner;
    public bool _Shooting { get; private set; }

    public int bulletLife = 1;
    private int _originBulletLife;

    private int OriginBulletLife
    {
        get
        {
            if (_originBulletLife == 0)
            {
                _originBulletLife = bulletLife;
            }

            return _originBulletLife;
        }
    }

    public bool noLife = false;
    public bool noRecycleLifeZero = false;

    #region callback event

    public UnityAction OnShot;
    public UnityAction OnEndLife;
    public UnityAction OnLifeHealthBelowZero;
    public UnityAction OnFinishTravel;
    public UnityAction<Vector3> OnAttack;
    public UnityAction<string> bulletCustomEvent;
    public UnityAction<IBulletTarget> OnBulletHitTargetBefore;
    public UnityAction<IBulletTarget> OnBulletHitTargetAfter;

    #endregion

    private bool _isBulletPart; //caching check bullet it not part of other bullet prefab

    public StateMachine stateMachine;

    [ValidateInput("CheckColliderDots", "Damage Over Time Should config collider to show more precise impact",
        InfoMessageType.Warning)]
    [BoxGroup("Damage")]
    public bool isDamageOverTime = false;

    [BoxGroup("Damage")] [Header("Delay Between apply Dot Damage")]
    public float dotDamageDelay = 0.5f;

    [BoxGroup("Damage")] [Header("Only Deal Damage First Target Touch")]
    public bool singleTarget = false;

    [BoxGroup("Damage")] [ShowIf("@singleTarget")]
    public bool singleTargetResetOnExit = false;

    [BoxGroup("Damage")] public bool useFrameDamage;
    public bool IsDamageFrameMode => useFrameDamage;

    [BoxGroup("Damage")] [Header("Time Damage By Frame,0 mean not count")] [ShowIf("@IsDamageFrameMode")]
    public int numberFrameDamage = 3;

    [BoxGroup("Damage")]
    [Header("Start Count Frame When Enable, if false manual call method on/off")]
    [ShowIf("@IsDamageFrameMode")]
    public bool frameDamageWhenEnable = true;

    [BoxGroup("Damage")] [Header("Auto Recycle When Frame Damage Done")] [ShowIf("@IsDamageFrameMode")]
    public bool recycleFrameDamageDone = false;

    [ValidateInput("RequireIfDamageOnExit", "Damage On Exit Required Config Collider", InfoMessageType.Error)]
    [BoxGroup("Damage")]
    public bool damageOnExit;

    [BoxGroup("Damage")] [Header("Disable Damage Impact, Still Apply Effect")]
    public bool nonDamageImpact;

    [FormerlySerializedAs("collider2DDot")] [Header("Collider Require for some damage calculate")] [BoxGroup("Damage")]
    public Collider2D colliderDamage;

    [Header("Can be destroy by effect")] [BoxGroup("Damage")]
    public bool cannotBeDestroy;

    [Header("Custom deal damage or not")] [BoxGroup("Damage")] [SerializeReference]
    public IBulletDamageCtrl damageCtrl;


    private void OnDamageOnExitChanged()
    {
        SendMessage("OnValidate", null, SendMessageOptions.DontRequireReceiver);
    }

    //validate input collider damage when config damage on exit
    private bool RequireIfDamageOnExit(bool dmgOnExit)
    {
        if (dmgOnExit && colliderDamage == null) return false;
        return true;
    }

    //validate input collider damage when config damage over time
    private bool CheckColliderDots(bool isDots)
    {
        if (isDots && colliderDamage == null) return false;
        return true;
    }


    private bool _isDealDamage = true;
    private float _cooldownDamage = 0.1f;

    private IBulletTarget _lockTarget;

    private IBulletTarget LockTarget
    {
        set { _lockTarget = value; }
        get { return _lockTarget; }
    }

    public void RaiseOnAttack()
    {
        RaiseOnAttack(transform.position);
    }

    public void RaiseOnAttack(Vector3 pos)
    {
        OnAttack?.Invoke(pos);
        RaiseEventCustomOnAttack(pos);
    }

    public void RaiseEventCustomOnAttack(Vector3 pos)
    {
        RaiseCustomEvent("attack");
    }

    public void RaiseCustomEvent(string eventName)
    {
        bulletCustomEvent?.Invoke(eventName);
    }


    private List<UbhBullet> _ubhBullets = new();
    private List<UbhBaseShot> _ubhBaseShots = new();
    private List<UbhShotCtrl> _shotCtrls = new();
    private CharacterStatComponent _originOwner;
    private bool _isInit;

    private void Awake()
    {
        Init();
    }


    private void Init()
    {
        if (_isInit) return;
        _isExists = true;
        _originOwner = owner;
        _isBulletPart = transform.parent != null && transform.parent.GetComponentInParent<UbhBullet>() != null;
        if (_isBulletPart && !allowRecycle)
        {
            mainBullet = null; //not recycle main bullet should null
        }

        _ubhBullets = GetComponentsInChildren<UbhBullet>(true).Where(x => x != this).ToList();
        _ubhBaseShots = GetComponentsInChildren<UbhBaseShot>(true).ToList();
        _shotCtrls = GetComponentsInChildren<UbhShotCtrl>(true).ToList();
        _originBulletLife = bulletLife;
        _originBulletMoveCtrl = bulletMoveCtrl;
        _isInit = true;
    }

    private void OnDestroy()
    {
        _isExists = false;
    }

    public TrailRenderer trail;
    public TrailRenderer[] trails;
    public event Action bulletStartMove;
    private bool _isEnable;
    private float timeEnable;

    protected void OnEnable()
    {
        timeEnable = Time.time;
        bulletMoveCtrl = _originBulletMoveCtrl;
        if (damageCtrl != null)
        {
            damageCtrl.OnActive(this);
        }

        _isEnable = true;
        LockTarget = null;

        trail = GetComponentInChildren<TrailRenderer>();
        trails = GetComponentsInChildren<TrailRenderer>();
        _isDealDamage = !IsDamageFrameMode || (IsDamageFrameMode && frameDamageWhenEnable);
        if (IsDamageFrameMode && frameDamageWhenEnable)
        {
            StartFrameDamage();
        }
    }

    protected virtual void OnDisable()
    {
        if (owner != null)
        {
            owner.UnRegisterOnEndLife(RecycleByOwnerEndLife);
            owner = _originOwner;
        }

        if (damageCtrl != null)
        {
            damageCtrl.OnDeActive();
        }

        if (!_isBulletPart)
        {
            if (allowRecycle && GameServiceManager.Instance.isPlaying) //try recycle bullet to parent pool
            {
                UbhSingletonMonoBehavior<UbhObjectPool>.Instance.TryReparent(gameObject);
                // Timing.CallDelayed(0f, Segment.EndOfFrame, () =>
                // {
                //     if (!gameObject.activeInHierarchy)
                //     {
                //     }
                // });
            }

            //not reset bullet sub part
            transform.ResetPosition();
            transform.ResetRotation();
        }

        _isEnable = false;
        StopIEDotDamage();
        RaiseCustomEvent("endLife");
        bulletMoveCtrl?.OnDisable();
        OnEndLife?.Invoke();
        AutoRemoveBulletBehavior();
        StopAllCoroutines();
        _Shooting = false;
        // LockTarget = null; 
        ResetState();
        ClearTrackingDamage();
    }

    public UnityAction OnMemoryBulletChanged;

    private void ClearTrackingDamage()
    {
        _memoryBulletNews.Clear();
        _memoryRemoveTargets.Clear();
        _memoryBulletTargets.Clear();
        dictMemoryBulletTargets.Clear();
        OnMemoryBulletChanged?.Invoke();
    }


    private void LoadOwner()
    {
        if (owner == null)
        {
            // var statsCompAgent = GetComponent<CharacterStatComponentAgent>();
            // if (statsCompAgent)
            // {
            //     statsCompAgent.SetParent(owner);
            //     owner = statsCompAgent;
            // }
        }
    }

    public CharacterStatComponent GetOwner()
    {
        LoadOwner();
        return owner;
    }

    private void RecycleByOwnerEndLife()
    {
        Recycle();
    }

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        if (owner != null)
        {
            owner.UnRegisterOnEndLife(RecycleByOwnerEndLife);
        }

        LoadOwner();
        if (owner == characterStatComponent) return;
        if (owner != null && owner is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            owner = characterStatComponent;
            Init();
            foreach (var bullet in _ubhBullets)
            {
                bullet.SetOwner(GetOwner());
            }

            foreach (var shot in _shotCtrls)
            {
                shot.SetOwner(GetOwner());
            }

            foreach (var shot in _ubhBaseShots)
            {
                shot.SetOwner(GetOwner());
            }
        }

        if (owner != null)
        {
            owner.RegisterOnEndLife(RecycleByOwnerEndLife);
        }
    }

    public void ResetState()
    {
        bulletLife = OriginBulletLife;
        OnShot = null;
    }

    #region bullet move

    protected Coroutine _moveCoroutine;

    public void StopMove()
    {
        if (rigidbody2D != null)
        {
            rigidbody2D.velocity = Vector2.zero;
            rigidbody2D.angularVelocity = 0f;
        }

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
        }
    }

    public void Shot(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
        float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
        float resumeTime, UbhUtil.AXIS axisMove)
    {
        if (!_Shooting)
        {
            _Shooting = true;
            bulletStartMove?.Invoke();
            if (trail != null) trail.Clear();
            for (var i = 0; i < trails.Length; i++)
            {
                trails[i].Clear();
            }

            _moveCoroutine = StartCoroutine(MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget,
                homingAngleSpeed,
                wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove));
        }
    }

    public virtual IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
        Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
        bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
    {
        OnShot?.Invoke();
        bulletMoveCtrl?.OnEnable(this);
        if (bulletMoveCtrl != null && !bulletMoveCtrl.OnStartMove(speed, angle, accelSpeed, accelTurn, homing,
                homingTarget, homingAngleSpeed,
                wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove))
        {
            _moveCoroutine = null;
            yield break;
        }

        if (axisMove == UbhUtil.AXIS.X_AND_Z)
        {
            base.transform.SetEulerAnglesY(0f - angle);
        }
        else
        {
            base.transform.SetEulerAnglesZ(angle);
        }


        float selfFrameCnt = 0f;
        float selfTimeCount = 0f;
        while (true)
        {
            if (homing)
            {
                if (homingTarget != null && 0f < homingAngleSpeed)
                {
                    float angleFromTwoPosition =
                        UbhUtil.GetAngleFromTwoPosition(base.transform, homingTarget, axisMove);
                    float current;
                    if (axisMove == UbhUtil.AXIS.X_AND_Z)
                    {
                        Vector3 eulerAngles = base.transform.eulerAngles;
                        current = 0f - eulerAngles.y;
                    }
                    else
                    {
                        Vector3 eulerAngles2 = base.transform.eulerAngles;
                        current = eulerAngles2.z;
                    }

                    float num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition,
                        UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * homingAngleSpeed);
                    if (axisMove == UbhUtil.AXIS.X_AND_Z)
                    {
                        base.transform.SetEulerAnglesY(0f - num);
                    }
                    else
                    {
                        base.transform.SetEulerAnglesZ(num);
                    }
                }
            }
            else if (wave)
            {
                angle += accelTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                if (0f < waveSpeed && 0f < waveRangeSize)
                {
                    float num2 = angle - waveRangeSize / 2f * Mathf.Sin(selfFrameCnt * waveSpeed / 100f);
                    if (axisMove == UbhUtil.AXIS.X_AND_Z)
                    {
                        base.transform.SetEulerAnglesY(0f - num2);
                    }
                    else
                    {
                        base.transform.SetEulerAnglesZ(num2);
                    }
                }

                selfFrameCnt += 1f;
            }
            else
            {
                float num3 = accelTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                if (axisMove == UbhUtil.AXIS.X_AND_Z)
                {
                    base.transform.AddEulerAnglesY(0f - num3);
                }
                else
                {
                    base.transform.AddEulerAnglesZ(num3);
                }
            }

            speed += accelSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            if (axisMove == UbhUtil.AXIS.X_AND_Z)
            {
                base.transform.position += base.transform.forward.normalized *
                                           (speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
            }
            else if (PlaneController.Instance != null && base.gameObject.tag.Equals("PlayerBullet") &&
                     PlaneController.Instance.isAim)
            {
                GameObject gameObject = GameObject.FindGameObjectWithTag("Enemy");
                if (gameObject != null)
                {
                    // base.transform.DOLocalRotate(
                    //     new Vector3(0f, 0f, TinhGoc(base.transform.position, gameObject.transform.position) + 90f),
                    //     Time.deltaTime);
                    base.transform.position = Vector3.Lerp(base.transform.position, gameObject.transform.position,
                        7.5f / Vector3.Distance(base.transform.position, gameObject.transform.position) *
                        UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }
                else
                {
                    base.transform.position += base.transform.up.normalized *
                                               (speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }
            }
            else
            {
                base.transform.position += base.transform.up.normalized *
                                           (speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
            }

            yield return 0;
            selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
            {
                for (;
                     pauseTime <= selfTimeCount && selfTimeCount < resumeTime;
                     selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
                {
                    yield return 0;
                }
            }
        }
    }

    public float TinhGoc(Vector2 vec2, Vector2 vec1)
    {
        Vector2 to = vec2 - vec1;
        float num = (!(vec2.y < vec1.y)) ? 1f : (-1f);
        return Vector2.Angle(Vector2.right, to) * num;
    }

    #endregion

    #region custom move

    [SerializeReference] public IBulletMoveCtrl bulletMoveCtrl;
    private IBulletMoveCtrl _originBulletMoveCtrl;

    #endregion

    #region deal damage

    private object _agentSource;

    public void SetAgentSource(object source)
    {
        _agentSource = source;
    }

    public bool IsAgentSource => _agentSource != null;

    public void ClearAgentSource(object source)
    {
        if (_agentSource == source)
        {
            _agentSource = null;
        }
    }

    public void HitTargetBefore(IBulletTarget bulletTarget)
    {
        if (bulletTarget == null) return;
        if (singleTarget)
        {
            LockTarget = bulletTarget;
        }

        OnBulletHitTargetBefore?.Invoke(bulletTarget);
    }

    private bool _offCheckDmgExit = false;

    public bool IsCanHit(IBulletTarget damageCollider)
    {
        if (!gameObject.activeInHierarchy) return false;
        if (damageCtrl != null && !damageCtrl.IsCanHit(damageCollider)) return false;
        if (damageOnExit)
        {
            if (_offCheckDmgExit)
            {
                _offCheckDmgExit = false;
            }
            else
            {
                return false;
            }
        }

        if (singleTarget && LockTarget != null && LockTarget != damageCollider) //single target damage mode
        {
            return false;
        }


        ForgetMemoryRemoveTarget(damageCollider);

        return _isDealDamage && !_memoryBulletNews.Contains(damageCollider); //on off deal damage
    }

    public DamageCalculator.DamageResult VerifyDamage(DamageCalculator.DamageResult damageResult,IBulletTarget bulletTarget)
    {
        if (bulletBehaviors != null)
        {
            foreach (var b in bulletBehaviors)
            {
                damageResult = (b as IBulletCustomDamageEnemy)?.ModifyDamage(damageResult ,bulletTarget) ?? damageResult;
            }
        }

        return damageResult;
    }

    private bool ForgetMemoryRemoveTarget(IBulletTarget target)
    {
        var rs = _memoryRemoveTargets.RemoveAll(x => x == null || x == target);
        if (rs > 0)
        {
            OnMemoryBulletChanged?.Invoke();
            return true;
        }

        return false;
    }

    public void HitTarget(IBulletTarget bulletTarget)
    {
        if (bulletTarget == null) return;

        bool delayRemoveForCooldown = false;
        //memory target first impact, and keep track to cooldown deal damage
        if (!_memoryBulletNews.Contains(bulletTarget))
        {
            _memoryBulletNews.Add(bulletTarget);
            //only dealdamage if first collision
            DealDamageTarget(bulletTarget);
            //cooldown damage on impact
            delayRemoveForCooldown = true;
        }

        //if return after remove so reset tracking remove
        ForgetMemoryRemoveTarget(bulletTarget);


        //deal damage once when impact
        if (isDamageOverTime)
        {
            //try start coroutine dot
            StartDotDamage(bulletTarget);
        }

        if (!DeductLife(1))
        {
            if (delayRemoveForCooldown && gameObject.activeInHierarchy)
            {
                StartCoroutine(DelayAction(_cooldownDamage, () =>
                {
                    //allow deal damage again
                    _memoryBulletNews.Remove(bulletTarget);
                }));
            }
        }
    }

    public bool IsCanDestroyByEffect()
    {
        if (mainBullet != null)
        {
            return mainBullet.IsCanDestroyByEffect();
        }

        return !cannotBeDestroy && !noLife && !isDamageOverTime && !_isBulletPart;
    }

    public bool DeductLife(int amount)
    {
        if (mainBullet != null)
        {
            return mainBullet.DeductLife(amount);
        }

        bulletLife -= amount;
        if (noLife || isDamageOverTime) bulletLife = 1;
        if (bulletLife <= 0)
        {
            if (!noRecycleLifeZero)
            {
                Recycle();
            }

            OnLifeHealthBelowZero?.Invoke();
            return true; //true end life
        }

        return false;
    }

    private IEnumerator DelayAction(float delay, UnityAction action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

    public bool IsDmgOnImpact(IBulletTarget target)
    {
        return !_memoryBulletNews.Contains(target) //cooldown damage
               && !dictMemoryBulletTargets.ContainsKey(target)
               && (damageCtrl == null || damageCtrl.IsDmgOnImpact(target))
               && !nonDamageImpact
            ; //in affect by damage over time
    }

    public void StartFrameDamage()
    {
        _isDealDamage = true;
        StartCoroutine(IEFrameDamage());
    }

    public void EndFrameDamage()
    {
        _isDealDamage = false;
        if (recycleFrameDamageDone)
        {
            Recycle();
        }
    }

    private IEnumerator IEFrameDamage()
    {
        // yield return new WaitForFixedUpdate();//wait 1 frame for start
        for (int i = 0; i < numberFrameDamage; i++)
        {
            yield return new WaitForFixedUpdate(); //wait frames
        }

        // yield return new WaitForFixedUpdate(); //wait 1 frame for calculate
        EndFrameDamage();
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (damageOnExit)
        {
            if (other.TryGetComponent<DamageCollider>(out var damageCollider) &&
                (colliderDamage))
            {
                _offCheckDmgExit = true;
                damageCollider.ManualTriggerEnter(colliderDamage, false);
            }
        }

        foreach (var target in other.GetComponentsInChildren<IBulletTarget>())
        {
            if (singleTarget && singleTargetResetOnExit && LockTarget == target)
            {
                LockTarget = null;
            }

            if (!_memoryRemoveTargets.Contains(target))
            {
                //memory target exit
                _memoryRemoveTargets.Add(target);
            }
        }

        OnMemoryBulletChanged?.Invoke();
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        bool forget = false;
        foreach (var target in other.GetComponentsInChildren<IBulletTarget>())
        {
            forget = ForgetMemoryRemoveTarget(target);
        }

        /*if (!forget)
        {
            if (other.TryGetComponent<IBulletTarget>(out var bulletTarget))
            {
                if (IsCanHit(bulletTarget))
                {

                    if (isDamageOverTime && !dictMemoryBulletTargets.Keys.Contains(bulletTarget))
                    {
                        Debug.Log($"Detect target {((MonoBehaviour)bulletTarget).GetInstanceID()} lost");
                        HitTarget(bulletTarget);
                    }
                }
            }
        }*/
    }

    public DamageCalculator.DamageResult VerifyDamage(DamageCalculator.DamageResult damageResult)
    {
        throw new NotImplementedException();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
    }

    private void DealDamageTarget(IBulletTarget bulletTarget, bool isOverTime = false)
    {
        RaiseCustomEvent("hit");
        //normal deal damage already calculate on collider
        if (isOverTime)
        {
            var charStats = (bulletTarget as MonoBehaviour)?.GetComponent<CharacterStatComponent>();
            if (charStats != null)
            {
                var damageResult = DamageCalculator.DamageCalculation(owner, charStats);
                if (bulletBehaviors != null)
                {
                    foreach (var b in bulletBehaviors)
                    {
                        damageResult = (b as IBulletCustomDamageEnemy)?.ModifyDamage(damageResult, _bulletTarget) ?? damageResult;
                    }
                }

                var healthManager = charStats.GetComponent<HealthManager>();
                if (healthManager != null)
                {
                    healthManager.TakeDamage(damageResult.damageAmount,
                        colliderDamage != null
                            ? colliderDamage.ClosestPoint(charStats.transform.position)
                            : charStats.transform.position, owner.alignmentProvider,
                        damageResult);
                }
                // var enemyDmgEffect = hit.collider.GetComponent<DamageEffectManager>();
            }
        }


        var mono = bulletTarget as MonoBehaviour;
        if (mono != null)
        {
            if (mono is IArea area)
            {
                // Debug.DrawLine(transform.position,area.GetCollider().ClosestPoint(transform.position),Color.red,1f);
                // Debug.Log($"Play Fx at {area.GetCollider().ClosestPoint(transform.position)}");
                RaiseOnAttack(area.GetCollider().ClosestPoint(transform.position));
            }
            else
            {
                RaiseOnAttack(mono.transform.position);
            }
        }

        OnBulletHitTargetAfter?.Invoke(bulletTarget);
    }

    public List<IBulletTarget> _memoryBulletTargets = new();
    public Dictionary<IBulletTarget, float> dictMemoryBulletTargets = new();
    public List<IBulletTarget> _memoryBulletNews = new();
    public List<IBulletTarget> _memoryRemoveTargets = new();
    private Coroutine _corouDotDamage;

    private void StartDotDamage(IBulletTarget bulletTarget)
    {
        if (!gameObject.activeInHierarchy)
        {
            return;
        }

        if (singleTarget && LockTarget != null && LockTarget != bulletTarget)
        {
            // Debug.Log("Single Target Bullet Return");
            return;
        }

        // if (_memoryBulletTargets.IndexOf(bulletTarget) >= 0)
        if (dictMemoryBulletTargets.Keys.Contains(bulletTarget))
        {
            return;
        }

        // Debug.DrawLine(transform.position, ((bulletTarget as EnemyController).transform.position), Color.green, 5f);
        dictMemoryBulletTargets.Add(bulletTarget, dotDamageDelay);
        OnMemoryBulletChanged?.Invoke();


        bulletTarget.RegisterOnEndLife(OnTargetEndLife);
        if (_corouDotDamage == null && gameObject.activeInHierarchy)
        {
            _corouDotDamage = StartCoroutine(IEDotDamage());
        }
    }

    private void RemoveTargetDotDamage(IBulletTarget bulletTarget)
    {
        bulletTarget.UnRegisterOnEndLife(OnTargetEndLife);

        _memoryBulletTargets.RemoveAll(x => x == bulletTarget);
        dictMemoryBulletTargets.Remove(bulletTarget);
        if (bulletBehaviors != null)
        {
            foreach (var b in bulletBehaviors)
            {
                (b as IBulletCustomDamageEnemy)?.OnForgetTarget(bulletTarget);
            }
        }

        OnMemoryBulletChanged?.Invoke();
    }

    private void OnTargetEndLife(GameObject go)
    {
        RemoveTargetDotDamage(go.GetComponent<IBulletTarget>());
    }

    private void StopIEDotDamage()
    {
        if (_corouDotDamage != null)
        {
            _memoryBulletTargets.Clear();
            OnMemoryBulletChanged?.Invoke();
            _memoryRemoveTargets.Clear();
            StopCoroutine(_corouDotDamage);
            _corouDotDamage = null;
        }
    }

    private IEnumerator IEDotDamage()
    {
        // var step = 0.02f;
        var step = Time.fixedDeltaTime;
        // var wait = new WaitForSeconds(step);
        var wait = new WaitForFixedUpdate();
        var memoryRemove = new List<IBulletTarget>();
        while (dictMemoryBulletTargets.Count > 0)
        {
            foreach (var k in dictMemoryBulletTargets.Keys.ToList())
            {
                dictMemoryBulletTargets[k] -= step;
                if (dictMemoryBulletTargets[k] <= 0f)
                {
                    // Debug.Log($"Hit Dot Should hit");
                    //target already exit when need deal damage
                    if (_memoryRemoveTargets.Contains(k))
                    {
                        memoryRemove.Add(k);
                    }
                    else
                    {
                        DealDamageTarget(k, true);
                        dictMemoryBulletTargets[k] = dotDamageDelay;
                    }
                }
            }

            if (memoryRemove.Count > 0)
            {
                for (int i = memoryRemove.Count - 1; i >= 0; i--)
                {
                    if (memoryRemove.Count > i)
                    {
                        RemoveTargetDotDamage(memoryRemove[i]);
                        ForgetMemoryRemoveTarget(memoryRemove[i]);
                        // _memoryBulletTargets.RemoveAt(_memoryRemoveTargets[i]);
                    }
                }

                memoryRemove.Clear();
            }


            yield return wait;
        }

        StopIEDotDamage();
    }

    #endregion

    /// <summary>
    /// set owner of bullet for new bullet spawn
    /// </summary>
    /// <param name="subSpawn"></param>
    public void OnSubBulletSpawn(GameObject subSpawn)
    {
        if (subSpawn.TryGetComponent<UbhBullet>(out var bullet))
        {
            bullet.SetOwner(GetOwner());
        }


        if (subSpawn.TryGetComponent<UbhShotCtrl>(out var shotCtrl))
        {
            shotCtrl.SetOwner(GetOwner());
        }

        if (subSpawn.TryGetComponent<DealDamageAgentBulletRuntime>(out var ddAgent))
        {
            ddAgent.SetBullet(this);
        }
    }


    /// <summary>
    /// add custom bullet behavior
    /// </summary>

    #region bullet behavior extends

    public List<IBulletBehavior> bulletBehaviors = new();

    public void AddBulletBehavior(IBulletBehavior bulletBehavior)
    {
        bulletBehavior.Init(this);
        bulletBehaviors.Add(bulletBehavior);
        bulletBehavior.Active();
    }

    public void RemoveBulletBehavior(IBulletBehavior bulletBehavior)
    {
        bulletBehaviors.Remove(bulletBehavior);
    }

    private void ActiveAllBehavior()
    {
        foreach (var b in bulletBehaviors)
        {
            b.Active();
        }
    }

    private void DeActiveAllBehavior()
    {
        foreach (var b in bulletBehaviors)
        {
            b.DeActive();
        }
    }

    private void AutoRemoveBulletBehavior()
    {
        foreach (var b in bulletBehaviors.Where(x => x.IsAutoDestroy()))
        {
            b.DeActive();
            b.OnDestroy();
        }

        bulletBehaviors.RemoveAll(x => x.IsAutoDestroy());
    }

    #endregion


    #region bullet destroy - recycle

    public void SetDestroyDelay(float timeDone)
    {
        if (!allowRecycle) return;
        StartCoroutine(DelayRecycle(timeDone));
    }

    public void SetAutoRelease(float timeDone)
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(DelayRecycle(timeDone));
    }

    private IEnumerator DelayRecycle(float time)
    {
        yield return new WaitForSeconds(time);
        UbhObjectPool.ReleaseGameObjectProxy(gameObject);
    }

    public void Recycle()
    {
        Recycle(false);
    }

    public void Recycle(bool force)
    {
        if (!_isExists) return;
        if (!allowRecycle && !force) return;
//         if (!_isEnable || !gameObject.activeInHierarchy)
//         {
// #if UNITY_EDITOR
//             Debug.LogWarning("Call Bullet Recycle but bullet not active");
// #endif
//             return;
//         }

        GameObject mainRecycle = mainBullet != null ? mainBullet.gameObject : gameObject;

        if (ObjectPool.IsGOFreeSpawn(mainRecycle))
        {
            mainRecycle.Recycle();
            return;
        }

        UbhObjectPool.ReleaseGameObjectProxy(mainRecycle);
    }

    #endregion

    public void ChangeBulletLifeThisLife(int newLife)
    {
        OnShot += () => { bulletLife = newLife; };
    }

    private UbhBaseShot _baseShot;
    private IBulletTarget _bulletTarget;
    public UbhBaseShot SourceShot => _baseShot;

    /// <summary>
    /// call before shot for bullet get info if need
    /// </summary>
    /// <param name="ubhBaseShot"></param>
    public virtual void SetShot(UbhBaseShot ubhBaseShot)
    {
        _baseShot = ubhBaseShot;
    }

    #region state machine

    public void TryEnterStateAim()
    {
        if (stateMachine == null) return;
        stateMachine.TriggerByState("Aim");
    }

    public void TryEnterAttack()
    {
        if (stateMachine == null) return;
        stateMachine.TriggerByState("Attack");
    }

    public void RestartStateMachine()
    {
        if (stateMachine == null) return;
        stateMachine.Restart();
    }

    #endregion

    public bool IsCanRecycle()
    {
        return !_isBulletPart && allowRecycle;
    }


    public void ChangeBulletMoveCtrl(IBulletMoveCtrl newBulletMoveCtrl)
    {
        if (bulletMoveCtrl != null)
        {
            bulletMoveCtrl.OnDisable();
        }

        bulletMoveCtrl = newBulletMoveCtrl;
    }

    public void SetLockTarget(IBulletTarget lockTarget)
    {
        _lockTarget = lockTarget;
    }
}