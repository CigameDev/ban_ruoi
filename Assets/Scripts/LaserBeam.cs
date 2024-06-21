using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;

public class LaserBeam : MonoBehaviour
{
    [Tooltip("Laser instantiate position")]
    public Transform rayBeginPos;

    [Tooltip("Laser Hit Layer")] public LayerMask enemyHitLayer;

    [Tooltip("Allocate the The Laser Size")] [Range(5f, 50f)]
    public float maxLaserSize;

    [Range(1f, 20f)] public float laserGlowMultiplier;

    [Space] [Tooltip("Emitter when laser collide with Enemy/EnemyHitLayer")]
    public GameObject laserHitEmitter;

    [Tooltip("Emitter when laser start firingr")]
    public GameObject laserMeltEmitter;

    [Tooltip("Laser Damage amount for enemy")]
    public int laserDamage;

    [Tooltip("Laser Firing Duration")] public float rayDuration;

    [Tooltip("The Laser Glow Sprite")] public Transform laserGlow;

    [Tooltip("The Launcher Sprite")] public GameObject launcher;

    public bool laserOn;

    private LineRenderer lineRenderer;

    private Animator theAnimator;

    private float length;

    private float lerpTime = 1f;

    private float currentLerpTime;

    private GameObject hitParticle;

    private GameObject meltParticle;

    private Vector2 endPos;

    private bool canFire = true;

    public float power;

    public GameObject Eff;

    public WeaponEffect weaponEffect;

    public CharacterStatComponent owner;
    private float dmgMultiply;

    private Vector2 direction;

    private float hitDuration;

    public bool hideLineRenderer;

    private List<int> listHit = new();

    public bool isEnemy;
    public bool isPlayer;

    private UbhBullet _bullet;

    public float laserWidthSize = 0.6f;
    public float cooldownHit = 0.5f;

    public GameObject _laserBeam;

    public float warmupTime = 0f;
    private float _currentWarmUp = 0f;

    public bool canBeBlock;
    public float NormalizeWarmUp => _blockNormalize < 0
        ? Mathf.Min(1, warmupTime <= 0 ? 1 : _currentWarmUp / warmupTime)
        : _blockNormalize;

    private float _blockNormalize = -1;
    public Transform lengthLaserCtrl;

    public bool hasAimingPhase;

    public EffectItem effectItem;


