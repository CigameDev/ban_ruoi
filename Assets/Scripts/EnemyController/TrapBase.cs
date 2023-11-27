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

	public GameObject explosionBulletPlayer;
    public GameObject explosion;

    public float maxHp;
    public float _Hp;

    protected Transform objectPool;
    protected float shakeTimer = -1;

    protected void Awake()
    {
		objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
        localScale = this.transform.localScale.x;
    }

    protected void OnEnable()
    {
        _Hp = maxHp;
        speed += UnityEngine.Random.Range(-0.3f, 0.3f);
        scale = localScale * (1 + UnityEngine.Random.Range(-0.2f, 0.1f));
        this.gameObject.transform.localScale = Vector3.one * scale;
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
                explosionBulletPlayer.Spawn(objectPool, position);
                shakeTimer = 1f;
                BulletController component = c.GetComponent<BulletController>();
                HitEnemy(component._Power);
            }
        }    
        else if(c.CompareTag("Blast"))
        {

        }    
        else if(c.CompareTag("Orbit"))
        {

        }    
        else if(c.CompareTag("Missile"))
        {

        }   
        else if(c.CompareTag("OutZone"))
        {
            DestroyTrap();
        }    
        else if(c.CompareTag("Player"))
        {
            DestroyTrap();
        }    
    }

    public void HitEnemy(float power)
    {

        if (dmgMultiplier > 0) power += power * dmgMultiplier;
        _Hp -= power;
        if (_Hp <= 0f)
        {
            DestroyTrap();
        }
        
    }

    protected void DestroyTrap()
    {
        gameObject.SetActive(false);
        GenTrapEnemy.Instance.CheckEndWaveTrap();
        explosion.Spawn(objectPool, base.transform.position);
    }


}
