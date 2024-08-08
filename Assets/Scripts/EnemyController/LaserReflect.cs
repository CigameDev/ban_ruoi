using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserReflect : MonoBehaviour
{
    public int maxCount = 3;
    public int reflectCount = 0;
    public Vector3 startPos;
    public Vector3 reflectDir;
    public LayerMask reflectLayer;
    public LayerMask enemyHitLayer;
    public CharacterStatComponent owner;
    [SerializeField] private LineRenderer line;

    [Tooltip("Emitter when laser collide with Enemy/EnemyHitLayer")]
    public GameObject laserHitEmitter;
    private GameObject hitParticle;
    private float hitDuration;
    public float power;
    public WeaponEffect weaponEffect;
    public GameObject laserBeamPrefab;

    private List<int> listHit = new();
    private List<Transform> listLaserBeams = new();
    // Start is called before the first frame update
    void Start()
    {
        line.positionCount = maxCount + 1;
        line.SetPosition(0, transform.position);
        CastRay(transform.position, transform.up);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        line.SetPosition(0, transform.position);
        
    }

    private void OnEnable()
    {

        /*reflectCount = 0;
        startPos = transform.position;*/
        line.positionCount = maxCount + 1;
        line.SetPosition(0, transform.position);
        CastRay(transform.position, transform.up);
    }

    private void OnDisable()
    {
        listHit.Clear();
        reflectCount = 0;
        reflectDir = Vector3.zero;
        if(hitParticle != null) hitParticle.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        reflectCount = 0;
        reflectDir = Vector3.zero;
    }

    public Vector3 GetDirection()
    {
        if (reflectCount > 0) return reflectDir;
        var dir = (transform.position - startPos);
        return dir;
    }

    private void CastRay(Vector3 rayPos, Vector3 rayDir)
    {
        var pos = rayPos;
        var dir = rayDir;
        
        for (var i = 0; i < maxCount; i++)
        {
            CheckHitTarget(pos, dir);
            var hits = Physics2D.RaycastAll(pos, dir, 20f, reflectLayer);
            if (hits.Length > 0)
            {
                var hit = hits[hits.Length - 1];
                pos = hit.point;
                dir = Vector3.Reflect(dir, hit.normal).normalized;
                /*line.SetPosition(i + 1, hit.point);
                line.startWidth = 1f;
                line.endWidth = 1f;*/
                CastBeam(pos, dir, i);
            }
            else
            {
                line.SetPosition(i + 1, dir * 10f);
            }
            
        }
    }

    private void CastBeam(Vector3 position, Vector3 dir, int index)
    {
        if (laserBeamPrefab == null) return;
        //var angle = UbhUtil.GetAngleFromTwoPosition(position, dir, UbhUtil.AXIS.X_AND_Y);
        var angle = Vector2.SignedAngle(Vector2.up, dir);
        Transform beam = null;
        if(index >= listLaserBeams.Count)
        {
            var beamObj = laserBeamPrefab.Spawn(transform);
            beamObj.SetActive(true);
            listLaserBeams.Add(beamObj.transform);
            beam = beamObj.transform;
        } else
        {
            beam = listLaserBeams[index];
            
        }

        beam.SetEulerAnglesZ(angle + 180);
        beam.position = position;
    }

    private void CheckHitTarget(Vector3 pos, Vector3 dir)
    {
        RaycastHit2D hitTarget = Physics2D.Raycast(pos, dir, 20f, enemyHitLayer);
        
        if (hitTarget.collider != null)
        {
            var hitId = hitTarget.collider.gameObject.GetInstanceID();
            var foundIndex = listHit.FindIndex(h => h == hitId);
            if (foundIndex > -1) return;
            hitDuration += Time.deltaTime;
            if (!hitTarget.collider.tag.Equals("Edge"))
            {
                Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
                float x3 = vector.x;
                Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
                float num = x3 - vector2.x;
                if (hitParticle == null)
                {
                    hitParticle = UnityEngine.Object.Instantiate(laserHitEmitter, hitTarget.point, Quaternion.identity, base.transform);
                }
                if (hitParticle != null)
                {
                    hitParticle.transform.position = hitTarget.point;
                }
                
                if (hitTarget.collider.tag.Equals("Player"))
                {
                    /*if (hitDuration >= 0.15)
                    {*/
                        hitDuration = 0;
                        var damageResult = DamageCalculator.DamageCalculation(owner, 
                            hitTarget.collider.gameObject.GetComponent<IDamager>()?.GetOwner());
                        var healthManager = hitTarget.collider.GetComponent<HealthManager>();
                        if (healthManager != null)
                        {
                            healthManager.TakeDamage(damageResult.damageAmount, hitTarget.transform.position, owner.alignmentProvider, damageResult);
                        }
                        hitParticle.gameObject.SetActive(true);
                        listHit.Add(PlaneController.Instance.gameObject.GetInstanceID());
                    //}
                }
                else if (hitTarget.collider.tag.Equals("Enemy"))
                {
                    var damageResult = DamageCalculator.DamageCalculation(owner, 
                            hitTarget.collider.gameObject.GetComponent<IDamager>()?.GetOwner());
                    var healthManager = hitTarget.collider.GetComponent<HealthManager>();
                    if (healthManager != null)
                    {
                        healthManager.TakeDamage(damageResult.damageAmount, transform.position, owner.alignmentProvider, damageResult);
                    }
                    hitTarget.collider.GetComponent<DamageEffectManager>().TakeEffect(weaponEffect, owner, hitTarget.point);
                    listHit.Add(hitTarget.collider.gameObject.GetInstanceID());
                }
            }
        }
    }

    public void UpdatePower(float dmg)
    {
        power = dmg;
    }

    public void SetOwner(CharacterStatComponent _owner)
    {
        owner = _owner;
    }

}
