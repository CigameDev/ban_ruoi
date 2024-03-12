using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Shielder : MonoBehaviour
{
    private List<Line> lines;

    [SerializeField] private int linkedEnemyCount =1;
    private void Awake()
    {
        lines = GetComponentsInChildren<Line>().ToList();
    }

    public void HideLines()
    {
        for(int i =0;i < lines.Count; i++)
        {
            lines[i].gameObject.SetActive(false);
        }    
    }    

    public void ShowLines()
    {
        
    }    
}
