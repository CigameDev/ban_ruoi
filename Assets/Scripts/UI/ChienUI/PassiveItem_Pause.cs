using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PassiveItem_Pause : MonoBehaviour
{
    [SerializeField] Image icon;

    [SerializeField] GameObject starGroup;
    [SerializeField] GameObject visual;
    [SerializeField] List<GameObject> listStar;

    public void ShowStar(int n)
    {
        for (int i = 0; i < listStar.Count; i++)
        {
            if (i < n)
            {
                listStar[i].SetActive(true);
            }
            else
            {
                listStar[i].SetActive(false);
            }
        }
    }

    public void Show(AbilityItem abilityItem)
    {
        int numberStar = Manager.Instance.GetLevelAbility(abilityItem);
        ShowStar(numberStar);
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
