using System.Collections;
using System.Collections.Generic;
using Ilumisoft.VisualStateMachine;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using SpaceShip.Core;
using UnityEngine;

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
    private CharacterStatComponentAgent statHolder;
    public override void Init(UbhBullet bullet)
    {
        base.Init(bullet);
        countAppy = 0;
        bullet.OnBulletHitTargetBefore += OnBeforeHit;
        bullet.OnBulletHitTargetAfter += OnAfterHit;
    }

    private void OnBeforeHit(IBulletTarget arg0)
    {
        countAppy++;
        if (countAppy > timeApply)
        {
            statHolder = LogicUtils.AddBuffStat(_bullet.gameObject, valueModified, StatType.damage, this);
        }
    }

    private void OnAfterHit(IBulletTarget target)
    {
        // _bullet.power = valueModified.GetValue(_bullet.power);
        if (countAppy > timeApply)
        {
            statHolder.RemoveStatModified(this);;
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
        _bullet.OnBulletHitTargetBefore -= OnBeforeHit;
        _bullet.OnBulletHitTargetAfter -= OnAfterHit;
        if (statHolder != null)
        {
            statHolder.RemoveStatModified(this);;
            statHolder = null;
        }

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