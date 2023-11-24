using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GenTrapEnemy : MonoBehaviour
{
    public static GenTrapEnemy Instance
    {
        get;
        private set;
    }
    private int countTrapDestroy;
    private List<TrapController> listTraps = new List<TrapController>();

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
        idTrapSpawn = Random.Range(0, listTrapPrefab.Count);
        countTrapDestroy = 0;
        StartCoroutine(GenTrap());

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

    public List<TrapController> GetListTrap()
    {
        return listTraps;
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
            int r = UnityEngine.Random.Range(-4, 4);
            var trap = GetTrapPooling();
            trap.transform.position = new Vector2(r, 5);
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
        listTraps.Clear();
    }    
}