    private void Start()
    {
        AppySettings();
        laserGlow.gameObject.SetActive(value: false);
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
        lineRenderer.sortingOrder = 5;
        theAnimator = GetComponent<Animator>();
        power = dmgMultiply * Manager.Instance.baseDamage;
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

    /*
    private MonoBehaviour lastTarget;

    private void OnBulletTargetChanged()
    {
        if (_bullet.dictMemoryBulletTargets.Count == 0)
        {
            _blockNormalize = -1;
            return;
        }

        float shortest = 1f;
        IBulletTarget closestTarget = null;
        foreach (var t in _bullet.dictMemoryBulletTargets)
        {
            if(_bullet._memoryRemoveTargets.Contains(t.Key)) continue;
            var targetPos = ((MonoBehaviour)t.Key).transform.position;
            var vToTarget = targetPos - transform.position;
            float scalarProjection = Vector3.Dot(vToTarget, transform.up) / maxLaserSize;
             Debug.Log($"Closest Target check {((MonoBehaviour)t.Key).GetInstanceID()}");
            if (scalarProjection < shortest)
            {
                closestTarget = t.Key;
                shortest = scalarProjection;
            }
        }

        if (closestTarget != null)
        {
            if (lastTarget != null && lastTarget != (MonoBehaviour)closestTarget)
            {
                Debug.Log("Closest Target Change Target");
            }
            lastTarget = (MonoBehaviour)closestTarget;
        }
        Debug.Log(
            $"Closest Target is {_bullet.dictMemoryBulletTargets.Count} {(closestTarget == null ? "None" : ((MonoBehaviour)closestTarget).GetInstanceID())}");
        // Debug.DrawLine(transform.position,((MonoBehaviour)closestTarget).transform.position,Color.red,1f);
       
        _blockNormalize = shortest;
    }*/


    private void OnEnable()
    {
        _currentWarmUp = 0f;
        if (lengthLaserCtrl)
        {
            //expect control by y scale
            lengthLaserCtrl.localScale = new Vector3(1, NormalizeWarmUp, 1);
        }

    }

    public void actvieLaser()
    {
        if ((bool)Eff)
        {
            Eff.SetActive(value: true);
        }

        laserOn = true;
        listHit.Clear();
        if (_bullet != null)
        {
            _bullet.noLife = true;
            _bullet.OnShot?.Invoke();
        }
        OnStartLaser?.Invoke();
        //Invoke("deactiveLaser", rayDuration);
    }

    public void deactiveLaser()
    {
        laserOn = false;
        if (isEnemy)
        {
            theAnimator?.SetBool("startLaser", value: false);
        }

        if ((bool)Eff)
        {
            Eff.SetActive(value: false);
        }
    }

    private void Update()
    {
        if (lengthLaserCtrl)
        {
            // Debug.Log($"Laser Scale {NormalizeWarmUp}");
            //expect control by y scale
            lengthLaserCtrl.localScale = new Vector3(1, NormalizeWarmUp, 1);
        }

        FireLaser();
        if (laserOn)
        {
            _currentWarmUp += Time.deltaTime;
            float distance = maxLaserSize * NormalizeWarmUp;
            direction = default(Vector2);
            if (isEnemy)
            {
                Vector3 position = rayBeginPos.position;
                float x = position.x;
                Vector3 position2 = base.transform.position;
                endPos = new Vector2(x, position2.y - maxLaserSize);
                direction = Vector2.down;
                direction = transform.up;
                endPos = direction * maxLaserSize;
            }
            else if (isPlayer)
            {
                Vector3 position3 = rayBeginPos.position;
                float x2 = position3.x;
                Vector3 position4 = base.transform.position;
                endPos = new Vector2(x2, position4.y + maxLaserSize);
                direction = Vector2.up;
            }

            lineRenderer.enabled = true;
            if (!hideLineRenderer)
            {
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, transform.position + transform.up * 15f);
            }


            // RaycastHit2D[] hits = Physics2D.RaycastAll(rayBeginPos.position, direction, distance, enemyHitLayer);
            RaycastHit2D[] hits = Physics2D.CircleCastAll(rayBeginPos.position,
                (laserWidthSize / 2f) * transform.lossyScale.x,
                direction, distance, enemyHitLayer);
            if (meltParticle == null && laserMeltEmitter != null)
            {
                meltParticle =
                    UnityEngine.Object.Instantiate(laserMeltEmitter, rayBeginPos.position, Quaternion.identity);
                meltParticle.transform.parent = base.transform;
            }

            if (_laserBeam != null)
            {
                _laserBeam.gameObject.SetActive(true);
            }

            for (var i = 0; i < hits.Length; i++)
            {
                var hit = hits[i];
                if (hit.collider != null && CheckCanHit(hit.collider))
                {
                    // hitDuration += Time.deltaTime;
                    if (!hit.collider.tag.Equals("Edge"))
                    {
                        if (!hideLineRenderer)
                        {
                            /*lineRenderer.SetPosition(0, transform.position);
                            lineRenderer.SetPosition(1, hit.point);*/
                        }

                        Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
                        float x3 = vector.x;
                        Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
                        float num = x3 - vector2.x;
                        hit = laserColGlow(hit, Vector2.Distance(hit.point, rayBeginPos.position) * 4f);
                        if (hitParticle == null)
                        {
                            hitParticle = UnityEngine.Object.Instantiate(laserHitEmitter, hit.point,
                                Quaternion.identity, base.transform);
                        }

                        if (hitParticle != null)
                        {
                            hitParticle.transform.position = hit.point;
                        }

                        if (hit.collider.tag.Equals("Player") && _bullet != null)
                        {
                            // PlaneController.Instance.OnHit(power);
                            //                      if (hitDuration >= 0.1)
                            // {
                            // 	hitDuration = 0;
                            var damageResult = DamageCalculator.DamageCalculation(owner,
                                hit.collider.gameObject.GetComponent<IDamager>()?.GetOwner());
                            var healthManager = hit.collider.GetComponent<HealthManager>();
                            if (healthManager != null)
                            {
                                healthManager.TakeDamage(damageResult?.damageAmount ?? 0, hit.transform.position,
                                    owner.alignmentProvider, damageResult);
                            }
                            // listHit.Add(PlaneController.Instance.gameObject.GetInstanceID());
                            // }
                        }
                        else if (hit.collider.tag.Equals("Enemy") && _bullet != null)
                        {
                            // _bullet.HitTarget(hit.collider.GetComponent<EnemyController>());
                            var damageResult = DamageCalculator.DamageCalculation(owner,
                                hit.collider.gameObject.GetComponent<IDamager>()?.GetOwner());
                            var healthManager = hit.collider.GetComponent<HealthManager>();
                            if (healthManager != null)
                            {
                                healthManager.TakeDamage(damageResult?.damageAmount ?? 0, transform.position,
                                    owner.alignmentProvider, damageResult);
                            }

                            var enemyDmgEffect = hit.collider.GetComponent<DamageEffectManager>();
                            if (enemyDmgEffect != null) enemyDmgEffect.TakeEffect(weaponEffect, owner, hit.point);
                            // listHit.Add(hit.collider.gameObject.GetInstanceID());
                        }
                    }
                }
                else
                {
                    if (hitParticle != null)
                    {
                        UnityEngine.Object.Destroy(hitParticle);
                    }

                    float num2 = _lerpLaser();
                    Vector2 v = Vector2.Lerp(rayBeginPos.position, endPos, num2 * 3f);
                    if (!hideLineRenderer)
                    {
                        lineRenderer.SetPosition(0, rayBeginPos.position);
                        lineRenderer.SetPosition(1, v);
                    }

                    if (_laserBeam != null)
                    {
                        _laserBeam.gameObject.SetActive(false);
                    }

                    laserNotColGlow();
                }
            }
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

            if (_laserBeam != null)
            {
                _laserBeam.gameObject.SetActive(false);
            }

            turnOfLaser();
            laserGlow.gameObject.SetActive(value: false);
        }
    }


