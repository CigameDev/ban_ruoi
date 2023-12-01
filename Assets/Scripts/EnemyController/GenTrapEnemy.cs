using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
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



    private int idTrapSpawn;

    private void Awake()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        SetIDTrapSpawn(2);
        RandomPositionTrap();
        countTrapDestroy = 0;
        StartCoroutine(GenTrap());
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
        this.idTrapSpawn = Random.Range(0, 3);//fix sau 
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
            Debug.Log("Ket thuc wave trap");
        }    
    }

  
    private IEnumerator GenTrap()
    {
        yield return new WaitForSeconds(2f);
        var trap = listTrap.enemies[idTrapSpawn].prefab;
        for(int i =0; i < countSpawnTrap; i++)
        {
            yield return new WaitForSeconds(delayTimeGenTrap);

            trap.Spawn(objectPool, listPosTrap[i]);
        }
    }    

}
