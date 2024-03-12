using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Shielder : MonoBehaviour
{
    private List<Line> lines;
    private List<GameObject> listShields = new();
    private List<EnemyController>listEnemies = new();
    [SerializeField] private int linkedEnemyCount =1;
    private void Awake()
    {
        lines = GetComponentsInChildren<Line>().ToList();
    }

    public void HideLines()
    {
        for(int i =0;i < listEnemies.Count; i++)
        {
            lines[i].isUpdate = false;
            lines[i].gameObject.SetActive(false);
            listShields[i].Recycle();
            listEnemies[i].RemoveBuffReduceDamage();
        }
        listShields.Clear();
    }    

    public void ShowLines()
    {
        listEnemies = GenEnemy.Instance.RandomEnemiesNotShielder(linkedEnemyCount);
        for(int i =0;i< listEnemies.Count;i++)
        {
            lines[i].gameObject.SetActive(true);
            Transform tfEnemy = listEnemies[i].transform;
            lines[i].SetTfEnemy(tfEnemy);
            listEnemies[i].UpdateReduceDamage(1f);
            GameObject shield= VfxManager.instance.SpawnShield(tfEnemy, tfEnemy.position);
            EnemyRank enemyRank = listEnemies[i].enemyData.enemyRank;
            if(enemyRank == EnemyRank.Normal)
            {
                shield.transform.localScale = Vector3.one * 0.25f;
            }    
            else if(enemyRank == EnemyRank.Elite)
            {
                shield.transform.localScale = Vector3.one * 0.65f;
            }   
            else if(enemyRank == EnemyRank.Champion)
            {
                shield.transform.localScale = Vector3.one;
            }    
            listShields.Add(shield);
        }
    }

    private void OnDisable()
    {
        HideLines();
    }
}
