using com.ootii.Messages;
using Game02ToolEditor;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GenTrapEnemy : MonoBehaviour
{
    public static GenTrapEnemy Instance
    {
        get;
        private set;
    }
    private int countTrapDestroy;

    private List<Vector2> listPosTrap = new List<Vector2>();

    [SerializeField] ListEnemies listTrap;
    [SerializeField] Transform objectPool;
    [SerializeField] float delayTimeGenTrap;
    [SerializeField] int countSpawnTrap;
    public int numberOfPosition = 10;

    public int level;

    private List<TrapInWave> _trapsInWave;

    private int idTrapSpawn;

    private float waveHpMul;
    private float waveDamageMul;
    private Coroutine coroutineGenTrap;
    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        //SetIDTrapSpawn(2);
        //RandomPositionTrap();
        countTrapDestroy = 0;
        //StartCoroutine(GenTrap());
    }

    public void RandomPositionTrap()//sau khong dung nua
    {
        listPosTrap.Clear();

        for (int i = 0; i < countSpawnTrap; i++)
        {
            float posX = UnityEngine.Random.Range(-3f, 3f);
            listPosTrap.Add(new Vector2(posX, 5));
        }
    }    
    public void SetPositionTrap(List<Vector2>listPos)//1
    {
        listPosTrap.Clear();

        for (int i = 0; i < listPos.Count; i++)
        {
            listPosTrap.Add(listPos[i]);
        }

        for (int i =0; i < countSpawnTrap; i++)
        {
            float posX = UnityEngine.Random.Range(-3f, 3f);
            listPosTrap.Add(new Vector2 (posX, 5));
        }    
    }    

    public void SetDelayTimeGenTrap(float timeDelay)//2
    {
        delayTimeGenTrap = timeDelay;
    }    
    public void SetIDTrapSpawn(int idTrapSpawn)//3
    {
        this.idTrapSpawn = idTrapSpawn;
        this.idTrapSpawn = Random.Range(0, 2);//fix sau 
    }

    public void SetCountTrap(int countTrap)//4
    {
        countTrapDestroy = countTrap;
    }    


    public void CheckEndWaveTrap()
    {
        countTrapDestroy++;
        if(countTrapDestroy == countSpawnTrap)
        {
            countTrapDestroy = 0;
            this.gameObject.SetActive(false);
            GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveEnd); //wave end should raise when level has not changed yet
            level++;
            GenEnemy.Instance.UpdateWaveCount();
            MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, true, 0f);

            MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_END, level, 1f);
        }    
    }

  
    private IEnumerator GenTrap()
    {
        var firstTrap = _trapsInWave[0];
        yield return new WaitForSeconds(firstTrap.delay);
        var trapData = listTrap.enemies.Find(t => t.id == firstTrap.trap.id);
        var trap = trapData.prefab;
        var trapCount = 0;
        while (trapCount < firstTrap.numberOfTraps)
        {
            yield return new WaitForSeconds(firstTrap.spawnInterval);
            var newTrap = trap.Spawn(objectPool, listPosTrap[trapCount]);
            yield return new WaitForEndOfFrame();
            if (newTrap.TryGetComponent(out TrapBase trapComp))
            {
                trapComp.SetSpeed(firstTrap.moveSpeed);
                float maxHp = trapData.hp;
                trapComp.UpdateHP(waveHpMul);
                trapComp.UpdatePower(waveDamageMul);
                trapComp.EnemyData = trapData;
                GenEnemy.Instance.AddToListEnemy(trapComp);
            }
            trapCount++;
        }
    }    

    public void SetTrapData(List<TrapInWave> trapsInWave, int lv, float hpMul, float dmgMul)
    {
        waveHpMul = hpMul;
        waveDamageMul = dmgMul;
        level = lv;
        _trapsInWave = trapsInWave.OrderBy(t => t.delay).ToList();
        var firstTrap = _trapsInWave[0];
        countSpawnTrap = firstTrap.numberOfTraps;
        listPosTrap.Clear();
        var random = new System.Random();
        for (int i = 0; i < firstTrap.numberOfTraps; i++)
        {
            var point = GetPositionOnScreen(firstTrap.position);
            if (firstTrap.position == -1)
            {
                int trapIndex = random.Next(0, 9);
                point = GetPositionOnScreen(trapIndex);
            }
            listPosTrap.Add(point);
        }
        coroutineGenTrap = StartCoroutine(GenTrap());
        //StartCoroutine(GenTrap());
    }

    private Vector2 GetPositionOnScreen(int index)
    {
        Vector2 screenSize;
        Vector3 cameraPos;
        cameraPos = Camera.main.transform.position;
        screenSize.x = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)), Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, 0f))) * 0.5f;
        screenSize.y = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)), Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height))) * 0.5f;
        Camera camera = Camera.main;
        float halfHeight = camera.orthographicSize;
        float width = halfHeight*2 * camera.aspect;
        var cellWidth = width / numberOfPosition;
        var pos = new Vector2(-width/2 + (index * cellWidth + cellWidth/2), cameraPos.y + screenSize.y + 1f);
        return pos;
    }

    public void NextTrapWave()
    {
        StopCoroutine(coroutineGenTrap);
        var firstTrap = _trapsInWave[0];
        firstTrap.numberOfTraps = 0;

        countTrapDestroy = 0;
        countSpawnTrap = 1;
        CheckEndWaveTrap();
    }
}
