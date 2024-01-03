//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ChainLightning : MonoBehaviour
//{
//    public LayerMask enemyLayer;

//    public GameObject effect;

//    public GameObject beenStruck;

//    public int amountToChain = 2;

//    private GameObject startObject;

//    private GameObject endObject;

//    private ParticleSystem particle;

//    private int singleSpawn;

//    private System.Random enemyRandom = new System.Random();

//    private GenEnemy genEnemy;

//    private int countTargets;

//    // Start is called before the first frame update
//    void Start()
//    {
//        if (amountToChain == 0) Destroy(gameObject);

//        var settings = GameServiceManager.Instance.weaponSettings;

//        amountToChain = settings.chainLightingNumb;

//        particle = GetComponent<ParticleSystem>();

//        startObject = gameObject;

//        singleSpawn = 1;

//        GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
//        genEnemy = genObj.GetComponent<GenEnemy>();
//        Invoke("OnStrike",0.1f);
//        Destroy(gameObject, 1f);
//    }

//    private void OnStrike()
//    {
//        var target = FindTarget();

//        if (target != null && !target.GetComponentInChildren<EnemyStruck>())
//        {
//            if(singleSpawn != 0)
//            {
//                endObject = target.gameObject;

//                amountToChain -= 1;

//                Instantiate(effect, target.gameObject.transform.position, Quaternion.identity);

//                Instantiate(beenStruck, target.gameObject.transform);

//                singleSpawn--;

//                var emitParams = new ParticleSystem.EmitParams();

//                emitParams.position = startObject.transform.position;

//                particle.Emit(emitParams, 1);

//                emitParams.position = endObject.transform.position;

//                particle.Emit(emitParams, 1);

//                emitParams.position = (startObject.transform.position + endObject.transform.position) / 2;

//                particle.Emit(emitParams, 1);


//            }

//        }
//        Destroy(gameObject, 0.5f);
//    }

//    private Transform FindTarget()
//    {
//        Transform target = null;

//        if (genEnemy != null)
//        {
//            var listEnemies = genEnemy.GetListEnemies();
//            countTargets = listEnemies.Count;
//            var rand = enemyRandom.Next(0, listEnemies.Count);
//            if (listEnemies.Count > 0) target = listEnemies[rand].transform;
//        }
//        return target;
//    }
//}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainLightning : MonoBehaviour
{
    public LayerMask enemyLayer;
    public GameObject effect;
    public GameObject beenStruck;
    public int amountToChain = 2;
    public CharacterStatComponent source;

    private GameObject startObject;
    private GameObject endObject;
    private ParticleSystem particle;
    private int singleSpawn;
    private System.Random enemyRandom = new System.Random();
    private GenEnemy genEnemy;
    private int countTargets;
    

    // Start is called before the first frame update
    void Start()
    {
        Initialize();
        Invoke("OnStrike", 0.1f);
        Destroy(gameObject, 1f);
    }

    private void Initialize()
    {
        if (amountToChain == 0) Destroy(gameObject);

        var settings = GameServiceManager.Instance.weaponSettings;
        amountToChain = settings.chainLightingNumb;

        particle = GetComponent<ParticleSystem>();
        singleSpawn = 1;

        // Assign startObject
        startObject = gameObject; 

        GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
        genEnemy = genObj.GetComponent<GenEnemy>();
    }

    private void OnStrike()
    {
        Transform target = FindTarget();

        if (target != null && !target.GetComponentInChildren<EnemyStruck>())
        {
            if (singleSpawn != 0)
            {
                endObject = target.gameObject;
                amountToChain -= 1;

                SpawnEffect(endObject);

                singleSpawn--;

                EmitParticles(startObject.transform.position);
                EmitParticles(endObject.transform.position);
                EmitParticles((startObject.transform.position + endObject.transform.position) / 2);
                var damageResult = DamageCalculator.DamageCalculation(source, target.GetComponent<CharacterStatComponent>());
                target.GetComponent<EnemyController>().HitEnemy(damageResult.damageAmount);
            }
        }
        Destroy(gameObject, 0.5f);
    }

    private void SpawnEffect(GameObject spawnLocation)
    {
        Instantiate(effect, spawnLocation.transform.position, Quaternion.identity);
        Instantiate(beenStruck, spawnLocation.transform);
    }

    private void EmitParticles(Vector3 position)
    {
        var emitParams = new ParticleSystem.EmitParams { position = position };
        particle.Emit(emitParams, 1);
    }

    private Transform FindTarget()
    {
        Transform target = null;

        if (genEnemy != null)
        {
            var listEnemies = genEnemy.GetListEnemies();
            countTargets = listEnemies.Count;

            if (listEnemies.Count > 0)
            {
                var rand = enemyRandom.Next(0, listEnemies.Count);
                target = listEnemies[rand].transform;
            }
        }

        return target;
    }
}


