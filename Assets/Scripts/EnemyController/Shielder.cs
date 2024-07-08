using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Shielder : MonoBehaviour
{
    [SerializeField] private List<Line> lines;
    private List<GameObject> listShields = new();
    private List<EnemyController> listEnemies = new();
    public StatModifier damageReduceModifier;

    [SerializeField] private int linkedEnemyCount = 1;
    [SerializeField] private GameObject linePrefab;

    private void Awake()
    {
        if (lines.Count == 0)
        {
            lines = GetComponentsInChildren<Line>().ToList();
        }
    }

    private void Start()
    {
        if (lines.Count < linkedEnemyCount)
        {
            int miss = linkedEnemyCount - lines.Count;
            for (int i = 0; i < miss; i++)
            {
                var gLine = Instantiate(linePrefab, this.transform);
                lines.Add(gLine.GetComponent<Line>());
            }
        }
    }

    public void HideLines()
    {
        for (int i = 0; i < listEnemies.Count; i++)
        {
            lines[i].isUpdate = false;
            lines[i].gameObject.SetActive(false);
            //listShields[i].Recycle();
            listEnemies[i].RemoveStatModifier(damageReduceModifier);
        }
        foreach (var shield in listShields)
        {
            shield.Recycle();
        }
        listShields.Clear();

    }

    public void ShowLines()
    {
        listEnemies = GenEnemy.Instance.RandomEnemiesNotShielder(linkedEnemyCount);
        for (int i = 0; i < listEnemies.Count; i++)
        {
            lines[i].gameObject.SetActive(true);
            Transform tfEnemy = listEnemies[i].transform;
            lines[i].SetTfEnemy(tfEnemy);

            listEnemies[i].BuffStatModifier(damageReduceModifier);

            GameObject shield = VfxManager.instance.SpawnShield(tfEnemy, tfEnemy.position);
            EnemyRank enemyRank = listEnemies[i].EnemyData.enemyRank;
            if (enemyRank == EnemyRank.Normal)
            {
                shield.transform.localScale = Vector3.one * 0.25f;
            }
            else if (enemyRank == EnemyRank.Elite)
            {
                shield.transform.localScale = Vector3.one * 0.65f;
            }
            else if (enemyRank == EnemyRank.Champion)
            {
                shield.transform.localScale = Vector3.one;
            }
            else if (enemyRank == EnemyRank.MiniBoss)
            {
                shield.transform.localScale = Vector3.one * 2f;
            }
            else if (enemyRank == EnemyRank.Boss)
            {
                shield.transform.localScale = Vector3.one * 3f;
            }
            listShields.Add(shield);
        }
    }

    private void OnDisable()
    {
        HideLines();
    }
}
