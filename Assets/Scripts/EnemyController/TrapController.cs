using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapController : MonoBehaviour
{

    [HideInInspector] public float dmgMultiplier = 1f;

    [SerializeField] private float speed;

	public GameObject explosionBulletPlayer;
    public float maxHp;

    public float _Hp;

    private Transform objectPool;
    private float shakeTimer = -1;
    

    private void Awake()
    {
		objectPool = GameObject.FindGameObjectWithTag("ObjectPool").transform;
    }

    private void OnEnable()
    {
        speed += UnityEngine.Random.Range(-0.3f, 0.3f);
    }
    private void Update()
    {
        Move();
    }
    private void Move()
    {
        transform.Translate(Vector2.down*speed *Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D c)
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

    

    private void DestroyTrap()
    {
        gameObject.SetActive(false);
        GenTrapEnemy.Instance.CheckEndWaveTrap();
    }    
}
