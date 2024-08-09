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

public class LaserBeamBaseCollider : MonoBehaviour,IBulletDamageCtrl
{
    [Tooltip("Laser Hit Layer")] public LayerMask blockBy;

    [Tooltip("Allocate the The Laser Size")] [Range(5f, 50f)]
    public float maxLaserSize;
    public float MaxLaserSize => maxLaserSize * transform.lossyScale.y;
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
            GetComponent<UbhBullet>().damageCtrl = new WrapperMonoBulletDamageCtrl()
            {
                monoBulletDamageCtrl = this
            };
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

    private void CheckForBlock1(bool draw = false)
    {
        if (blockBy.value != -1) //default value
        {
            float distance = MaxLaserSize * NormalizeWarmUp;

            // RaycastHit2D[] hits = Physics2D.RaycastAll(rayBeginPos.position, direction, distance, enemyHitLayer);

            RaycastHit2D[] hits = Physics2D.BoxCastAll(RayBeginPos,
                new Vector2((laserWidthSize) * transform.lossyScale.x, 1f), 0f,
                Direction, distance, blockBy);


            if (draw && hits.Length == 0)
            {
                Debug.Log($"Laser Failed catch target {GetInstanceID()}");
                Vector2 size = new Vector2((laserWidthSize) * transform.lossyScale.x, distance);
                Vector2 RayBeginPos2D = RayBeginPos; // Cast to Vector2
                RaycastHit2D[] hitsf = Physics2D.BoxCastAll(RayBeginPos2D, size, 0f, Direction, distance / 2f, blockBy);

// Calculating corners of the box
                Vector2 topLeft = RayBeginPos2D + Vector2.left * size.x / 2 + Vector2.up * size.y / 2;
                Vector2 topRight = topLeft + Vector2.right * size.x;
                Vector2 bottomLeft = topLeft - Vector2.up * size.y;
                Vector2 bottomRight = bottomLeft + Vector2.right * size.x;

// Draw the top and bottom sides of the box
                Debug.DrawLine(topLeft, topRight);
                Debug.DrawLine(bottomLeft, bottomRight);

// Draw the direction of the cast
                Vector2 endPos = RayBeginPos2D + Direction.normalized * distance / 2f;
                Debug.DrawLine(RayBeginPos2D, endPos, Color.green);

// Draw BoxCast lines for hits
                foreach (var hit in hitsf)
                {
                    Debug.DrawLine(RayBeginPos2D, hit.point, Color.red);
                }
                // Debug.Break();
            }

            if (hits.Length > 0)
            {
                IBulletTarget checkTarget = null;
                IBulletTarget closestTarget = null;
                // Assume the first hit is the closest for now
                RaycastHit2D closestHit = hits[0];
                float closestDistance = MaxLaserSize;
                // Iterate over the rest of the hits to find the closest one
                foreach (var hit in hits)
                {
                    if (!hit.collider.TryGetComponent(out checkTarget)) continue;
                    float hitDistance = (hit.point - (Vector2)RayBeginPos).magnitude;
                    if (hitDistance < closestDistance)
                    {
                        closestHit = hit;
                        closestDistance = hitDistance;
                        closestTarget = checkTarget;
                    }
                }

                _target = closestTarget;
                if (closestTarget != null)
                {
                    // var vToTarget = ((MonoBehaviour)closestTarget).transform.position - transform.position;
                    var vToTarget = closestHit.point - (Vector2)transform.position;
                    // Debug.DrawLine(transform.position,closestHit.point,Color.red,5f);
                    _blockNormalize =
                        (Vector3.Dot(vToTarget, Direction) + 0.1f) /
                        MaxLaserSize; //add 0.1f for avoid collider not contact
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

    public Collider2D colliderDamage;

    private void CheckForBlock(bool draw = false)
    {
        if (blockBy.value != -1) //default value
        {
            IBulletTarget closestTarget = null;

            Vector3 closestHit = Vector3.zero;
            float closestDistance = Mathf.Pow(MaxLaserSize, 2f);


            ContactFilter2D contactFilter = new ContactFilter2D();
            contactFilter.SetLayerMask(blockBy);
            List<Collider2D> results = new List<Collider2D>();
            contactFilter.useTriggers = true;
            int numResults = colliderDamage.OverlapCollider(contactFilter, results);
            foreach (var result in results)
            {
                if (result.TryGetComponent(out IBulletTarget bulletTarget))
                {
                    ColliderDistance2D colliderDistance = colliderDamage.Distance(result);
                    if (colliderDistance.isOverlapped)
                    {
                        Vector2 contactPoint = colliderDistance.pointA;
                        float hitDistance = (contactPoint - (Vector2)RayBeginPos).sqrMagnitude;

                        if (hitDistance < closestDistance)
                        {
                            // This result is closer, so update closestHit and closestDistance
                            closestTarget = bulletTarget;
                            closestHit = contactPoint;
                            closestDistance = hitDistance;
                        }
                    }
                }
            }


            _target = closestTarget;
            if (closestTarget != null)
            {
                // var vToTarget = ((MonoBehaviour)closestTarget).transform.position - transform.position;
                var vToTarget = closestHit - transform.position;
                Debug.DrawLine(transform.position, closestHit, Color.green);
                _blockNormalize =
                    (Vector3.Dot(vToTarget, Direction) + 0.1f) / MaxLaserSize; //add 0.1f for avoid collider not contact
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

    private void CheckForBlock3(bool draw = false)
    {
        if (blockBy.value != -1) //default value
        {
            float distance = MaxLaserSize;

            // RaycastHit2D[] hits = Physics2D.RaycastAll(rayBeginPos.position, direction, distance, enemyHitLayer);

            // RaycastHit2D[] hits = Physics2D.CircleCastAll(RayBeginPos,
            //     (laserWidthSize / 2f) * transform.lossyScale.x,
            //     Direction, distance, blockBy);
            // var hits = Physics2D.OverlapBoxAll((Vector2)RayBeginPos+Direction*distance/2f, new Vector2(laserWidthSize, distance),0, blockBy);
            // if (meltParticle == null && laserMeltEmitter != null)
            // {
            //     meltParticle =
            //         UnityEngine.Object.Instantiate(laserMeltEmitter, RayBeginPos, Quaternion.identity);
            //     meltParticle.transform.parent = base.transform;
            // }

            Vector2 boxCenter = (Vector2)RayBeginPos + Direction * distance / 2f;
            Vector2 boxSize = new Vector2(laserWidthSize, distance);
            float angle = 0; // You can adjust box rotation here

            /*Vector2 topLeft = boxCenter + RotateVector(new Vector2(-boxSize.x / 2, boxSize.y / 2), angle);
            Vector2 topRight = boxCenter + RotateVector(new Vector2(boxSize.x / 2, boxSize.y / 2), angle);
            Vector2 bottomRight = boxCenter + RotateVector(new Vector2(boxSize.x / 2, -boxSize.y / 2), angle);
            Vector2 bottomLeft = boxCenter + RotateVector(new Vector2(-boxSize.x / 2, -boxSize.y / 2), angle);

            Debug.DrawLine(topLeft, topRight, Color.red);
            Debug.DrawLine(topRight, bottomRight, Color.red);
            Debug.DrawLine(bottomRight, bottomLeft, Color.red);
            Debug.DrawLine(bottomLeft, topLeft, Color.red);*/

            var hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, angle, blockBy);
            /*if (draw == true && hits.Length == 0)
            {
                Debug.Break();
            }*/

            if (hits.Length > 0)
            {
                IBulletTarget targetCheck = null;

                IBulletTarget closestTarget = null;

                Vector3 closestHit = Vector3.zero;
                float closestDistance = Mathf.Pow(MaxLaserSize, 2f);


                foreach (var h in hits)
                {
                    targetCheck = h.gameObject.GetComponent<IBulletTarget>();
                    if (targetCheck == null) continue;
                }

                // Assume the first result is the closest hit initially
                var hitBulletTargets = hits.Select(x => x.gameObject.GetComponent<IBulletTarget>())
                    .Where(x => x != null);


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
                    Debug.DrawLine(transform.position, closestHit, Color.green);
                    _blockNormalize =
                        (Vector3.Dot(vToTarget, Direction) + 0.1f) /
                        MaxLaserSize; //add 0.1f for avoid collider not contact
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

    private Vector2 RotateVector(Vector2 vec, float angle)
    {
        var rad = angle * Mathf.Deg2Rad;
        var sin = Mathf.Sin(rad);
        var cos = Mathf.Cos(rad);
        return new Vector2(cos * vec.x - sin * vec.y, sin * vec.x + cos * vec.y);
    }

    private float GetNormalizeBlock(RaycastHit2D hit)
    {
        var vToTarget = hit.point - (Vector2)transform.position;
        return Vector3.Dot(vToTarget, Direction) / MaxLaserSize;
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
        var laserSize = (Application.isPlaying ? NormalizeWarmUp : 1) * MaxLaserSize;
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
        // Debug.DrawLine(transform.position,((MonoBehaviour)damageCollider).transform.position,Color.green);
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

[System.Serializable]
public class WrapperMonoBulletDamageCtrl : IBulletDamageCtrl
{
    public MonoBehaviour monoBulletDamageCtrl;

    public bool IsDmgOnImpact(IBulletTarget target)
    {
        return (monoBulletDamageCtrl as IBulletDamageCtrl)?.IsDmgOnImpact(target) ?? false;
    }

    public bool IsCanHit(IBulletTarget damageCollider)
    {
        return (monoBulletDamageCtrl as IBulletDamageCtrl)?.IsCanHit(damageCollider) ?? false;
    }

    public void OnActive(UbhBullet ubhBullet)
    {
        (monoBulletDamageCtrl as IBulletDamageCtrl)?.OnActive(ubhBullet);
    }

    public void OnDeActive()
    {
        (monoBulletDamageCtrl as IBulletDamageCtrl)?.OnDeActive();
    }
}