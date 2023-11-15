using Game02ToolEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeSceneController : MonoBehaviour
{
    [SerializeField] Button playButton;
    [SerializeField] Transform transformParentItemLevel;// Chinh la content
    [SerializeField] GameObject itemLevel_Passed;
    [SerializeField] GameObject itemLevel_Unlocked;
    [SerializeField] GameObject itemLevel_Lock;
    [SerializeField] Sprite passedSprite;
    [SerializeField] Sprite unlockedSprite;
    [SerializeField] Sprite lockSprite;
    private int allMap ; //tong so map,sau nay se load du lieu o cho khac
    private int currentMap ;//map hien tai
    private int mapUnlocked ;//map da unlock
    private List<GameObject> itemsLevel = new List<GameObject>();


    private void Awake()
    {
        allMap = DataPlayer.alldata.allMap;
        mapUnlocked = DataPlayer.alldata.mapUnlocked;
        currentMap = mapUnlocked;

        float x = Vector2.SignedAngle(new Vector2(30,0),new Vector2(30,20));
        Debug.Log(x +"Hahahaha");
    }
    private void Start()
    {
        playButton.onClick.AddListener(ClickPlayButton);

        SpawnItemLevel();
    }

    private void ClickPlayButton()
    {
        
    }    

    private void SpawnItemLevel()
    {
        for(int i =0;i < allMap; i++)
        {
            if(i +1 < mapUnlocked)
            {
                var obj = Instantiate(itemLevel_Passed, transformParentItemLevel);
                itemsLevel.Add(obj);

                ItemLevel itemLevel = obj.GetComponentInChildren<ItemLevel>();
                if(itemLevel != null)
                {
                    itemLevel.SetIDMap(i + 1);//sua lai
                    itemLevel.SetText(i + 1);
                }    
                
            }
            else if( i +1 ==  mapUnlocked)
            {
                var obj = Instantiate(itemLevel_Unlocked, transformParentItemLevel);
                itemsLevel.Add(obj);

                ItemLevel itemLevel = obj.GetComponentInChildren<ItemLevel>();
                if (itemLevel != null)
                {
                    itemLevel.SetIDMap(i + 1);
                    itemLevel.SetText(i + 1);
                }
            }
            else
            {
                var obj = Instantiate(itemLevel_Lock, transformParentItemLevel);
                itemsLevel.Add(obj);
            }    

            if( i % 4  == 0)
            {
                // -300
                itemsLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector3(-300, 0, 0);
            }    
            else if( i % 4 == 2)
            {
                // 300
                itemsLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector3(300, 0, 0);
            }
            else
            {
                //0
                itemsLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector3(0, 0, 0);
            }
        }
    }    
}