    private void laserNotColGlow()
    {
        if (!laserGlow.gameObject.activeInHierarchy)
        {
            //laserGlow.gameObject.SetActive(value: true);
        }

        float t = _lerpLaser();
        float b = endPos.y + maxLaserSize * laserGlowMultiplier;
        Vector3 localScale = laserGlow.localScale;
        float y = Mathf.Lerp(localScale.y, b, t);
        Transform transform = laserGlow;
        Vector3 localScale2 = laserGlow.localScale;
        transform.localScale = new Vector2(localScale2.x, y);
    }

    private void FireLaser()
    {
        if (canFire && _bullet != null && !hasAimingPhase)
        {
            theAnimator.SetBool("startLaser", value: true);
            canFire = false;
            actvieLaser();
            Invoke("enableFiring", rayDuration + 2f);
        }
    }

    private RaycastHit2D laserColGlow(RaycastHit2D hit, float distance)
    {
        if (!laserGlow.gameObject.activeInHierarchy)
        {
            //laserGlow.gameObject.SetActive(value: true);
        }

        Transform transform = laserGlow;
        Vector3 localScale = laserGlow.localScale;
        transform.localScale = new Vector2(localScale.x, distance);
        return hit;
    }

    private float _lerpLaser()
    {
        currentLerpTime += Time.deltaTime;
        if (currentLerpTime > lerpTime)
        {
            currentLerpTime = lerpTime;
        }

        return currentLerpTime / lerpTime;
    }

    private void enableFiring()
    {
        canFire = true;
    }

    private void turnOfLaser()
    {
        Vector2 b = lineRenderer.GetPosition(0);
        Vector2 a = lineRenderer.GetPosition(1);
        length = (a - b).magnitude;
        float t = _lerpLaser();
        Vector2 v = Vector2.Lerp(a, b, t);
        if (length > 0.3f)
        {
            lineRenderer.SetPosition(1, v);
            return;
        }

        lineRenderer.enabled = false;
        currentLerpTime = 0f;
    }

    public UnityEvent OnStartLaser;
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
        laserGlow.gameObject.SetActive(value: false);
        _currentWarmUp = 0f;
        SetLauncherActive(false);
        deactiveLaser();
    }

    public UnityEvent OnPreStopLaser;

    public void StopLaser(float delay)
    {
        OnPreStopLaser?.Invoke();
        if (delay > 0)
        {
            StartCoroutine(DoActionDelay(delay,Reset));
        }
        else
        {
            Reset();
        }
    }
    
    
    private IEnumerator DoActionDelay(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

    private void OnDisable()
    {
        memoryHitTarget.Clear();
    }

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
    }

    public void SetLauncherActive(bool active)
    {
        if (launcher == null) return;
        launcher.SetActive(active);
    }

    private void AppySettings()
    {
        var settings = GameServiceManager.Instance.weaponSettings;
        dmgMultiply = settings.laserDmgMultiply;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, direction);
    }

    public void UpdatePower(float dmg)
    {
        UpdateOwner();
        power = dmg;
    }

    private bool CheckCanHit(Collider2D collider)
    {
        return false;
        // var hitId = collider.gameObject.GetInstanceID();
        // var foundIndex = listHit.FindIndex(h => h == hitId);
        // return foundIndex == -1;

        var hitId = collider.gameObject.GetInstanceID();
        float prevTime = Time.time;
        if (!memoryHitTarget.Keys.Contains(hitId))
        {
            memoryHitTarget.Add(hitId, Time.time);
            return true;
        }
        else
        {
            prevTime = memoryHitTarget[hitId];
            if (Time.time - prevTime >= cooldownHit)
            {
                memoryHitTarget[hitId] = Time.time;
                return true;
            }
        }

        return false;
    }

    private Dictionary<int, float> memoryHitTarget = new Dictionary<int, float>();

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
}