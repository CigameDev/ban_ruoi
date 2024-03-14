using SpaceShip.SO_Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] ListBGSO listBGSO;
    [SerializeField] private Transform _transformPlayer;

    public Transform transformPlayer=> _transformPlayer;

    [HideInInspector] public int mapPlay;
    [HideInInspector] public float screenPosYMax;
    [HideInInspector] public float screenPosXMax;
    [SerializeField] CardItemFadeAway cardItemFadeAway;
    public CardItemFadeAway CardItemFadeAway => cardItemFadeAway;
    private Camera cam;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }    
        else
        {
            Destroy(gameObject);
        }    
        cam = Camera.main;
        int indexMap = DataPlayer.alldata.mapCurrent;
        int amountBG = listBGSO.listBackGround.Count;
        if(indexMap <= amountBG)
        {
            Instantiate(listBGSO.listBackGround[indexMap - 1], Vector3.zero, Quaternion.identity);
        }
        else
        {
            Instantiate(listBGSO.listBackGround[amountBG -1], Vector3.zero, Quaternion.identity);
        }
        //Instantiate(listBGSO.listBackGround[0],Vector3.zero,Quaternion.identity);

    }

  
    private void Start()
    {
        mapPlay = DataPlayer.alldata.mapCurrent;

#if UNITY_EDITOR
        screenPosXMax = 3f;
        screenPosYMax = 5.2f;
#else
        screenPosYMax = WorldSreenHeight();
        screenPosXMax = WorldScreenWidth();
#endif

    }

    private float WorldScreenWidth()
    {
        float x  = cam.orthographicSize  * cam.aspect;
        return x;
    }   
    
    private float WorldSreenHeight()
    {
        float y = cam.orthographicSize;
        return y;
    }    

    private Vector3 GetScreenCornerPosition(Vector2 position)
    {
        Vector3 screenPos = new Vector3(position.x * screenPosXMax, position.y * screenPosYMax);
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        return worldPos;
    }

    private void ChangeTimeScale(float timeScale)
    {
        Time.timeScale = timeScale;
        //Time.maximumDeltaTime = timeScale;
        //Time.fixedDeltaTime = timeScale * 0.02f;
    }

    private IEnumerator IEChangeTimeScaleRealtime(float timeScale,float timeDelay,Action action)
    {
        ChangeTimeScale(timeScale);
        yield return new WaitForSecondsRealtime(timeDelay);
        ChangeTimeScale(1f);
        action?.Invoke();
    }    

    public void ChangeTimeScaleRealtime(float timeScale,float timeDelay,Action action)
    {
        StartCoroutine(IEChangeTimeScaleRealtime(timeScale, timeDelay,action));
    }


}
