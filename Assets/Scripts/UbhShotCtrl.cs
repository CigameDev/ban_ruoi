using com.ootii.Messages;
using Ilumisoft.VisualStateMachine;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("UniBulletHell/Controller/Shot Controller")]
public class UbhShotCtrl : UbhMonoBehaviour, IDamager
{
    [SerializeReference] public IFindTarget findTargetShot;

    [Header("Stat Affect Time Repeat Shot")]
    public StatType statSpeedDepend = StatType.atkSpeed;

    public bool statAffectAtEnd = false;
    public UnityEvent OnStartShotShooter;
    public UnityEvent OnStartShotSession;
    public float expectCooldown;
    private float _debugActualCd;
    public float ActualCooldown
    {
        get
        {
            _debugActualCd = expectCooldown / (1f + bonusAtkSpeed);
            return _debugActualCd;
        }
    }

    [Serializable]
    public class ShotInfo
    {
        public UbhBaseShot _ShotObj;

        public float _AfterDelay;

        public bool isEnable = true;

        [ShowIf("@!isEnable")] public bool contributeTimeShot;
    }

    public UbhUtil.AXIS _AxisMove;

    public bool _StartOnAwake = true;

    public float _StartOnAwakeDelay = 1f;

    public bool _Loop = true;

    public bool _AtRandom;

    public List<ShotInfo> _ShotList = new List<ShotInfo>();

    protected bool _Shooting;

    public int weight;

    public PhaseName phase;

    public int atkParternId;

    public BossAtkPartern bossAtkPartern;
    public bool allowShot;
    public bool alwaysShot;

    public bool AllowShot
    {
        get => allowShot;
        set => allowShot = value;
    }

    public bool isEnemy;

    public bool isCalculateDamage = false;
    public float power;
    public CharacterStatComponent owner;
    public float multiDamage = 1;


    public float Power
    {
        get => power * multiDamage;
        set
        {
            power = value;
            foreach (var s in _ShotList)
            {
                if (s._ShotObj != null)
                {
                    s._ShotObj.damage = Power;
                }
            }
        }
    }

    public StateMachine stateMachine;

    public UnityAction<UbhShotCtrl, UbhBullet> OnBulletReady;

    [SerializeField] GameObject muzzleVfx;
    [SerializeField] Transform muzzleSpawnPos;

    protected virtual void Awake()
    {
        // owner = null;
    }

    protected virtual void Start()
    {
        if (atkParternId < 0)
        {
            allowShot = true;
        }

        // owner = UbhUtil.FindInParents<CharacterStatComponent>(gameObject); //thangtt remove for enemy or plane set to also trigger update child shot
    }

    protected virtual void OnEnable()
    {
        LoadOwner();
        StartCoroutine(StartOnAwakeShot());
        // Debug.Log($"Wave Shot {gameObject.name} OnEnable");
    }

    private IEnumerator StartOnAwakeShot()
    {
        if (_StartOnAwake)
        {
            if (0f < _StartOnAwakeDelay)
            {
                yield return StartCoroutine(UbhUtil.WaitForSeconds(_StartOnAwakeDelay));
            }

            StartShotRoutine();
        }
    }

    protected virtual void OnDisable()
    {
        // Debug.Log($"Wave Shot {gameObject.name} OnDisable");

        foreach (var shot in _ShotList)
        {
            shot._ShotObj.OnBulletReady -= OnBulletReadyForShot;
        }

        _Shooting = false;
        StopShotRoutine();
    }

    protected virtual void OnDestroy()
    {
        // Debug.Log($"Wave Shot {gameObject.name} OnDisable");
        foreach (var shot in _ShotList)
        {
            shot._ShotObj.OnBulletReady -= OnBulletReadyForShot;
        }

        _Shooting = false;
        StopShotRoutine();
    }

    private void OnWaveEnd(IMessage rmessage)
    {
        // Debug.Log($"Wave Shot {gameObject.name} End");
        StopShotRoutine();
    }


    private void OnBulletReadyForShot(UbhBullet bullet)
    {
        OnBulletReady?.Invoke(this, bullet);
    }

