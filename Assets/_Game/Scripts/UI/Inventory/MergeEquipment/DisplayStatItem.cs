using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class DisplayStatItem : BaseItem<StatItemData>
    {
        public Image[] imgIcons;
        public TMP_Text[] textInfos;
        public override void setData(StatItemData data)
        {
            base.setData(data);
            for (int i = 0; i < imgIcons.Length; i++)
            {
                if (i < data.icons.Count)
                {
                    imgIcons[i].sprite = data.icons[i];
                }
                else
                {
                    imgIcons[i].gameObject.SetActive(false);
                }
            }

            for (int i = 0; i < textInfos.Length; i++)
            {
                if (i < data.texts.Count)
                {
                    textInfos[i].text = data.texts[i];
                    textInfos[i].gameObject.SetActive(true);
                }
                else
                {
                    textInfos[i].gameObject.SetActive(false);
                }
            }
        }
    }

    [Serializable]
    public class StatItemData
    {
        public StatItemData()
        {
            icons = new List<Sprite>();
            texts = new List<string>();
        }
        public List<Sprite> icons;
        public List<string> texts;
    }
}