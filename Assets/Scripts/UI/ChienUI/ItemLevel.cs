using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemLevel : MonoBehaviour
{
    private int idMap;
    [SerializeField] Button buttonLevel;
    [SerializeField] TextMeshProUGUI textLevel;

    private void Awake()
    {
       
    }
    private void Start()
    {
        buttonLevel.onClick.AddListener(ClickButtonLevel);
    }
    public void SetIDMap(int idMap)
    {
        this.idMap = idMap;
    }    

    public void SetText(int number)
    {
        textLevel.text = number.ToString();
    }    

    private void ClickButtonLevel()
    {
        //chon level
        //Khi duoc nhan,doi Sprite doi mapCurrent
        Debug.Log("Chon map " + idMap);
    }    



}
