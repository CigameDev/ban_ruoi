using Game02ToolEditor;
using Game02ToolEditor.Wave;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameServiceManager : MonoBehaviour
{
    [SerializeField] private UIMessageFloat[] _floatMessages;
    [SerializeField] private Image _bgOverlay;
    [SerializeField] private Image _loading;

    public Action<string> EventOnGetPathSuccess { get; set; }

    public Action<string> EventOnGetWaveSuccess { get; set; }

    public Action<string> EventOnGetMapSuccess { get; set; }

    public Action<int, string> EventOnGetDataError { get; set; }

    public Action EventOnReplaceBasketSuccess { get; set; }

    public Action<int, string> EventOnReplaceBasketError { get; set; }

    public static GameServiceManager Instance { get; private set; }

    private string saveData;

    private string wavesData;

    private string mapsData;

    private TableName curTableRequest;

    public bool isSaving;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }
    // Start is called before the first frame update
    void Start()
    {
        _bgOverlay.gameObject.SetActive(true);
        /*GetBasket();*/
        StartCoroutine("LoadData");
    }

    IEnumerator LoadData()
    {
        yield return new WaitUntil(() => MapManager.Instance.GetMaps() != null && WaveManager.Instance._waves != null);
        HideBgOverlay();
    }

    private void OnEnable()
    {
        EventDispatcher.AddListener(EventMessages.ON_LOAD_MAP_COMPLETE, OnGetMapSuccess);
    }

    private void OnDisable()
    {
        EventDispatcher.RemoveListener(EventMessages.ON_LOAD_MAP_COMPLETE, OnGetMapSuccess);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GetBasket()
    {
        API.GetBasket("pathBasket19", OnGetPathSuccess, OnGetDataError);

        API.GetBasket("waveBasket63", OnGetWaveSuccess, OnGetDataError);

        API.GetBasket("mapBasket47", OnGetMapSuccess, OnGetDataError);
    }

    private void OnGetPathSuccess(string data)
    {
        saveData = data;
        isSaving = false;
    }

    private void OnGetWaveSuccess(string data)
    {
        wavesData = data;
        isSaving = false;
    }

    private void OnGetMapSuccess(object data)
    {
        //mapsData = (string)data;
        isSaving = false;
        EventOnGetMapSuccess?.Invoke(mapsData);
        HideBgOverlay();
    }

    private void OnGetDataError(int errorCode, string error)
    {
        Debug.LogError($"{errorCode} {error}");
        Invoke("GetBasket", 5f);
    }

    public void ReplaceBasket(TableName tableName, string json)
    {
        if (isSaving) return;
        curTableRequest = tableName;
        switch (tableName)
        {
            case TableName.Path:
                API.ReplaceBasket(json, "pathBasket19", OnReplaceBasketSuccess, EventOnReplaceBasketError);
                break;
            case TableName.Wave:
                API.ReplaceBasket(json, "waveBasket63", OnReplaceBasketSuccess, EventOnReplaceBasketError);
                break;
            case TableName.Map:
                API.ReplaceBasket(json, "mapBasket47", OnReplaceBasketSuccess, EventOnReplaceBasketError);
                break;
        }
        isSaving = true;
    }

    private void OnReplaceBasketSuccess()
    {
        switch (curTableRequest)
        {
            case TableName.Path:
                API.GetBasket("pathBasket19", OnGetPathSuccess, OnGetDataError);
                break;
            case TableName.Wave:
                API.GetBasket("waveBasket63", OnGetWaveSuccess, OnGetDataError);
                break;
            case TableName.Map:
                API.GetBasket("mapBasket47", OnGetMapSuccess, OnGetDataError);
                break;
        }
    }

    public string GetData(TableName tableName)
    {
        var data = "";
        switch (tableName)
        {
            case TableName.Path:
                data = saveData;
                break;
            case TableName.Wave:
                data = wavesData;
                break;
            case TableName.Map:
                data = mapsData;
                break;
        }
        return data;
    }

    public void ShowFloatMessage(string content)
    {
        foreach (var m in _floatMessages)
        {
            if (!m.CanShow(content)) continue;
            m.Show(content);
            _bgOverlay.gameObject.SetActive(true);
            break;
        }
    }

    public void HideBgOverlay()
    {
        _bgOverlay.gameObject.SetActive(false);
    }

    public void ShowLoading(bool show = true)
    {
        _bgOverlay.gameObject.SetActive(show);
        _loading.gameObject.SetActive(show);
    }
}
