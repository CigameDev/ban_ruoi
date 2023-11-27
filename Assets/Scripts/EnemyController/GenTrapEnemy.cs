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

    [SerializeField] List<GameObject> listTrapPrefab;
    [SerializeField] float delayTimeGenTrap;
    [SerializeField] int countSpawnTrap;


    private List<GameObject>listPool = new List<GameObject>();

    private int idTrapSpawn;

    private void Awake()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        SetTrapSpawn();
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
    public void SetTrapSpawn()
    {
        idTrapSpawn = Random.Range(0, listTrapPrefab.Count);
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

  

    private void OnDisable()
    {
        ClearAllTrap();
    }

    private IEnumerator GenTrap()
    {
        yield return new WaitForSeconds(2f);
        for(int i =0; i < countSpawnTrap; i++)
        {
            yield return new WaitForSeconds(delayTimeGenTrap);
            var trap = GetTrapPooling();
            trap.transform.position = listPosTrap[i];
            trap.SetActive(true);
        }
    }    

    private GameObject GetTrapPooling()
    {
        for(int i =0; i < listPool.Count; i++)
        {
            if (listPool[i].activeInHierarchy ==false)
            {
                return listPool[i];
            }
        }

        var obj = Instantiate(listTrapPrefab[idTrapSpawn],transform);
        listPool.Add(obj);
        return obj;
    }    
    private void ClearAllTrap()
    {
        for(int i =0; i < listPool.Count; i++)
        {
            Destroy(listPool[i]);
        }    
        listPool.Clear();
    }    
}
