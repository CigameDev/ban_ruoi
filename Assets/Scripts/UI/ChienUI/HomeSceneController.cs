using Game02ToolEditor;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] ScrollRect scrollRect;//dieu chinh vi tri ban dau hien thi cua scrollview
    [SerializeField] DataConfigArrow dataConfigArrow;
    [SerializeField] GameEvent eventCommandShowBlockInput;

    private int allMap ; //tong so map,sau nay se load du lieu o cho khac
    private int currentMap ;//map hien tai
    private int mapUnlocked ;//map da unlock
    private List<GameObject> listGameObjectItemLevel = new List<GameObject>();
    private List<ItemLevel> listItemLevel = new List<ItemLevel>();

    private Maps _maps;

    private void Awake()
    {
        allMap = MapManager.Instance.NumberMap;
        mapUnlocked = DataPlayer.alldata.mapUnlocked;
        currentMap = mapUnlocked;
    }
    
    private void Start()
    {
        playButton.onClick.AddListener(ClickPlayButton);
        Time.timeScale = 1f;

        //StartCoroutine(WaitMapLoaded());


        _maps = MapManager.Instance.GetMaps();

        SpawnItemLevel(_maps);
        SetPositionItem();
        SetLine();
        SetStartScrollView();

        int curMapId = listGameObjectItemLevel[currentMap - 1].GetComponent<ItemLevel>().idMap;
        MapManager.Instance.SetCurMap(curMapId);

    }

    IEnumerator WaitMapLoaded()
    {
        yield return new WaitUntil(() => { return MapManager.Instance.GetMaps() != null; });
        _maps = MapManager.Instance.GetMaps();
        
        SpawnItemLevel(_maps);
        SetPositionItem();
        SetLine();
        Invoke(nameof(SetStartScrollView), 1f);

        int curMapId = listGameObjectItemLevel[currentMap -1].GetComponent<ItemLevel>().idMap;
        MapManager.Instance.SetCurMap(curMapId);

      

    }

    public void ClickPlayButton()
    {
        PlayGame();
    }

    public void PlayGame()
    {
        eventCommandShowBlockInput?.Raise();
        //chuyen scene
        SceneManager.LoadScene("GamePlay");
    }

    private void SpawnItemLevel(Maps maps)
    {
        var listMap = maps.maps;
        for(int i =0; i < allMap; i++)
        {
            if( i < allMap - mapUnlocked)
            {
                //sinh ra itemlock
                var obj = Instantiate(itemLevel_Lock, transformParentItemLevel);
                listGameObjectItemLevel.Add(obj);
            }  
            else if( i == allMap - mapUnlocked)
            {
                //sinh ra itemUnlock
                var obj = Instantiate(itemLevel_Unlocked, transformParentItemLevel);
                listGameObjectItemLevel.Add(obj);

                ItemLevel itemLevel = obj.GetComponentInChildren<ItemLevel>();
                if (itemLevel != null)
                {
                    itemLevel.homeSceneController = this;
                    itemLevel.SetCountMap(allMap - i);
                    itemLevel.SetIDMap(_maps.maps[allMap - i -1].id);
                    itemLevel.SetText(allMap -i);

                    listItemLevel.Add(itemLevel);
                }
            }    
            else
            {
                //sinh ra item passed
                var obj = Instantiate(itemLevel_Passed, transformParentItemLevel);
                listGameObjectItemLevel.Add(obj);

                ItemLevel itemLevel = obj.GetComponentInChildren<ItemLevel>();
                if (itemLevel != null)
                {
                    itemLevel.homeSceneController = this;
                    itemLevel.SetCountMap(allMap - i);
                    itemLevel.SetIDMap(_maps.maps[allMap - i -1].id);
                    itemLevel.SetText(allMap -i);

                    listItemLevel.Add(itemLevel) ;
                }
            }    
        }    
    }
    private void SetPositionItem()
    {
        if(listGameObjectItemLevel != null && listGameObjectItemLevel.Count > 0)
        {
            listGameObjectItemLevel.Reverse();
            listItemLevel.Reverse();
        }
        for(int i =0; i< listGameObjectItemLevel.Count; i++)
        {
            if (i % 4 == 0)
            {
                // -300
                listGameObjectItemLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition =  new Vector3(-dataConfigArrow.distanceXItem, 0, 0);
            }
            else if (i % 4 == 2)
            {
                // 300
                listGameObjectItemLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector3(dataConfigArrow.distanceXItem, 0, 0);
            }
            else
            {
                //0
                listGameObjectItemLevel[i].transform.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector3(0, 0, 0);
            }
        }
    }    

    private void SetStartScrollView()
    {
        if (scrollRect != null)
        {
            float percent = mapUnlocked * 1.0f / allMap -0.2f;
            if(percent <= 0f) percent = 0;
            scrollRect.verticalNormalizedPosition = percent;
        }
    }

    public void SetCurrentMap(int currentMap)//currentMap khong phai la ID map ,phai set ID map nua,vi current map 0.1.2 3 4 nhung ID map lai lung tung
    {
        ////doi mau nut duoc chon o day
        //listGameObjectItemLevel[this.currentMap - 1].GetComponent<ItemLevel>().ChangeVisualItem(passedSprite);
        //listGameObjectItemLevel[currentMap - 1].GetComponent<ItemLevel>().ChangeVisualItem(unlockedSprite);

        listItemLevel[this.currentMap - 1].ChangeVisualItem(passedSprite);
        listItemLevel[currentMap - 1].ChangeVisualItem(unlockedSprite);

        this.currentMap = currentMap;
    }    

   

    private void SetLine()
    {
        int count = listGameObjectItemLevel.Count;
        for(int i =0; i < count; i++)
        {
            RectTransform rectTransform = listGameObjectItemLevel[i].transform.GetChild(0).GetChild(1).GetComponent<RectTransform>();
            if(i % 4 <2)//IsRight
            {
                rectTransform.anchoredPosition = dataConfigArrow.anchoredPositionRight;//new Vector3(150, 100, 0);
                rectTransform.eulerAngles = dataConfigArrow.eulerAnglesRight; //new Vector3(0, 0, 215);
            }   
            else//IsLeft
            {
                rectTransform.anchoredPosition = dataConfigArrow.anchoredPositionLeft; //new Vector3(-150, 100, 0);
                rectTransform.eulerAngles = dataConfigArrow.eulerAnglesLeft; //new Vector3(0, 0, -35f);
            }
        }
        listGameObjectItemLevel[count -1].transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
    }    
   
}
