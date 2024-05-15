using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnStarSpine : MonoBehaviour
{
    [SerializeField] private GameObject starSpinePrefab;

    [SerializeField] private float unitTime =5f;
    private List<GameObject> starSpines = new();
    private float cooldownTime;

    private void Start()
    {
        //InitStarSpine();
        StartCoroutine(IESpawnStar());
    }

    private void Update()
    {
        //cooldownTime += Time.deltaTime;
        //if(cooldownTime >= unitTime)
        //{
        //    cooldownTime = 0;
        //    InitStarSpine();
        //}    
    }

    private void InitStarSpine()
    {
        for(int count =0; count< 3;count++)
        {
            bool isSpawn = true;
            for (int i = 0; i < starSpines.Count; i++)
            {
                if (starSpines[i].activeSelf == false)
                {
                    isSpawn = false;
                    starSpines[i].SetActive(true);
                    starSpines[i].transform.position = RandomPosition();
                    float rotateZ = UnityEngine.Random.Range(25, 40);
                    starSpines[i].transform.eulerAngles = new Vector3(0, 0, rotateZ);
                    break;
                }
            }
            if(isSpawn)
            {
                var star = Instantiate(starSpinePrefab,transform);
                star.transform.position = RandomPosition();
                float r = UnityEngine.Random.Range(25, 40);
                star.transform.eulerAngles = new Vector3(0, 0, r);
                starSpines.Add(star);
            }    
        }    
    }    

    private IEnumerator IESpawnStar()
    {
        while(true)
        {
            for (int count = 0; count < 5; count++)
            {
                yield return new WaitForSeconds(0.1f);
                bool isSpawn = true;
                for (int i = 0; i < starSpines.Count; i++)
                {
                    if (starSpines[i].activeSelf == false)
                    {
                        isSpawn = false;
                        starSpines[i].SetActive(true);
                        starSpines[i].transform.position = RandomPosition();
                        float rotateZ = UnityEngine.Random.Range(25, 40);
                        starSpines[i].transform.eulerAngles = new Vector3(0, 0, rotateZ);
                        break;
                    }
                }
                if (isSpawn)
                {
                    var star = Instantiate(starSpinePrefab, transform);
                    star.transform.position = RandomPosition();
                    float r = UnityEngine.Random.Range(25, 40);
                    star.transform.eulerAngles = new Vector3(0, 0, r);
                    starSpines.Add(star);
                }
            }
            yield return new WaitForSeconds(unitTime);
        }
    }    

    private Vector2 RandomPosition()
    {
        float x = UnityEngine.Random.Range(-2f, 2f);
        float y = UnityEngine.Random.Range(-3.5f, 3.5f);
        return new Vector2(x, y);
    }    
}
