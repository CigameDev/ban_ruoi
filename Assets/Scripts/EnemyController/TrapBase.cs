using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapBase : MonoBehaviour
{

    [HideInInspector] public float dmgMultiplier = 1f;

    [SerializeField] protected float speed;
    private float localScale;
    private float scale;


    public float maxHp;
    public float _Hp;

    protected float shakeTimer = -1;

    protected void Awake()
    {
        localScale = this.transform.localScale.x;
    }

    protected void OnEnable()
    {
        //speed += UnityEngine.Random.Range(-0.3f, 0.3f);
        scale = localScale * (1 + UnityEngine.Random.Range(-0.2f, 0.1f));
        this.gameObject.transform.localScale = Vector3.one * scale;
    }

    public void SetHP(float hp)
    {
        maxHp = hp;
        _Hp = hp;
    }

    public void SetSpeed(float s)
    {
        speed = s;
    }

    private void Update()
    {
        Move();
    }
    private void Move()
    {
        transform.Translate(Vector2.down*speed *Time.deltaTime);
    }

    protected void OnTriggerEnter2D(Collider2D c)
    {
        if(c.CompareTag("PlayerBullet"))
        {
            Vector3 position = c.transform.position;
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.gameObject);
            if (position != Vector3.zero)
            {
                VfxManager.instance.SpawnExplosionBulletPlayer(position);
                shakeTimer = 1f;
                //BulletController component = c.GetComponent<BulletController>();
                var bulletPower = PlaneController.Instance.outputDamage;
                HitEnemy(bulletPower);
            }
        }    
        else if(c.CompareTag("Blast"))
        {
            HitEnemy(c.GetComponent<BlastEffect>()._Power);
        }    
        else if(c.CompareTag("Orbit"))
        {
            var orbitEffect = c.GetComponent<OrbitEffect>();
            HitEnemy(orbitEffect.GetBaseWeapon()._Power);
        }    
        else if(c.CompareTag("Missile"))
        {

        }   
        else if(c.CompareTag("OutZone"))
        {
            RecycleTrap();
        }    
        else if(c.CompareTag("Player"))
        {
            RecycleTrap();
        }    
    }

    public void HitEnemy(float power)
    {

        if (dmgMultiplier > 0) power += power * dmgMultiplier;
        _Hp -= power;
        if (_Hp <= 0f)
        {
            RecycleTrap();
        }
        
    }

    protected void RecycleTrap()
    {
        base.gameObject.Recycle();
        GenTrapEnemy.Instance.CheckEndWaveTrap();
        VfxManager.instance.SpawnExplosionVfx(base.transform.position);
    }


}
