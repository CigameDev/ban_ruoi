using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EasyLayoutNS.EasyLayoutFlexSettings;

public class NotiPanel : MonoBehaviour
{
    public static NotiPanel instance;
    [SerializeField] GameObject notiPrefab;

    private List<NotiItem> notiItems = new();
    private List<NotiItem> notiActives = new();


    private void Awake()
    {
        instance = this;
    }
    private NotiItem GetNotiItemFromPool()
    {
        for (int i = 0; i < notiItems.Count; i++)
        {
            if (notiItems[i].gameObject.activeInHierarchy == false)
            {
                return notiItems[i];
            }
        }

        NotiItem noti = Instantiate(notiPrefab, transform).GetComponent<NotiItem>();
        noti.notiPanel = this;
        notiItems.Add(noti);
        return noti;
    }
    private void MoveUpNotiActives()
    {
        for (int i = 0; i < notiActives.Count; i++)
        {
            notiActives[i].MoveUp(93f * i);
        }
    }

    public void SpawnNoti(string content = "")
    {
        NotiItem noti = GetNotiItemFromPool();
        noti.SetText(content);
        noti.gameObject.SetActive(true);
        notiActives.Insert(0, noti);
        MoveUpNotiActives();
    }
    public void SpawnNotiWithKeyI2(string keyI2 = "")
    {
        string content = I2.Loc.LocalizationManager.GetTranslation(keyI2);
        NotiItem noti = GetNotiItemFromPool();
        noti.SetText(content);
        noti.gameObject.SetActive(true);
        notiActives.Insert(0, noti);
        MoveUpNotiActives();
    }

    public void SpawnNotiI2(string i2kEY)
    {
        string content = I2.Loc.LocalizationManager.GetTranslation(i2kEY);
        NotiPanel.instance.SpawnNoti(content);
    }

    public void RemoveNoti(NotiItem noti)
    {
        if (notiActives.Contains(noti))
        {
            notiActives.Remove(noti);
        }
    }




}
