using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ilumisoft.VisualStateMachine;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("UniBulletHell/Controller/Shot Controller")]
public class UbhShotCtrl : UbhMonoBehaviour, IDamager
{
    [SerializeReference] public IFindTarget findTargetShot;

    [Serializable]
    public class ShotInfo
    {
        public UbhBaseShot _ShotObj;

        public float _AfterDelay;

        public bool isEnable = true;

        [ShowIf("@!isEnable")] public bool contributeTimeShot;

        [ShowIf("@!isEnable && !contributeTimeShot")]
        public bool contributeTimeTotal;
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

    private void Awake()
    {
        // owner = null;
    }

    protected virtual IEnumerator Start()
    {
        if (_StartOnAwake)
        {
            if (0f < _StartOnAwakeDelay)
            {
                yield return StartCoroutine(UbhUtil.WaitForSeconds(_StartOnAwakeDelay));
            }

            StartShotRoutine();
        }

        if (atkParternId < 0)
        {
            allowShot = true;
        }

        // owner = UbhUtil.FindInParents<CharacterStatComponent>(gameObject); //thangtt remove for enemy or plane set to also trigger update child shot
    }

    protected virtual void OnEnable()
    {
        LoadOwner();
        // Debug.Log($"Wave Shot {gameObject.name} OnEnable");
        // MessageDispatcher.AddListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
        // MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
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

        // MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
        // MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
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

        MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
    }

    private void OnWaveEnd(IMessage rmessage)
    {
        // Debug.Log($"Wave Shot {gameObject.name} End");
        StopShotRoutine();
    }

    private void OnNewWaveStart(IMessage rmessage)
    {
        // Debug.Log($"Wave Shot {gameObject.name} Start");
        StopShotRoutine();
        foreach (var s in _ShotList)
        {
            if (s != null && s._ShotObj != null)
            {
                s._ShotObj.StopShot();
            }
        }


        if (_StartOnAwake)
        {
            StartShotRoutine();
        }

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
        if(!gameObject.activeInHierarchy)return;
        StartCoroutine(ShotCoroutine());
    }

    [Button]
    public virtual void StartShotRoutine()
    {
        if (isTest)
        {
            Debug.Log($"Bombard {gameObject.name} StartShotRoutine");
        }
        if (_Shooting) return;

        _Shooting = true;
        if(!gameObject.activeInHierarchy)return;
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

    protected virtual IEnumerator ShotCoroutine(UnityAction onDoneShot = null)
    {
        if (isTest)
        {
            //Debug.Log($"Shot Ctrl {GetInstanceID()} Perform Shot Call");
        }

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
            float timeWaitAtEnd = 0f;
            var supplyTarget = findTargetShot?.GetLockOn(transform, true);
            List<ShotInfo> tmpShotInfoList = new List<ShotInfo>(_ShotList);
            int nowIndex = 0;
            var bonusAtkSpeed = GetOwner().GetStatValue(StatType.atkSpeed);
            while (true)
            {
                if (_AtRandom)
                {
                    nowIndex = UnityEngine.Random.Range(0, tmpShotInfoList.Count);
                }

                if (!tmpShotInfoList[nowIndex].isEnable && !tmpShotInfoList[nowIndex].contributeTimeShot &&
                    tmpShotInfoList[nowIndex].contributeTimeTotal)
                {
                    timeWaitAtEnd += tmpShotInfoList[nowIndex]._AfterDelay;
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
                        if (isTest)
                        {
                            Debug.Log($"Shot at {nowIndex} : {Time.time - time}");
                        }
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
                    var atkSpeed = tmpShotInfoList[nowIndex]._AfterDelay -
                                   (tmpShotInfoList[nowIndex]._AfterDelay * bonusAtkSpeed);
                    if (0f < atkSpeed)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(atkSpeed));
                        if (muzzleVfx != null)
                        {
                            muzzleVfx.Spawn(muzzleSpawnPos, muzzleSpawnPos.position, muzzleVfx.transform.rotation);
                        }
                    }
                }

                if (_AtRandom)
                {
                    tmpShotInfoList.RemoveAt(nowIndex);
                    if (tmpShotInfoList.Count <= 0)
                    {
                        if (timeWaitAtEnd > 0f)
                        {
                            yield return
                                new WaitForSeconds(timeWaitAtEnd - timeWaitAtEnd * bonusAtkSpeed); //wait for full time
                        }
                        timeWaitAtEnd = 0f;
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
                        if (timeWaitAtEnd > 0f)
                        {
                            yield return
                                new WaitForSeconds(timeWaitAtEnd - timeWaitAtEnd * bonusAtkSpeed); //wait for full time
                        }
                        timeWaitAtEnd = 0f;
                        if (!_Loop)
                        {
                            allowShot = false;
                            break;
                        }
                    }

                    nowIndex = (int)Mathf.Repeat((float)nowIndex + 1f, tmpShotInfoList.Count);
                }
            }

            if (extraCd > 0)
            {
                yield return new WaitForSeconds(extraCd);
            }

            onDoneShot?.Invoke();
        }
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
            // var statsCompAgent = GetComponent<CharacterStatComponentAgent>();
            // if (statsCompAgent)
            // {
            //     statsCompAgent.SetParent(owner);
            //     owner = statsCompAgent;
            // }
            if (owner != null)
            {
                UpdateOwnerSubShot();
            }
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
            owner = characterStatComponent;
            UpdateOwnerSubShot();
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