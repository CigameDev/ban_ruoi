using System;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ilumisoft.VisualStateMachine;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using Object = System.Object;
using Random = UnityEngine.Random;

public class UbhBullet : UbhMonoBehaviour, IBulletDealDamage, IDamager
{
    public UbhBullet mainBullet;
    public bool allowRecycle = true;
    public float dmgMultiply = 1f;
    public float power;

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

    public Func<IBulletTarget, UbhBullet, bool> onBulletHit;
	public CharacterStatComponent owner;
    public bool _Shooting { get; private set; }
    
    public int bulletLife = 1;
    private int _originBulletLife;
    public bool noLife = false;
    public UnityAction OnShot;
    public UnityAction OnEndLife;
    public UnityAction OnFinishTravel;
    public UnityAction OnAttack;
    public UnityAction<string> bulletCustomEvent;
    public UnityAction<IBulletTarget> OnBulletHitTargetBefore;
    public UnityAction<IBulletTarget> OnBulletHitTargetAfter;
    public StateMachine stateMachine;
    public bool isDamageOverTime = false;
    public float dotDamageDelay = 0.5f;


    public void RaiseOnAttack()
    {
        OnAttack?.Invoke();
    }

    public void RaiseCustomEvent(string eventName)
    {
        bulletCustomEvent?.Invoke(eventName);
    }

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

    private List<UbhBullet> _ubhBullets = new();
    private List<UbhBaseShot> _ubhBaseShots = new();

    private void Awake()
    {
        _ubhBullets = GetComponentsInChildren<UbhBullet>().ToList();
        _ubhBaseShots = GetComponentsInChildren<UbhBaseShot>().ToList();
        _originBulletLife = bulletLife;
    }
	public TrailRenderer trail;
	public TrailRenderer[] trails;
	public event Action bulletStartMove;

    protected void OnEnable()
    {
		trail = GetComponentInChildren<TrailRenderer>();
		trails = GetComponentsInChildren<TrailRenderer>();
    }

    protected virtual void OnDisable()
    {
        StopCorouDotDamage();
        RaiseCustomEvent("endLife");
        OnEndLife?.Invoke();
        AutoRemoveBulletBehavior();
        StopAllCoroutines();
        transform.ResetPosition();
        transform.ResetRotation();
        _Shooting = false;
        ResetState();
    }
    public void SetOwner(CharacterStatComponent _owner)
    {
		owner = _owner;
    }
    public void ResetState()
    {
        bulletLife = OriginBulletLife;
        OnShot = null;
        onBulletHit = null;
    }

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
			for(var i = 0; i < trails.Length; i++)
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
            else if (base.gameObject.tag.Equals("PlayerBullet") && PlaneController.Instance.isAim)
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

