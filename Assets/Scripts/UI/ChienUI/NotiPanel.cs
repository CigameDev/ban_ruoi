using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotiPanel : MonoBehaviour
{
    public static NotiPanel instance;
    [SerializeField] List<NotiItem> notiItems;

    private void Awake()
    {
        instance = this;
    }
    public void ShowNotiItem(string content)
    {
        for(int i =0;i< notiItems.Count; i++)
        {
            if (notiItems[i].gameObject.activeInHierarchy == false)
            {
                notiItems[i].SetText(content);
                notiItems[i].gameObject.SetActive(true);
                return;
            }    
        }    
    }    

}
