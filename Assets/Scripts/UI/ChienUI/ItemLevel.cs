using Game02ToolEditor;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemLevel : MonoBehaviour
{
    [HideInInspector]public HomeSceneController homeSceneController;

    [HideInInspector] public  int idMap;

    private int countMap;//so thu tu de danh so
    private Image imageVisual;
    [SerializeField] Button buttonLevel;
    [SerializeField] TextMeshProUGUI textLevel;
    

    private void Awake()
    {
       
    }
    private void Start()
    {
        buttonLevel.onClick.AddListener(ClickButtonLevel);
        imageVisual = this.GetComponentInChildren<Image>();
    }
    public void SetIDMap(int idMap)
    {
        this.idMap = idMap;
    }    
    public void SetCountMap(int countMap)
    {
        this.countMap = countMap;
    }    
    public void SetText(int number)
    {
        textLevel.text = number.ToString();
    }    

    private void ClickButtonLevel()
    {

        MapManager.Instance.SetCurMap(idMap);

        homeSceneController?.SetCurrentMap(countMap);
    }    

    public void ChangeVisualItem(Sprite sprite)
    {
        imageVisual.sprite = sprite;
    }    
    

}
