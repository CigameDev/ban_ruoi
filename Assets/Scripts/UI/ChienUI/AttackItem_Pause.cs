using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackItem_Pause : MonoBehaviour
{
    [SerializeField] Image icon;

    [SerializeField] Image bg,bgAtk;
    [SerializeField] GameObject starGroup;
    [SerializeField] GameObject visual;
    [SerializeField] List<GameObject> listStar;
    [SerializeField] Sprite bgSupreme, bgAtkSupreme;


    private void ShowStarGroup(bool isShow)
    {
        if (starGroup == null)
        {
            Debug.LogError("StarGroup null, please check");
        }    
        starGroup.SetActive(isShow);
    }    
    public void ShowStar(int n)
    {
        for(int i =0;i <listStar.Count;i++)
        {
            if(i < n)
            {
                listStar[i].SetActive(true);       
            }  
            else
            {
                listStar[i].SetActive(false);
            }    
        }    
    }   
    public void SetBgSupeme()
    {
        if(bg != null && bgSupreme != null)
        {
            bg.sprite = bgSupreme;
        }
        if(bgAtk != null && bgAtkSupreme != null)
        {
            bgAtk.sprite = bgAtkSupreme;
        }    
    }    

    public void Show(AbilityItem abilityItem)
    {
        //bool isSupreme = Manager.Instance.IsAbiSupreme(abilityItem);
        //if (isSupreme)
        //{
        //    ShowStarGroup(false);
        //    SetBgSupeme();
        //}    
        //else
        //{
        //    int numberStar = Manager.Instance.GetLevelAbility(abilityItem);
        //    ShowStar(numberStar);
        //}
        //Sprite sprite = abilityItem.imageSprite;
        //if(sprite != null && icon != null)
        //{
        //    icon.sprite = sprite;
        //} 

        int numberStar = Manager.Instance.GetLevelAbility(abilityItem);
        if (numberStar >5)
        {
            ShowStarGroup(false);
            SetBgSupeme();
        }
        else
        {
            ShowStar(numberStar);
        }
        Sprite sprite = abilityItem.imageSprite;
        if (sprite != null && icon != null)
        {
            icon.sprite = sprite;
        }

    }    
    public void ShowVisual()
    {
        visual.SetActive(true);
    }    

}
