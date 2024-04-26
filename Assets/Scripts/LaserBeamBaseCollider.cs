using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class LaserBeamBaseCollider : MonoBehaviour, IBulletDamageCtrl
{
    [Tooltip("Laser Hit Layer")] public LayerMask blockBy;

    [Tooltip("Allocate the The Laser Size")] [Range(5f, 50f)]
    public float maxLaserSize;

    [Space] [Tooltip("Emitter when laser collide with Enemy/EnemyHitLayer")]
    public GameObject laserHitEmitter;

    [Tooltip("Emitter when laser start firingr")]
    public GameObject laserMeltEmitter;

    public bool laserOn;

    private GameObject hitParticle;

    private GameObject meltParticle;

    public CharacterStatComponent owner;

    public Vector2 direction;
    public Vector2 Direction => direction != Vector2.zero ? direction : transform.up;

    public bool isEnemy;
    public bool isPlayer;

    private UbhBullet _bullet;

    public float laserWidthSize = 0.6f;
    public float cooldownHit = 0.5f;

    public float warmupTime = 0f;
    private float _currentWarmUp = 0f;


    public float NormalizeDisplayLaser => _blockNormalize < 0
        ? NormalizeWarmUp
        : _blockNormalize;

    public float NormalizeWarmUp => Mathf.Min(1, warmupTime <= 0 ? 1 : _currentWarmUp / warmupTime);

    private float _blockNormalize = -1;
    public Transform lengthLaserCtrl;

    private Vector3 RayBeginPos => transform.position;

    public bool IsCanBeBlock => blockBy.value != 0;

    private void Start()
    {
    }

    private void Awake()
    {
    }


    public void UpdateOwner()
    {
        if (_bullet == null)
        {
            _bullet = GetComponent<UbhBullet>();
        }

        if (transform.parent != null)
        {
            isEnemy = base.transform.parent.tag.Equals("Enemy");
            isPlayer = base.transform.parent.tag.Equals("Player");
        }
    }


    private void OnEnable()
    {
        if (IsCanBeBlock)
        {
            GetComponent<UbhBullet>().damageCtrl = this;
        }
        _currentWarmUp = 0f;
        if (lengthLaserCtrl)
        {
            //expect control by y scale
            lengthLaserCtrl.localScale = new Vector3(1, NormalizeDisplayLaser, 1);
        }
    }

    public void actvieLaser()
    {
        laserOn = true;
        if (_bullet != null)
        {
            _bullet.noLife = true;
            _bullet.OnShot?.Invoke();
        }

        //Invoke("deactiveLaser", rayDuration);
    }

    public void deactiveLaser()
    {
        laserOn = false;
    }

    private IBulletTarget _target;

    private void FixedUpdate()
    {
        if (laserOn)
        {
            if (lengthLaserCtrl)
            {
                // Debug.Log($"Laser Scale {NormalizeWarmUp}");
                //expect control by y scale
                lengthLaserCtrl.localScale = new Vector3(1, NormalizeDisplayLaser, 1);
            }

            _currentWarmUp += Time.deltaTime;

            CheckForBlock();
        }
        else if (!laserOn)
        {
            if (hitParticle != null)
            {
                UnityEngine.Object.Destroy(hitParticle);
            }

            if (meltParticle != null)
            {
                UnityEngine.Object.Destroy(meltParticle);
            }


            turnOfLaser();
        }
    }

    private void CheckForBlock(bool draw = false)
    {
        if (blockBy.value != -1) //default value
        {
            float distance = maxLaserSize * NormalizeWarmUp;

            // RaycastHit2D[] hits = Physics2D.RaycastAll(rayBeginPos.position, direction, distance, enemyHitLayer);
            
            // RaycastHit2D[] hits = Physics2D.CircleCastAll(RayBeginPos,
            //     (laserWidthSize / 2f) * transform.lossyScale.x,
            //     Direction, distance, blockBy);
            var hits = Physics2D.OverlapBoxAll((Vector2)RayBeginPos+Direction*distance/2f, new Vector2(laserWidthSize, distance),0, blockBy);
            // if (meltParticle == null && laserMeltEmitter != null)
            // {
            //     meltParticle =
            //         UnityEngine.Object.Instantiate(laserMeltEmitter, RayBeginPos, Quaternion.identity);
            //     meltParticle.transform.parent = base.transform;
            // }

            if (hits.Length > 0)
            {
                // Assume the first result is the closest hit initially
                var hitBulletTargets = hits.Select(x => x.gameObject.GetComponent<IBulletTarget>())
                    .Where(x => x != null);



                IBulletTarget closestTarget = null;
                Vector3 closestHit = Vector3.zero;
                float closestDistance = Mathf.Pow(maxLaserSize, 2f);

                foreach (var h in hitBulletTargets)
                {
                    var area = h as IArea;
                    var closestPoint = area.GetCollider().ClosestPoint(transform.position);
                    // float hitDistance = (((MonoBehaviour)h).transform.position - (Vector3)RayBeginPos).sqrMagnitude;
                    float hitDistance = (closestPoint - (Vector2)RayBeginPos).sqrMagnitude;

                    if (hitDistance < closestDistance)
                    {
                        // This result is closer, so update closestHit and closestDistance
                        closestTarget = h;
                        closestHit = closestPoint;
                        closestDistance = hitDistance;
                    }
                }

                _target = closestTarget;
                if (closestTarget != null)
                {
                    // var vToTarget = ((MonoBehaviour)closestTarget).transform.position - transform.position;
                    var vToTarget = closestHit - transform.position;
                    _blockNormalize = (Vector3.Dot(vToTarget, Direction)+0.1f) / maxLaserSize; //add 0.1f for avoid collider not contact
                }
                else
                {
                    _blockNormalize = -1f;
                }
            }
            else
            {
                _blockNormalize = -1f;
                _target = null;
            }
        }
    }

    private float GetNormalizeBlock(RaycastHit2D hit)
    {
        var vToTarget = hit.point - (Vector2)transform.position;
        return Vector3.Dot(vToTarget, Direction) / maxLaserSize;
    }


    private void laserNotColGlow()
    {
    }

    private void turnOfLaser()
    {
    }

    public UnityEvent OnStopLaser;

    public void Reset()
    {
        if (hitParticle != null)
        {
            UnityEngine.Object.Destroy(hitParticle);
        }

        if (meltParticle != null)
        {
            UnityEngine.Object.Destroy(meltParticle);
        }

        OnStopLaser?.Invoke();

        //turnOfLaser();
        _currentWarmUp = 0f;
        _blockNormalize = -1;
        deactiveLaser();
    }

    private void OnDisable()
    {
    }


    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        if (owner == characterStatComponent) return;
        if (owner != null && owner is CharacterStatComponentAgent ownerAgent)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            owner = characterStatComponent;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, direction);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        var center = transform.position;
        var centerLeft = transform.position + -transform.right * laserWidthSize / 2f;
        var centerRight = transform.position + transform.right * laserWidthSize / 2f;
        var laserSize = (Application.isPlaying ? NormalizeWarmUp : 1) * maxLaserSize;
        var farLeft = centerLeft + transform.up * laserSize;
        var farRight = centerRight + transform.up * laserSize;

        Gizmos.DrawLine(centerLeft, centerRight);
        Gizmos.DrawLine(centerLeft, farLeft);
        Gizmos.DrawLine(centerRight, farRight);
        Gizmos.DrawLine(farLeft, farRight);
    }

    public bool IsDmgOnImpact(IBulletTarget target)
    {
        CheckForBlock();
        return target == _target;
    }

    public bool IsCanHit(IBulletTarget damageCollider)
    {
        if (!IsCanBeBlock) return true;
        CheckForBlock(true);
        return damageCollider == _target;
    }

    public void OnActive(UbhBullet ubhBullet)
    {
    }

    public void OnDeActive()
    {
    }
}