    public void HitTarget(IBulletTarget bulletTarget)
    {
        if (bulletTarget == null) return;
        RaiseCustomEvent("hit");
        bulletLife--;
        if (isDamageOverTime)
        {
            StartDotDamage(bulletTarget);
        }
        else
        {
            DealDamageTarget(bulletTarget);
        }

        if (noLife) bulletLife = 1;
        if (bulletLife <= 0)
        {
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(gameObject);
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        foreach (var target in other.GetComponentsInChildren<IBulletTarget>())
        {
            var indexTarget = _memoryBulletTargets.IndexOf(target);
            if (indexTarget >= 0)
            {
                _memoryRemoveTargets.Add(indexTarget);
            }
        }
    }

    private void DealDamageTarget(IBulletTarget bulletTarget, bool isOverTime = false)
    {
        if (bulletTarget == null) return;
        OnBulletHitTargetBefore?.Invoke(bulletTarget);
        // Debug.Log(
        //     $"Deal Damage on {(bulletTarget as EnemyController)?.GetInstanceID()} Over Time: {isOverTime} Damage: {power * dmgMultiply}");
        if (onBulletHit != null)
        {
            if (onBulletHit.Invoke(bulletTarget, this))
            {
                bulletTarget.OnHit(Power * dmgMultiply);
            }
        }
        else
        {
            bulletTarget.OnHit(Power * dmgMultiply);
        }

        OnBulletHitTargetAfter?.Invoke(bulletTarget);
    }

    public List<IBulletTarget> _memoryBulletTargets = new();
    private List<int> _memoryRemoveTargets = new();
    private Coroutine _corouDotDamage;

    private void StartDotDamage(IBulletTarget bulletTarget)
    {
        if (_memoryBulletTargets.IndexOf(bulletTarget) >= 0)
        {
            return;
        }

        Debug.DrawLine(transform.position, ((bulletTarget as EnemyController).transform.position), Color.green, 5f);
        _memoryBulletTargets.Add(bulletTarget);

        // Debug.Log(
        //     $"Debug DamageOverTime {GetInstanceID()} Add {_memoryBulletTargets?.Count ?? 0} {(bulletTarget as EnemyController)?.GetInstanceID()}");
        bulletTarget.RegisterOnEndLife(OnTargetEndLife);
        if (_corouDotDamage == null)
        {
            _corouDotDamage = StartCoroutine(CorouDotDamage());
        }
    }

    private void RemoveTargetDotDamage(IBulletTarget bulletTarget)
    {
        var indexTarget = _memoryBulletTargets.FindIndex(x => x == bulletTarget);
        if (indexTarget >= 0)
        {
            bulletTarget.UnRegisterOnEndLife(OnTargetEndLife);
            _memoryBulletTargets.RemoveAt(indexTarget);
        }
    }

    private void OnTargetEndLife(GameObject go)
    {
        RemoveTargetDotDamage(go.GetComponent<IBulletTarget>());
    }

    private void StopCorouDotDamage()
    {
        if (_corouDotDamage != null)
        {
            _memoryBulletTargets.Clear();
            _memoryRemoveTargets.Clear();
            StopCoroutine(_corouDotDamage);
            _corouDotDamage = null;
        }
    }

    private IEnumerator CorouDotDamage()
    {
        var wait = new WaitForSeconds(dotDamageDelay);
        while (_memoryBulletTargets.Count > 0)
        {
            for (int i = 0; i < _memoryBulletTargets.Count; i++)
            {
                if (_memoryBulletTargets[i] != null)
                {
                    // Debug.Log($"Deal Damage on {(_memoryBulletTargets[i] as EnemyController)?.GetInstanceID()} Dots");
                    DealDamageTarget(_memoryBulletTargets[i], true);
                }
                else
                {
                    _memoryRemoveTargets.Add(i);
                }
            }

            _memoryRemoveTargets.Sort();
            for (int i = _memoryRemoveTargets.Count - 1; i >= 0; i--)
            {
                if (_memoryBulletTargets.Count > i)
                {
                    RemoveTargetDotDamage(_memoryBulletTargets[i]);
                    // _memoryBulletTargets.RemoveAt(_memoryRemoveTargets[i]);
                }
            }

            _memoryRemoveTargets.Clear();

            yield return wait;
        }

        StopCorouDotDamage();
    }

    public void OnSubBulletSpawn(GameObject subSpawn)
    {
        if (subSpawn.TryGetComponent<UbhBullet>(out var bullet))
        {
            bullet.Power = this.Power;
        }

        if (subSpawn.TryGetComponent<UbhShotCtrl>(out var shotCtrl))
        {
            shotCtrl.Power = this.Power;
        }
    }

    public void Recycle()
    {
        if (!allowRecycle) return;
        if (mainBullet != null)
        {
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(mainBullet.gameObject);
        }

        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(gameObject);
    }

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

    public interface IBulletBehavior
    {
        bool IsAutoDestroy();
        void Init(UbhBullet bullet);
        void Active();
        void DeActive();

        void OnDestroy();

        IBulletBehavior Clone();
    }

    [System.Serializable]
    public abstract class BaseBulletBehavior<T> : IBulletBehavior where T : BaseBulletBehavior<T>, new()
    {
        protected UbhBullet _bullet;
        public bool autoDestroy = true;

        public bool IsAutoDestroy()
        {
            return autoDestroy;
        }

        public virtual void Init(UbhBullet bullet)
        {
            _bullet = bullet;
        }

        public void Active()
        {
            OnActive();
        }

        protected abstract void OnActive();

        public void DeActive()
        {
            OnDeActive();
        }

        public virtual void OnDestroy()
        {
            //should clean if need when bullet get destroy
        }

        protected abstract void OnDeActive();

        public virtual IBulletBehavior Clone()
        {
            var clone = new T();
            clone.autoDestroy = autoDestroy;
            return clone;
        }
    }

    [System.Serializable]
    public class BulletSizeBiggerOverTime : BaseBulletBehavior<BulletSizeBiggerOverTime>
    {
        public ValueModified valueModified;
        [MinValue(0.02f)] public float timeApply = 1f;
        public Vector3 options = Vector3.one;

        [MinValue(0f)] public float maxValue;
        [MinValue(0f)] public float minValue;


        [MinValue(0f)] public float startValue = 1f;

        private Coroutine _coroutineBigger;


        protected override void OnActive()
        {
            _bullet.OnShot += OnBulletShot;
        }

        private void OnBulletShot()
        {
            _bullet.OnShot -= OnBulletShot;
            if (_coroutineBigger != null)
            {
                _bullet.StopCoroutine(_coroutineBigger);
            }

            _coroutineBigger = _bullet.StartCoroutine(MakeBulletBiggerOverTime());
        }

        private bool IsValueReachLimit(float currentValue, float changeValue, out float valueShouldBe)
        {
            valueShouldBe = currentValue;
            if (changeValue > 0 && currentValue >= maxValue)
            {
                valueShouldBe = maxValue;
                return true;
            }

            if (changeValue < 0 && currentValue <= minValue)
            {
                valueShouldBe = minValue;
                return true;
            }

            return false;
        }

        private void UpdateSize(float currentSize)
        {
            _bullet.transform.localScale = new Vector3(
                options.x == 0 ? _bullet.transform.localScale.x : (currentSize * options.x),
                options.y == 0 ? _bullet.transform.localScale.y : (currentSize * options.y),
                options.z == 0 ? _bullet.transform.localScale.z : (currentSize * options.z)
            );
        }

        public IEnumerator MakeBulletBiggerOverTime()
        {
            var wait = new WaitForSeconds(timeApply);
            var currentSize = startValue;
            var amountIncrease = valueModified.GetValue(startValue);
            // _bullet.transform.localScale = Vector3.one * currentSize;
            UpdateSize(currentSize);
            if (IsValueReachLimit(currentSize, amountIncrease, out currentSize))
            {
                UpdateSize(currentSize); //immediate set size and quit
                // _bullet.transform.localScale = Vector3.one * currentSize; 
                yield break;
            }

            while (true)
            {
                yield return wait;
                currentSize += amountIncrease;
                if (IsValueReachLimit(currentSize, amountIncrease, out currentSize))
                {
                    UpdateSize(currentSize);
                    _coroutineBigger = null;
                    yield break;
                }
                else
                {
                    UpdateSize(currentSize);
                }
            }
        }

        protected override void OnDeActive()
        {
            if (_coroutineBigger != null)
            {
                _bullet.StopCoroutine(_coroutineBigger);
            }

            _bullet.transform.localScale = Vector3.one;
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletSizeBiggerOverTime)base.Clone();
            clone.maxValue = maxValue;
            clone.minValue = minValue;
            clone.startValue = startValue;
            clone.timeApply = timeApply;
            clone.valueModified = valueModified.Clone();
            clone.options = options;
            return clone;
        }
    }

