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

    [SerializeField] ListTraps listTraps;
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
        SetIDTrapSpawn();
        SetPositionTrap();
        countTrapDestroy = 0;
        StartCoroutine(GenTrap());

    }

    public void SetPositionTrap()
    {
        listPosTrap.Clear();       
        for(int i =0; i < countSpawnTrap; i++)
        {
            float posX = UnityEngine.Random.Range(-3f, 3f);
            listPosTrap.Add(new Vector2 (posX, 5));
        }    
    }    
    public void SetIDTrapSpawn()
    {
        idTrapSpawn = Random.Range(0, 3);//fix sau 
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
        for(int i =0; i < countSpawnTrap; i++)
        {
            yield return new WaitForSeconds(delayTimeGenTrap);

            listTraps.GetTrapById(idTrapSpawn).Spawn(objectPool, listPosTrap[i]);
        }
    }    

}
