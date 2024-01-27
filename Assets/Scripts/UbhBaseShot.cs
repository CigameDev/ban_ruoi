using System;
using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public abstract class UbhBaseShot : UbhMonoBehaviour,IDamager
{
    public GameObject _BulletPrefab;

    public int _repeat = 0;

    public int _BulletNum = 10;

    public float _BulletSpeed = 2f;

    public float _AccelerationSpeed;

    public float _AccelerationTurn;

    public bool _UsePauseAndResume;

    public float _PauseTime;

    public float _ResumeTime;

    public bool _InitialPooling;

    public bool _UseAutoRelease;

    public float _AutoReleaseTime = 10f;

    public GameObject _CallbackReceiver;

    public string _CallbackMethod;

    private UbhShotCtrl _ShotCtrl;

    protected bool _Shooting;

    public BossAtkPartern bossAtkPartern;

    public int countShot = 0;

    public float damage;
    public float multiDamage = 1f;

    public GameObject aimingLine;

    public bool bulletAlignShot;

    public UnityAction<UbhBullet> OnBulletReady;

    public UnityAction OnFinishedShot;

    public Func<GameObject> SupplyBullet;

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

    protected virtual void Awake()
    {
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

    protected virtual void OnDisable()
    {
        _Shooting = false;
    }

    public abstract void Shot();

    public virtual void Shot(bool force)
    {
        if (force)
        {
            _Shooting = false;
        }
        Shot();
    }

    public virtual void ShootAfterAim()
    {
    }

    public void SetShotCtrl(UbhShotCtrl shotCtrl)
    {
        _ShotCtrl = shotCtrl;
    }

    public Action<Action> AlterFinishedShot;
    public void FinishedShot()
    {
        /*if (_CallbackReceiver != null && !string.IsNullOrEmpty(_CallbackMethod) && _repeat <= 1)
        {
            _CallbackReceiver.SendMessage(_CallbackMethod, SendMessageOptions.DontRequireReceiver);
        }*/
        
        if (AlterFinishedShot != null)
        {
            AlterFinishedShot?.Invoke(() =>
            {
                _Shooting = false;
                OnFinishedShot?.Invoke();
            });
        }
        else
        {
            _Shooting = false;
            OnFinishedShot?.Invoke();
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

		// ubhBullet.power = ShotCtrl.power*ubhBullet.dmgMultiply;
   //      if (bossAtkPartern != null && bossAtkPartern.dmgMul > 0)
   //      {
			// ubhBullet.power *= bossAtkPartern.dmgMul;
   //      }
        ubhBullet.SetOwner(GetOwner());
        OnBulletReady?.Invoke(ubhBullet);
		// if (ShotCtrl.owner != null) ubhBullet.SetOwner(ShotCtrl.owner);

        return ubhBullet;
    }

    public virtual void ShotBullet(UbhBullet bullet, float speed, float angle, bool homing = false,
        Transform homingTarget = null, float homingAngleSpeed = 0f, bool wave = false, float waveSpeed = 0f,
        float waveRangeSize = 0f)
    {
        if (!(bullet == null))
        {
            if (bullet is IKnownShooter knownShooter)
            {
                knownShooter.SetShooter(this);
            }

            if (bulletAlignShot)
            {
                angle = Vector2.SignedAngle(Vector2.up, transform.up) + angle; //add rotate of parent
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

    private CharacterStatComponent owner;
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

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        LoadOwner();
        if(owner == characterStatComponent) return;
        if (owner != null && owner is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            owner = characterStatComponent;
        }
    }
}