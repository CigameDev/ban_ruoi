using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.SO_Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TheraBytes.BetterUi;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] ListBGSO listBGSO;
    [SerializeField] EnergySO energySO;
    [SerializeField] private Transform _transformPlayer;

    public Transform transformPlayer=> _transformPlayer;

    [HideInInspector] public int mapPlay;
    [HideInInspector] public float screenPosYMax;
    [HideInInspector] public float screenPosXMax;
    [SerializeField] CardItemFadeAway cardItemFadeAway;
    public CardItemFadeAway CardItemFadeAway => cardItemFadeAway;
    private Camera cam;

    [SerializeField] private int idBg;

    private List<int> listIndexWaveMotherShip = new List<int>() { 9,15,19,25,29};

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

        mapPlay = DataManager.Instance.map.mapCurrent;
        Debug.Log("map current " + mapPlay);
        int amountBG = listBGSO.listBackGround.Count;

        if (mapPlay <= amountBG)
        {
            Instantiate(listBGSO.listBackGround[mapPlay - 1], Vector3.zero, Quaternion.identity);
        }
        else
        {
            Instantiate(listBGSO.listBackGround[amountBG - 1], Vector3.zero, Quaternion.identity);
        }

    }

  
    private void Start()
    {

#if UNITY_EDITOR
        screenPosXMax = 3f;
        screenPosYMax = 5.2f;
#else
        screenPosYMax = WorldSreenHeight();
        screenPosXMax = WorldScreenWidth();
#endif
      
        if(GameServiceManager.Instance.isResumeGame == false)
        {
            DataManager.Instance.currency.energyPoint -= energySO.energyPerPlay;
            //DataManager.Instance.currency.timeToFullEnergy += energySO.energyPerPlay * energySO.recoverTimeEnergy * 60f;
            DataManager.Instance.SaveData();
        }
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

    
    public float GetWorldSreenXMax()
    {
        Vector3 screenPos = new Vector3(Screen.width, Screen.height, 0);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        return worldPos.x;
    }    
    private int _lastWaveMotherShip = -1;
    public bool IsWaveMotherShip(int index)
    {
        if (_lastWaveMotherShip != index && listIndexWaveMotherShip.Contains(index))
        {
            _lastWaveMotherShip = index;
            return true;
        }
        return false;
    }    

}
