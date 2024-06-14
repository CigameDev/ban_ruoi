using System;
using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public abstract class UbhBaseShot : UbhMonoBehaviour, IDamager, IChangeBulletNumber
{
    [SerializeReference] public IFindTarget findTargetShot;

    #region shot parameter

    public GameObject _BulletPrefab;

    public int _repeat = 0;

    public int _BulletNum = 10;

    public float _BulletSpeed = 2f;
    public StatType bulletSpeedDependStat = StatType.none;
    private float _originBulletSpeed;
    private bool _isInit;
    public float BulletSpeed
    {
        get => _BulletSpeed;
        set => _BulletSpeed = value;
    }

    public float _AccelerationSpeed;

    public float _AccelerationTurn;

    public bool _UsePauseAndResume;

    public float _PauseTime;

    public float _ResumeTime;

    public bool _InitialPooling;

    public bool _UseAutoRelease;

    public float _AutoReleaseTime = 10f;

    public string _CallbackMethod;

    public int countShot = 0;

    public float damage;
    public float multiDamage = 1f;

    #endregion

    #region private parameter

    protected bool _Shooting;

    #endregion

    public GameObject _CallbackReceiver;

    private UbhShotCtrl _ShotCtrl;

    public BossAtkPartern bossAtkPartern;

    public GameObject aimingLine;

    #region event callback

    /// <summary>
    /// callback when prepare bullet done before shot
    /// </summary>
    public UnityAction<UbhBullet> OnBulletReady;

    public UnityAction OnEndLife;

    /// <summary>
    /// callback when prepare finished shot
    /// </summary>
    public UnityAction OnFinishedShot;

    public UnityEvent finishShotEvent;

    #endregion

    #region callback change flow logic

    /// <summary>
    /// func change bullet prefab but keep origin prefab
    /// </summary>
    public Func<GameObject> SupplyBullet;


    /// <summary>
    /// use for custom behavior intercept finished shot
    /// </summary>
    public Action<Action> alterFinishedShot;

    /// <summary>
    /// use for custom behavior intercept shot after Aiming
    /// </summary>
    public UnityAction OnAttackAfterAim;

    #endregion

    /// <summary>
    /// apply shot direction to bullet
    /// </summary>
    public bool bulletAlignShot;


    protected UbhShotCtrl ShotCtrl
    {
        get
        {
            if (_ShotCtrl == null)
            {
                _ShotCtrl = base.transform.GetComponentInParent<UbhShotCtrl>();
            }

            return _ShotCtrl;
        }
    }

    #region unity method

    protected virtual void Awake()
    {
        Init();
        if (!_InitialPooling)
        {
            return;
        }

        List<GameObject> list = new List<GameObject>();
        for (int i = 0; i < _BulletNum; i++)
        {
            UbhBullet bullet = GetBullet(Vector3.zero, Quaternion.identity, forceInstantiate: true);
            if (bullet != null)
            {
                list.Add(bullet.gameObject);
            }
        }

        for (int j = 0; j < list.Count; j++)
        {
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(list[j]);
        }
    }

    private void Init()
    {
        if(_isInit) return;
        _originBulletSpeed = _BulletSpeed;
        _isInit = true;
    }

    protected virtual void OnEnable()
    {
        // CheckForAutoShotTarget();
    }


    protected virtual void OnDisable()
    {
        _Shooting = false;
        OnEndLife?.Invoke();
        SetOwner(null);
        // RemoveAutoShotTarget();
    }

    protected virtual void OnDestroy()
    {
    }

    #endregion


    public abstract void Shot();

    /// <summary>
    /// use to force shot by pass _Shooting
    /// </summary>
    /// <param name="force"></param>
    public virtual void ForceShot(bool force)
    {
        if (force)
        {
            _Shooting = false;
        }

        Shot();
    }

    public virtual void StopShot()
    {
        if (_Shooting)
        {
            FinishedShot();
        }

        StopAllCoroutines();
    }

    public virtual void ShootAfterAim()
    {
        OnAttackAfterAim?.Invoke();
    }

    public void SetShotCtrl(UbhShotCtrl shotCtrl)
    {
        _ShotCtrl = shotCtrl;
    }


    public virtual void FinishedShot()
    {
        /*if (_CallbackReceiver != null && !string.IsNullOrEmpty(_CallbackMethod) && _repeat <= 1)
        {
            _CallbackReceiver.SendMessage(_CallbackMethod, SendMessageOptions.DontRequireReceiver);
        }*/

        //if has action finished shot custom register so use it
        if (alterFinishedShot != null)
        {
            alterFinishedShot?.Invoke(() =>
            {
                _Shooting = false;
                OnFinishedShot?.Invoke();
                finishShotEvent?.Invoke();
            });
        }
        else
        {
            _Shooting = false;
            OnFinishedShot?.Invoke();
            finishShotEvent?.Invoke();
        }
    }

    public void TriggerCallback()
    {
        if (_CallbackReceiver != null && !string.IsNullOrEmpty(_CallbackMethod) && countShot >= _repeat)
        {
            _CallbackReceiver.SendMessage(_CallbackMethod, SendMessageOptions.DontRequireReceiver);
            foreach (UbhShotCtrl.ShotInfo shotInfo in ShotCtrl._ShotList)
            {
                shotInfo._ShotObj.countShot = 0;
            }
        }
    }

    #region bullet working

    public UbhBullet GetBullet(Vector3 position, Quaternion rotation, bool forceInstantiate = false,
        GameObject prefab = null)
    {
        if (_BulletPrefab == null && SupplyBullet == null)
        {
            UnityEngine.Debug.LogWarning("Cannot generate a bullet because BulletPrefab is not set.");
            return null;
        }

        var bullet = SupplyBullet != null ? SupplyBullet.Invoke() : (prefab ? prefab : _BulletPrefab);
        GameObject gameObject =
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(bullet, position, rotation,
                forceInstantiate);
        if (gameObject == null)
        {
            return null;
        }

        UbhBullet ubhBullet = gameObject.GetComponent<UbhBullet>();
        if (ubhBullet == null)
        {
            ubhBullet = gameObject.AddComponent<UbhBullet>();
        }


        ubhBullet.SetOwner(GetOwner());
        ubhBullet.SetShot(this);

        OnBulletReady?.Invoke(ubhBullet);

        return ubhBullet;
    }

    public virtual void ShotBullet(UbhBullet bullet, float speed, float angle, bool homing = false,
        Transform homingTarget = null, float homingAngleSpeed = 0f, bool wave = false, float waveSpeed = 0f,
        float waveRangeSize = 0f)
    {
        if (bullet != null)
        {
            // if (bullet is IKnownShooter knownShooter)
            // {
            //     knownShooter.SetShooter(this);
            // }
            //
            if (bulletAlignShot)
            {
                angle = Vector2.SignedAngle(Vector2.up, transform.up) + angle; //add rotate of parent
            }

            bullet.SetShot(this);
            if (findTargetShot != null)
            {
                //priority use find target of base shot
                TargetLockOnInfo = findTargetShot?.GetLockOn(transform, true);
            }

            if (TargetLockOnInfo != null && TargetLockOnInfo is SupplyPositionTransform spt)
            {
                homingTarget = spt.target;
            }

            bullet.Shot(speed, angle, _AccelerationSpeed, _AccelerationTurn, homing, homingTarget, homingAngleSpeed,
                wave, waveSpeed, waveRangeSize, _UsePauseAndResume, _PauseTime, _ResumeTime,
                (ShotCtrl != null) ? ShotCtrl._AxisMove : UbhUtil.AXIS.X_AND_Y);
        }
    }

    public void AutoReleaseBulletGameObject(GameObject goBullet)
    {
        if (_UseAutoRelease && !(_AutoReleaseTime < 0f))
        {
            goBullet.GetComponent<UbhBullet>().SetAutoRelease(_AutoReleaseTime);
            // UbhCoroutine.StartIE(AutoReleaseBulletGameObjectCoroutine(goBullet));
        }
    }

    private IEnumerator AutoReleaseBulletGameObjectCoroutine(GameObject goBullet)
    {
        float countUpTime = 0f;
        while (true)
        {
            if (goBullet == null || !goBullet.activeInHierarchy)
            {
                yield break;
            }

            if (_AutoReleaseTime <= countUpTime)
            {
                break;
            }

            yield return 0;
            countUpTime += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
        }

        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(goBullet);
    }

    public virtual void SetBulletPrefab(GameObject obj)
    {
        _BulletPrefab = obj;
    }

    #endregion

    #region aiming

    public virtual void StartAiming()
    {
        if (aimingLine != null) aimingLine.SetActive(true);
    }

    public virtual void StopAiming()
    {
        MessageDispatcher.SendMessage(EventsMessages.AIMING_LINE_START_BLINK, 0f);
    }

    public virtual void DisableAimLine()
    {
        if (aimingLine != null) aimingLine.SetActive(false);
    }

    #endregion

    #region character owner stats

    private CharacterStatComponent _owner;

    public CharacterStatComponent GetOwner()
    {
        return _owner;
    }

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        if (_owner == characterStatComponent) return;
        if (_owner != null && _owner is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            if (_owner != null)
            {
                _owner.OnStatChanged -= OnStatChanged;
            }
            _owner = characterStatComponent;
            if (_owner != null)
            {
                CalculateBulletSpeed();
                _owner.OnStatChanged += OnStatChanged;
            }
        }
    }

    private void CalculateBulletSpeed()
    {
        if (bulletSpeedDependStat != StatType.none)
        {
            Init();
            _BulletSpeed = _originBulletSpeed  * (1f + _owner.GetStatValue(bulletSpeedDependStat));
        }
    }

    private void OnStatChanged(StatType statType)
    {
        if (statType == bulletSpeedDependStat)
        {
            CalculateBulletSpeed();
        }
    }

    #endregion

    /*#region shot find target

    [FoldoutGroup("Custom Find Target")] public bool autoShotTarget;

    [SerializeReference] public IFindTarget findTarget; //select target bullet

    public virtual IFindTarget FindTarget => findTarget;

    public void UpdateSelectTargetPattern(IFindTarget findTarget)
    {
        RemoveAutoShotTarget();
        this.findTarget = findTarget;
        CheckForAutoShotTarget();
    }

    public IFindTarget GetCurrentSelectTargetPattern()
    {
        return findTarget;
    }

    private void CheckForAutoShotTarget()
    {
        if (autoShotTarget && findTarget is IFindTargetSelfActive ftActive)
        {
            ftActive.RegisterOnTargetDetect(Shot);
        }
    }

    private void RemoveAutoShotTarget()
    {
        if (autoShotTarget && findTarget is IFindTargetSelfActive ftActive)
        {
            ftActive.UnRegisterOnTargetDetect(Shot);
        }
    }

    #endregion*/

    #region condition shot

    [SerializeReference] public ICondition conditionShot;

    #endregion

    private ISupplyPosition _targetLockOnInfo;

    public ISupplyPosition TargetLockOnInfo
    {
        get => _targetLockOnInfo;
        set => _targetLockOnInfo = value;
    }

    public virtual void UpdateBulletNum(int newBulletNum)
    {
        _BulletNum = newBulletNum;
    }

    public virtual int GetCurrentBulletNum()
    {
        return _BulletNum;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + transform.up);
    }
}