    /// <summary>
    /// Call DoShot ignore _Shooting state
    /// </summary>
    public void DoShot()
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(ShotCoroutine());
    }

    [Button]
    public virtual void StartShotRoutine()
    {
        if (_Shooting) return;

        if (!gameObject.activeInHierarchy) return;
        _Shooting = true;
        StartCoroutine(ShotCoroutine(() => { _Shooting = false; }));
    }

    public void RestartShotCoroutine()
    {
        bool isShoot = _Shooting;
        _Shooting = false;
        StopAllCoroutines();
        if (isShoot)
        {
            StartCoroutine(ShotCoroutine());
        }
    }

    public bool isTest;

    float timeWaitAtEnd = 0f;
    private bool applyCooldownAtEnd;
    private float bonusAtkSpeed;
    private float timeFullCooldown;
    private float timePerformShot;

    private void CalculateAttackSpd()
    {
        bonusAtkSpeed = GetOwner()?.GetStatValue(statSpeedDepend) ?? 0;
        if (isTest)
        {
            if (owner == null)
            {
                Debug.LogError($"Shot {GetInstanceID()} owner null");
            }
        }

        CalculateFullCooldown();
        timeWaitAtEnd = timeFullCooldown - timePerformShot;
        timeFullCooldown = timeFullCooldown / (1f + bonusAtkSpeed);
        applyCooldownAtEnd = statAffectAtEnd && timeFullCooldown > timePerformShot && !_AtRandom;
        if (applyCooldownAtEnd) //recalculate timeWaitAtEnd with affect stats
        {
            timeWaitAtEnd = timeFullCooldown - timePerformShot;
        }

        if (!applyCooldownAtEnd && statAffectAtEnd)
        {
            // Debug.Log($"Cant Apply Cooldown At End {gameObject.name}");
        }
    }

    protected virtual IEnumerator ShotCoroutine(UnityAction onDoneShot = null)
    {
        if (owner == null)
        {
            SetOwner(UbhUtil.FindInParents<CharacterStatComponent>(gameObject));
        }

        if (_ShotList == null || _ShotList.Count <= 0)
        {
            UnityEngine.Debug.LogWarning("Cannot shot because ShotList is not set.");
            yield break;
        }

        bool enableShot = false;
        for (int i = 0; i < _ShotList.Count; i++)
        {
            if (_ShotList[i]._ShotObj != null && _ShotList[i].isEnable)
            {
                enableShot = true;
                break;
            }
        }

        bool enableDelay = true;
        for (int j = 0; j < _ShotList.Count; j++)
        {
            if (0f < _ShotList[j]._AfterDelay)
            {
                enableDelay = true;
                break;
            }
        }

        float extraCd = 0f;
        if (!enableDelay)
        {
            extraCd = 0.02f;
        }

        // if (!enableShot || !enableDelay)
        if (!enableShot)
        {
            if (!enableShot)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because all ShotObj of ShotList is not set.");
            }

            if (!enableDelay)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because all AfterDelay of ShotList is zero.");
            }
        }
        else
        {
            float time = Time.time;
            timeWaitAtEnd = 0f;
            applyCooldownAtEnd = false;
            var supplyTarget = findTargetShot?.GetLockOn(transform, true);
            List<ShotInfo> tmpShotInfoList =
                new List<ShotInfo>(
                    _ShotList.Where(x => x.isEnable || x.contributeTimeShot));
            int nowIndex = 0;
            CalculateAttackSpd();


            float timeWaitAfterShot = 0f;
            bool _lastShot = false;
            float waitAtEndShot = 0f;
            waitAtEndShot = timeWaitAtEnd;
            float accumTimeWait = 0f;
            bool isStartSession = true;
            while (true)
            {
                if (isStartSession)
                {
                    if (isTest)
                    {
                        Debug.Log($"Shot Ctrl Start Session {GetInstanceID()} {gameObject.name}");
                    }
                    OnStartShotSession?.Invoke();
                    isStartSession = false;
                }

                OnStartShotShooter?.Invoke();
                timeWaitAfterShot = 0f;
                if (_AtRandom)
                {
                    nowIndex = UnityEngine.Random.Range(0, tmpShotInfoList.Count);
                }


                if (tmpShotInfoList[nowIndex]._ShotObj != null && tmpShotInfoList[nowIndex].isEnable)
                {
                    if (GetComponent<Animator>() != null)
                    {
                        GetComponent<Animator>().SetTrigger("isAnim");
                        yield return new WaitForSeconds(0.75f);
                    }

                    tmpShotInfoList[nowIndex]._ShotObj.SetShotCtrl(this);
                    if (!alwaysShot && !allowShot && bossAtkPartern != null && atkParternId > 0 &&
                        !bossAtkPartern.aming)
                    {
                        if (nowIndex == 0)
                            MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_PRE_SHOOTING, bossAtkPartern,
                                0f);
                        break;
                    }
                    else
                    {
                        tmpShotInfoList[nowIndex]._ShotObj.TargetLockOnInfo =
                            supplyTarget ?? tmpShotInfoList[nowIndex]._ShotObj.TargetLockOnInfo;
                        tmpShotInfoList[nowIndex]._ShotObj.Shot();
                        //if (isEnemy) Debug.Log($"tmpShotInfoList.Count {tmpShotInfoList.Count} {nowIndex} {allowShot}");
                    }
                }

                tmpShotInfoList[nowIndex]._ShotObj.TargetLockOnInfo = null; //clear lock on
                if (tmpShotInfoList[nowIndex].isEnable || tmpShotInfoList[nowIndex].contributeTimeShot)
                {
                    // if(bonusAtkSpeed < 1)
                    //             {
                    // 	Debug.Log($"bonusAtkSpeed {bonusAtkSpeed}");
                    //             }
                    timeWaitAfterShot = tmpShotInfoList[nowIndex]._AfterDelay /
                                        (applyCooldownAtEnd
                                            ? 1
                                            : (1 +
                                               bonusAtkSpeed)); //if apply cooldown at end then only delay origin time
                }

                if (_AtRandom)
                {
                    tmpShotInfoList.RemoveAt(nowIndex);
                    if (tmpShotInfoList.Count <= 0)
                    {
                        _lastShot = true;
                        if (waitAtEndShot > 0f)
                        {
                            waitAtEndShot = (waitAtEndShot / (1f + bonusAtkSpeed));
                            if (ActualCooldown > 0)
                            {
                                waitAtEndShot = Mathf.Max(0f, ActualCooldown - accumTimeWait);
                            }

                            yield return
                                new WaitForSeconds(waitAtEndShot); //wait for full time
                            waitAtEndShot = timeWaitAtEnd; //reset time after wait
                            isStartSession = true;
                            accumTimeWait = 0f;
                        }

                        if (!_Loop)
                        {
                            break;
                        }

                        tmpShotInfoList = new List<ShotInfo>(_ShotList);
                    }
                }
                else
                {
                    if (tmpShotInfoList.Count - 1 <= nowIndex)
                    {
                        _lastShot = true;
                        if (waitAtEndShot > 0f)
                        {
                            waitAtEndShot = waitAtEndShot /
                                            (applyCooldownAtEnd ? 1f : (1f + bonusAtkSpeed));

                            if (ActualCooldown > 0)
                            {
                                waitAtEndShot = Mathf.Max(0f, ActualCooldown - accumTimeWait);
                            }

                            yield return
                                new WaitForSeconds(waitAtEndShot); //wait for full time
                            waitAtEndShot = timeWaitAtEnd; //reset time after wait
                            isStartSession = true;
                            accumTimeWait = 0f;
                        }

                        if (!_Loop)
                        {
                            allowShot = false;
                            break;
                        }
                    }

                    nowIndex = (int)Mathf.Repeat((float)nowIndex + 1f, tmpShotInfoList.Count);
                }

                if (0f < timeWaitAfterShot && !_lastShot)
                {
                    accumTimeWait += timeWaitAfterShot; //record time cooldown
                    yield return StartCoroutine(UbhUtil.WaitForSeconds(timeWaitAfterShot));
                    if (muzzleVfx != null)
                    {
                        muzzleVfx.Spawn(muzzleSpawnPos, muzzleSpawnPos.position, muzzleVfx.transform.rotation);
                    }
                }

                if (_lastShot && _Loop && timeFullCooldown <= 0)
                {
                    Debug.LogError($"Zero time wait shot ctrl");
                    yield return new WaitForFixedUpdate();
                }

                _lastShot = false;
                if (extraCd > 0)
                {
                    yield return new WaitForSeconds(extraCd);
                }
            }


            onDoneShot?.Invoke();
        }
    }


    private void CalculateFullCooldown()
    {
        float time = 0;
        var shotList = _ShotList.Where(x => x.isEnable || x.contributeTimeShot);
        int count = shotList.Count();
        int i = 0;
        float timeLastShot = 0;
        foreach (var s in shotList)
        {
            i++;
            if (i == count)
            {
                timeLastShot = s._AfterDelay;
            }

            time += s._AfterDelay;
        }

        timePerformShot = time - timeLastShot;
        timeFullCooldown = Mathf.Max(time, ActualCooldown);
    }

    public void SetShotAtIndexEnable(int index)
    {
        SetStateShotAtIndex(index, true);
    }

    public void SetShotAtIndexDisabled(int index)
    {
        SetStateShotAtIndex(index, false);
    }

    public void SetShotEnable(UbhBaseShot shot)
    {
        SetStateShotAtIndex(shot, true);
    }

    public void SetShotDisabled(UbhBaseShot shot)
    {
        SetStateShotAtIndex(shot, false);
    }

    public void SetStateShotAtIndex(int index, bool state)
    {
        if (_ShotList.Count > index && _ShotList[index]._ShotObj != null)
        {
            _ShotList[index].isEnable = state;
        }
    }

    public void SetStateShotAtIndex(UbhBaseShot shot, bool state)
    {
        foreach (var s in _ShotList)
        {
            if (s._ShotObj == shot)
            {
                s.isEnable = state;
            }
        }
    }

    public void StopShotRoutine()
    {
        StopAllCoroutines();
        foreach (var s in _ShotList)
        {
            if (s.isEnable && s._ShotObj != null)
            {
                s._ShotObj.StopShot();
            }
        }

        _Shooting = false;
    }

    public bool CheckisShooting()
    {
        return _Shooting;
    }


    private void LoadOwner()
    {
        if (owner == null)
        {
            owner = UbhUtil.FindInParents<CharacterStatComponent>(gameObject);

            // var parentDamager = transform.parent?.GetComponentInParent<IDamager>();
            if (owner != null)
            {
                if (owner.gameObject.TryGetComponent<CharacterStatComponentAgent>(out var agent))
                {
                    owner = agent;
                }

                // owner = parentDamager.GetOwner();
                OnNewOwner();
            }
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

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        if (owner == characterStatComponent) return;
        if (owner != null && owner is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            if (owner != null)
            {
                owner.OnStatChanged -= OnStatChanged;
            }

            owner = characterStatComponent;
            OnNewOwner();
        }
    }

    private void OnNewOwner()
    {
        if (owner != null)
        {
            owner.OnStatChanged += OnStatChanged;
        }

        UpdateOwnerSubShot();
    }

    private void OnStatChanged(StatType statChanged)
    {
        if (statChanged == statSpeedDepend || statChanged == StatType.all)
        {
            CalculateAttackSpd();
        }
    }

    private void UpdateOwnerSubShot()
    {
        foreach (var s in _ShotList)
        {
            if (s._ShotObj != null)
            {
                s._ShotObj.SetOwner(GetOwner());
            }
        }
    }


#if UNITY_EDITOR
    public bool gizmoDirection = false;
    private void OnDrawGizmos()
    {
        if (gizmoDirection)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + (transform.up * 1f));
        }
    }
#endif
}