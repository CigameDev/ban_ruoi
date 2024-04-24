using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommingSoonPanel : MonoBehaviour
{

   private Queue<CommingSoon> _qCommingSoon = new Queue<CommingSoon>();
    private List<GameObject> listCommingSoon = new();//List để chứa các gameobject commingsoon ngoai inspector ,tối đa 5 
   [SerializeField] private  GameObject commingSoonPrefab;

   private void AddCommingSoon(CommingSoon commingSoon)
   {
        if (_qCommingSoon.Count >= 5) return;
        commingSoon.Show();
        _qCommingSoon.Enqueue(commingSoon);
   }    

   private void ClearCommingSoon()
    {
        if(_qCommingSoon.Count > 0)
        {
            CommingSoon commingSoon = _qCommingSoon.Dequeue();
            commingSoon.Hide();
        }    
    }    

    private void MoveUpCommingSoon()
    {
        //for()
    }    

    private GameObject SpawnCommingSoon()
    {
        for(int i =0;i < listCommingSoon.Count; i++)
        {
            if (listCommingSoon[i].activeInHierarchy == false)
            {
                listCommingSoon[i].GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                listCommingSoon[i].SetActive(true);
                return listCommingSoon[i];
            }    
        }
        if (listCommingSoon.Count >= 5) return null;//chi cho toi da 5 5 CommingSoon

        var g = Instantiate(commingSoonPrefab, transform);
        listCommingSoon.Add(g);
        return g;
    }    
}
 