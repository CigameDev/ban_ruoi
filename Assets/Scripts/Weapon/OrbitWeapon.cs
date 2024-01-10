using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitWeapon : BaseWeapon, IWeapon
{
    public BaseWeaponEffect baseWeaponEffect;

    public float radius = 2f;

    public float speedMultiply;

    public Transform parentTransform;

    public GameObject orbitPrefab;

    // The time at which the animation started.
    private float startTime;

    private List<OrbitEffect> listOrbits = new();

    private Animator orbitAnimator;

    private WeaponSettings settings;

    public void DealDamage(Transform target)
    {
        
    }

    public void RemoveEvents()
    {

    }

    public void SetEvents()
    {
    }

    private void ApplySettings()
    {
        settings = GameServiceManager.Instance.weaponSettings;
        radius = settings.circleRadius;
        speedMultiply = settings.circleSpeedMultiply;
        if (settings.circlePrefab != null)
        {
            orbitPrefab = settings.circlePrefab;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        SetEvents();
        //StartCoroutine("LaunchOrbit");
        transform.SetParent(PlaneController.Instance.transform);
        transform.SetLocalPosition(0,0,0);
        StartCoroutine("SetEffectToChild");
        

    }

    IEnumerator SetEffectToChild()
    {
        yield return new WaitUntil(()=> weaponEffect != WeaponEffect.None);
        baseWeaponEffect.SetWeaponEffect(weaponEffect);
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    public override void SetWeaponEffect(WeaponEffect effect)
    {
        base.SetWeaponEffect(effect);
        var orbitObj = Instantiate(orbitPrefab, parentTransform);
        var orbitEffect = orbitObj.GetComponent<OrbitEffect>();
        orbitEffect.SetWeaponEffect(effect);
        listOrbits.Add(orbitEffect);
        ApplySettings();
        SetOrbitPosition();
        SetOrbitSpeed();
        var planeStatComp = PlaneController.Instance.GetComponent<CharacterStatComponent>(); // apply stat damage base and multiply
        UpdateBaseStats(planeStatComp);
        weaponStats.RemoveAllBuff();
        weaponStats.AddBuff(settings.circleStatModifiers);
        orbitEffect.SetOwner(planeStatComp);
        orbitEffect.SetWeaponStats(weaponStats);
        //StartCoroutine(LaunchOrbit());
    }

    private void SetOrbitPosition()
    {
        float angle = 360 / listOrbits.Count;
        angle = ConvertToDegree(angle);
        for (var i = 0; i < listOrbits.Count; i++)
        {
            var offset = new Vector3(Mathf.Sin(angle*i), Mathf.Cos(angle*i),0f)*radius;
            listOrbits[i].transform.localPosition = offset;
        }
    }

    IEnumerator LaunchOrbit()
    {
        yield return new WaitForEndOfFrame();
        float selfFrameCnt = 0f;
        var dir = 1;
        var basePos = PlaneController.Instance.transform.position;
        var curPos = basePos + Vector3.up * dir * radius;
        var curvePoint = basePos + Vector3.left * dir * 0.1f;
        var target = basePos + Vector3.down * dir * radius;
        while (true)
        {
            if (PlaneController.Instance.transform.position != basePos)
            {
                var offset = PlaneController.Instance.transform.position - basePos;
                basePos = PlaneController.Instance.transform.position;
                curPos = basePos + Vector3.up * dir * radius;
                curvePoint = basePos + Vector3.left * dir * 0.1f;
                target = basePos + Vector3.down * dir * radius;
                base.transform.position += offset;
                yield return new WaitForEndOfFrame();
                //continue;
            }
            var lastPos = transform.position;
            selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * speedMultiply;
            if (selfFrameCnt < 1f)
            {
                var startRelativeCenter = curPos - curvePoint;
                var endRelativeCenter = target - curvePoint;

                base.transform.position = basePos + Vector3.Slerp(startRelativeCenter, endRelativeCenter, selfFrameCnt);
                float angleFromTwoPosition = GetZangleFromTwoPosition(lastPos, transform.position);
                base.transform.SetEulerAnglesZ(angleFromTwoPosition);
            }
            else
            {
                dir = -1 * dir;
                curPos = basePos + Vector3.up * dir * radius;
                curvePoint = basePos + Vector3.left * dir * 0.1f;
                target = basePos + Vector3.down * dir * radius;
                selfFrameCnt = 0;
            }

            yield return 0;
        }
    }

    private float GetZangleFromTwoPosition(Vector3 fromTrans, Vector3 toTrans)
    {
        if (fromTrans == null || toTrans == null)
        {
            return 0f;
        }
        Vector3 position = toTrans;
        float x = position.x;
        Vector3 position2 = fromTrans;
        float y = x - position2.x;
        Vector3 position3 = toTrans;
        float y2 = position3.y;
        Vector3 position4 = fromTrans;
        float x2 = y2 - position4.y;
        float angle = Mathf.Atan2(y, x2) * 57.29578f;
        return 0f - UbhUtil.Get360Angle(angle);
    }

    public float ConvertToDegree(float angle)
    {
        return (float)(System.Math.PI / 180) * angle;
    }

    private void SetOrbitSpeed()
    {
        if(orbitAnimator == null)
        {
            orbitAnimator = GetComponent<Animator>();
        }
        orbitAnimator.speed = speedMultiply;
    }
}
