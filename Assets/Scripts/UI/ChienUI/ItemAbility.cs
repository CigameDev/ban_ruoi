using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemAbility : MonoBehaviour
{
    [SerializeField] Image iconImage;

   

    public void SetSpriteIcon(Sprite icon)
    {
        iconImage.sprite = icon;
    }    
}