    [System.Serializable]
    public class ChakramBulletSizeBiggerOverTime : BaseBulletBehavior<ChakramBulletSizeBiggerOverTime>
    {
        public ValueModified valueModified;
        public Vector3 options = Vector3.one;

        [MinValue(0f)] public float maxValue;
        [MinValue(0f)] public float minValue;

        [MinValue(0f)] public float startValue = 1f;

        private ChakramBullet _chakramBullet;
        private float _currentSize;

        protected override void OnActive()
        {
            _chakramBullet = _bullet as ChakramBullet;
            if (_chakramBullet == null)
            {
                DeActive();
                return;
            }

            _currentSize = startValue;
            UpdateSize(_currentSize);
            _chakramBullet.OnReflect += OnReflect;
        }

        private void OnReflect()
        {
            var amountIncrease = valueModified.GetValue(startValue);
            if (IsValueReachLimit(_currentSize, amountIncrease, out _currentSize))
            {
                UpdateSize(_currentSize); //immediate set size and quit
                _chakramBullet.OnReflect -= OnReflect;
                // _bullet.transform.localScale = Vector3.one * currentSize; 
            }
            else
            {
                UpdateSize(_currentSize);
            }
        }

        private bool IsValueReachLimit(float currentValue, float changeValue, out float valueShouldBe)
        {
            valueShouldBe = currentValue + changeValue;
            if (changeValue > 0 && currentValue >= maxValue)
            {
                valueShouldBe = maxValue;
                return true;
            }

            if (changeValue < 0 && currentValue <= minValue)
            {
                valueShouldBe = minValue;
                return true;
            }

            return false;
        }

