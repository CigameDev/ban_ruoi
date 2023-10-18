using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainLightning : MonoBehaviour
{
    private CircleCollider2D collide;

    public LayerMask enemyLayer;

    public GameObject effect;

    public GameObject beenStruck;

    public int amountToChain = 3;

    private GameObject startObject;

    private GameObject endObject;

    private Animator anim;

    private ParticleSystem particle;

    private int singleSpawn;

    private System.Random enemyRandom = new System.Random();

    private GenEnemy genEnemy;

    private int countTargets;

    // Start is called before the first frame update
    void Start()
    {
        if (amountToChain == 0) Destroy(gameObject);

        collide = GetComponent<CircleCollider2D>();

        anim = GetComponent<Animator>();

        particle = GetComponent<ParticleSystem>();

        startObject = gameObject;

        singleSpawn = 1;
        
        GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
        genEnemy = genObj.GetComponent<GenEnemy>();
        Invoke("OnStrike",0.1f);
        Destroy(gameObject, 2f);
    }

    private void OnStrike()
    {
        var target = FindTarget();

        if (target != null && !target.GetComponentInChildren<EnemyStruck>())
        {
            if(singleSpawn != 0)
            {
                endObject = target.gameObject;

                amountToChain -= 1;

                Instantiate(effect, target.gameObject.transform.position, Quaternion.identity);

                Instantiate(beenStruck, target.gameObject.transform);

                anim.StopPlayback();

                collide.enabled = false;

                singleSpawn--;

                var emitParams = new ParticleSystem.EmitParams();

                emitParams.position = startObject.transform.position;

                particle.Emit(emitParams, 1);

                emitParams.position = endObject.transform.position;

                particle.Emit(emitParams, 1);

                emitParams.position = (startObject.transform.position + endObject.transform.position)/2;

                particle.Emit(emitParams, 1);

                Destroy(gameObject, 1f);
            }
            
        } else if (target != null && target.GetComponentInChildren<EnemyStruck>() && countTargets > 3)
        { 
            OnStrike();
        }
    }

    private Transform FindTarget()
    {
        Transform target = null;
        
        if (genEnemy != null)
        {
            var listEnemies = genEnemy.GetListEnemies();
            countTargets = listEnemies.Count;
            var rand = enemyRandom.Next(0, listEnemies.Count);
            if (listEnemies.Count > 0) target = listEnemies[rand].transform;
        }
        return target;
    }
}