        private void UpdateSize(float currentSize)
        {
            _bullet.transform.localScale = new Vector3(
                options.x == 0 ? _bullet.transform.localScale.x : (currentSize * options.x),
                options.y == 0 ? _bullet.transform.localScale.y : (currentSize * options.y),
                options.z == 0 ? _bullet.transform.localScale.z : (currentSize * options.z)
            );
        }


        protected override void OnDeActive()
        {
            _chakramBullet.OnReflect -= OnReflect;
            _bullet.transform.localScale = Vector3.one;
        }

        public override IBulletBehavior Clone()
        {
            var clone = (ChakramBulletSizeBiggerOverTime)base.Clone();
            clone.maxValue = maxValue;
            clone.minValue = minValue;
            clone.startValue = startValue;
            clone.valueModified = valueModified.Clone();
            clone.options = options;
            return clone;
        }
    }

    [System.Serializable]
    public class BulletChangeMovePattern : BaseBulletBehavior<BulletChangeMovePattern>
    {
        [SerializeReference] public IMoveCtrl moveCtrl;
        private IMoveCtrl _originMoveCtrl;
        private ICustomMovePattern _customMovePattern;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            if (bullet.TryGetComponent<ICustomMovePattern>(out _customMovePattern))
            {
                _originMoveCtrl = _customMovePattern.GetCurrentMovePattern();
                _customMovePattern.UpdateMovePattern(moveCtrl.Clone());
            }
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            _customMovePattern.UpdateMovePattern(_originMoveCtrl);
            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletChangeMovePattern)base.Clone();
            clone.moveCtrl = (IMoveCtrl)SerializationUtility.CreateCopy(moveCtrl);
            return clone;
        }
    }

    [System.Serializable]
    public class BulletSpawnGameObjectEvent : BaseBulletBehavior<BulletSpawnGameObjectEvent>
    {
        public GameObject prefabSpawn;
        public SpawnMode spawnMode = SpawnMode.World;

        [ValueDropdown("EventOption")] public string eventSubscribeName;

        private static IEnumerable EventOption = new ValueDropdownList<string>()
        {
            { "startMove", "startMove" },
            { "attack", "attack" },
            { "arrived", "arrived" },
            { "hit", "hit" },
            { "endLife", "endLife" },
        };

        public int timeLimit = -1;
        private int _countTime;
        public Vector3 offset;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            _countTime = 0;
            bullet.bulletCustomEvent += OnEventRaise;
        }

        private void OnEventRaise(string eventName)
        {
            if (eventName.Equals(eventSubscribeName))
            {
                var newInstance = prefabSpawn.Spawn();
                if (spawnMode == SpawnMode.Local)
                {
                    newInstance.transform.SetParent(_bullet.transform);
                    newInstance.transform.localPosition = Vector3.zero + offset;
                    newInstance.transform.localRotation = Quaternion.identity;
                }
                else
                {
                    newInstance.transform.position = _bullet.transform.position + offset;
                    newInstance.transform.localRotation = Quaternion.identity;
                    newInstance.transform.localScale = _bullet.transform.lossyScale;
                }

                _bullet.OnSubBulletSpawn(newInstance);

                _countTime++;
                if (timeLimit >= 0 && _countTime >= timeLimit)
                {
                    _bullet.bulletCustomEvent -= OnEventRaise;
                }
            }
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            _bullet.bulletCustomEvent -= OnEventRaise;
            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletSpawnGameObjectEvent)base.Clone();
            clone.prefabSpawn = prefabSpawn;
            clone.eventSubscribeName = eventSubscribeName;
            clone.spawnMode = spawnMode;
            clone.timeLimit = timeLimit;
            clone.offset = offset;
            return clone;
        }

        public enum SpawnMode
        {
            Local,
            World
        }
    }

    [System.Serializable]
    public class BulletCastEffect : BaseBulletBehavior<BulletCastEffect>
    {
        public WeaponEffect effectApply;
        public bool isBeforeDmg = false;
        public float applyRate = 1f;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            if (isBeforeDmg)
            {
                bullet.OnBulletHitTargetBefore += OnTriggerCastEffect;
            }
            else
            {
                bullet.OnBulletHitTargetAfter += OnTriggerCastEffect;
            }
        }

        private void OnTriggerCastEffect(IBulletTarget target)
        {
            if (applyRate < Random.Range(0f, 1f)) return;
            if (target is EnemyController ec)
            {
                // ec.TakeEffect(effectApply);
            }
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            if (isBeforeDmg)
            {
                _bullet.OnBulletHitTargetBefore -= OnTriggerCastEffect;
            }
            else
            {
                _bullet.OnBulletHitTargetAfter -= OnTriggerCastEffect;
            }

            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletCastEffect)base.Clone();
            clone.effectApply = effectApply;
            clone.isBeforeDmg = isBeforeDmg;
            clone.applyRate = applyRate;
            return clone;
        }
    }

    [System.Serializable]
    public class BulletDamageChangedImpact : BaseBulletBehavior<BulletDamageChangedImpact>
    {
        public ValueModified valueModified;
        public int timeApply = 1;
        private int countAppy = 0;
        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            countAppy = 0;
            bullet.OnBulletHitTargetAfter += OnTriggerCastEffect;
        }

        private void OnTriggerCastEffect(IBulletTarget target)
        {
            _bullet.power = valueModified.GetValue(_bullet.power);
            countAppy++;
            if (countAppy >= timeApply)
            {
                _bullet.OnBulletHitTargetAfter -= OnTriggerCastEffect;
            }
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            _bullet.OnBulletHitTargetAfter -= OnTriggerCastEffect;

            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletDamageChangedImpact)base.Clone();
            clone.valueModified = valueModified.Clone();
            clone.timeApply = timeApply;
            return clone;
        }
    }

    [System.Serializable]
    public class BulletAttachSubPart : BaseBulletBehavior<BulletAttachSubPart>
    {
        public GameObject subPartPrefab;
        private GameObject _instanceSubPart;
        private IBulletSubPartCtrl _subPartCtrl;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            _instanceSubPart = subPartPrefab.Spawn(_bullet.transform);
            _instanceSubPart.transform.localPosition = Vector3.zero;
            _instanceSubPart.transform.localRotation = Quaternion.identity;
            _subPartCtrl = _instanceSubPart.GetComponent<IBulletSubPartCtrl>();
            _subPartCtrl?.Init(bullet);
            bullet.OnSubBulletSpawn(_instanceSubPart);
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            _instanceSubPart.Recycle();
            _instanceSubPart = null;
            _subPartCtrl = null;
            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletAttachSubPart)base.Clone();
            clone.subPartPrefab = subPartPrefab;
            return clone;
        }
    }

    public interface IBulletSubPartCtrl
    {
        void Init(UbhBullet bullet);
    }

    [System.Serializable]
    public class BulletChangeState : BaseBulletBehavior<BulletChangeState>
    {
        public string state;
        private string _prevState;
        private StateMachine _stateMachine;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            _stateMachine = bullet.stateMachine;
            _prevState = _stateMachine.CurrentState;
        }

        protected override void OnActive()
        {
            if (!string.IsNullOrWhiteSpace(state))
            {
                _stateMachine.ForceEnterState(state);
            }
        }

        protected override void OnDeActive()
        {
            if (!string.IsNullOrWhiteSpace(_prevState))
            {
                _stateMachine.ForceEnterState(_prevState);
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletChangeState)base.Clone();
            clone.state = state;
            return clone;
        }
    }

    public void SetDestroyDelay(float timeDone)
    {
        StartCoroutine(DelayRecycle(timeDone));
    }


    private IEnumerator DelayRecycle(float time)
    {
        yield return new WaitForSeconds(time);
        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(gameObject);
    }

    public void ChangeBulletLifeThisLife(int newLife)
    {
        OnShot += () => { bulletLife = newLife; };
    }

    public CharacterStatComponent GetOwner()
    {
        return owner;
    }
}