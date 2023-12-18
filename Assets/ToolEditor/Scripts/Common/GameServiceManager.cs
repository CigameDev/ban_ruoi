using Game02ToolEditor;
using Game02ToolEditor.Wave;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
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

    const float laneWidth = 5.625f;

    public EnemySettings enemySettings;

    public AttackParternSettings atkParternSettings;

    public WeaponSettings weaponSettings;

    public PlaneSettings planeSettings;

    public BossSettings bossSettings;

    public ListEnemies s_ListEnemies;

    public ListEnemies s_ListTraps;

    public EnemyRankSettings enemyRankSettings;

    public EliteAtkConfig s_listEliteAtk;

    public bool isResumeGame;

    public int EditorPlayResolutionIndex = 5;

    public int EditorWaveResolutionIndex = 6;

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
        //_bgOverlay.gameObject.SetActive(true);
        /*GetBasket();*/
        //StartCoroutine("LoadData");
        enemySettings = Resources.Load<EnemySettings>("EnemySettings");
        atkParternSettings = Resources.Load<AttackParternSettings>("AttackParternSettings");
        weaponSettings = Resources.Load<WeaponSettings>("WeaponSettings");
        planeSettings = Resources.Load<PlaneSettings>("PlaneSettings");
        bossSettings = Resources.Load<BossSettings>("BossSettings");
        s_ListEnemies = Resources.Load<ListEnemies>("ListEnemies");
        s_ListTraps = Resources.Load<ListEnemies>("ListTrap");
        enemyRankSettings = Resources.Load<EnemyRankSettings>("EnemyRankSettings");
        s_listEliteAtk = Resources.Load<EliteAtkConfig>("EliteAtkConfig");

    }

    IEnumerator LoadData()
    {
        yield return new WaitUntil(() => MapManager.Instance.GetMaps() != null && WaveManager.Instance._waves != null);
        
        HideBgOverlay();
    }

    public bool SetupMap()
    {
        var mapManager = MapManager.Instance;
        var waveManager = WaveManager.Instance;
        if (mapManager == null || waveManager == null) return true;
        var mapData = mapManager._mapData;
        var waves = waveManager._waves;
        var listWaves = waves.waveDatas;
        var waveIds = mapData.waveIds;

        foreach (var wave in listWaves.Where(w => waveIds.Contains(w.id)))
        {
            var waveData = SetupWave(wave);
        }

        return true;
    }

    public WaveData SetupWave(WaveData wave)
    {
        wave.formationsDes = new();
        var loopCount = wave.formations.Count > 0 ? wave.formations.Count : 1;
        for (var formationIndex = 0; formationIndex < loopCount; formationIndex++)
        {
            var desInFormation = new Dictionary<string, Vector3>();
            foreach (PathInWave path in wave.paths)
            {
                if (formationIndex == 0)
                {
                    path.spawnPoints = new Dictionary<string, Vector3>();
                    path.destOffsets = new Dictionary<string, Vector3>();
                }
                for (var k = 0; k < path.totalEnemy; k++)
                {
                    var dest = GetPositionInFormation(wave, path.index, k + 1, formationIndex);
                    var desOffset = Vector3.zero;
                    var spawnPoint = path.pathData.points[0].position;

                    if (wave.isPre)
                    {
                        desOffset = dest - path.pathData.points.Last().position;
                        spawnPoint = path.pathData.points[0].position + desOffset;

                        var pathDistance = path.pathData.points.Sum(point => CalculateDistance(point.segments));
                        var pathDuration = path.pathData.points.Sum(point => point.speed);

                        foreach (PointData point in path.pathData.points)
                        {
                            var p = point.position + desOffset;
                            //point.UpdatePosition(p);

                            float nextPointDistance = CalculateDistance(point.segments);
                            float speed = CalculatePointSpeed(point, nextPointDistance, pathDistance, pathDuration);
                            point.UpdateRealSpeed(speed);
                        }
                    }
                    if(formationIndex == 0) {
                        path.spawnPoints[$"{path.index}-{k + 1}"] = spawnPoint;
                        path.destOffsets[$"{path.index}-{k + 1}"] = desOffset;
                    }
                    desInFormation[$"{path.index}-{k + 1}"] = dest;
                }
                SetupEnemyInPath(path, path.enemyName, path.isBoss);
            }
            wave.formationsDes.Add(desInFormation);
        }

        return wave;
    }

    private float CalculatePathDistance(PathInWave path)
    {
        float pathDistance = 0f;
        foreach (var point in path.pathData.points)
        {
            pathDistance += CalculateDistance(point.segments);
        }
        return pathDistance;
    }

    private float CalculatePathDuration(PathInWave path)
    {
        float pathDuration = 0f;
        foreach (var point in path.pathData.points)
        {
            pathDuration += point.speed;
        }
        return pathDuration;
    }

    public void SetupEnemyInPath(PathInWave path, string enemyName, bool isBossWave)
    {

        var enemyNameArr = enemyName.Split("&");
        var enemyNameStr = enemyNameArr[0];
        if (isBossWave)
        {
            var settings = GameServiceManager.Instance.bossSettings;
            var bossData = settings.listBosses.Find(b => b.name == enemyNameStr);
            path.enemy = bossData;
            path.enemyRank = bossData.enemyRank;
            path.enemyType = EnemyType.Boss;
        }
        else
        {
            var settings = GameServiceManager.Instance.s_ListEnemies;
            var enemyData = settings.enemies.Find(b => b.name == enemyNameStr);
            if(enemyData != null)
            {
                path.enemy = enemyData;
                path.enemyRank = enemyData.enemyRank;
                path.enemyType = enemyData.enemyType;
            } 
        }
    }

    private float CalculatePointSpeed(PointData point, float nextPointDistance, float pathDistance, float pathDuration)
    {
        float velocity = nextPointDistance / point.speed;
        return velocity / (pathDistance / pathDuration);
    }

    private float CalculateDistance(List<Vector3> list)
    {
        var distance = 0f;
        for (int i = 0; i < list.Count - 1; i++)
        {
            distance += Vector3.Distance(list[i], list[i + 1]);
        }
        return distance;
    }

    private Vector3 GetPositionInFormation(WaveData waveData, int pathIndex, int index, int i = 0)
    {
        List<FormationInWave> listFormations = new();
        if (waveData != null)
        {
            listFormations = waveData.formations;
        }
        if (listFormations == null || listFormations.Count <= 0)
        {
            return new Vector3();
        }
        var formation = listFormations[i];
        FormationData data = formation.formationData;
        var enemyGrid = JsonConvert.DeserializeObject<string[,]>(formation.enemyPositions);
        var enemyPos = $"{ pathIndex }-{index}";
        var colLength = enemyGrid.GetLength(0);
        var rowLength = enemyGrid.GetLength(1);
        var listSelectedEnemies = new List<EnemyGridCell>();
        for (int x = 0; x < colLength; x++)
        {
            for (int y = 0; y < rowLength; y++)
            {
                if (!string.IsNullOrEmpty(enemyGrid[x, y]) && enemyGrid[x, y] != "0")
                {
                    var cell = new EnemyGridCell(x, y, enemyGrid[x, y]);
                    //Debug.Log($"enemyGrid[x, y] {enemyGrid[x, y]}");
                    var enemyStringArr = enemyGrid[x, y].Split(",");
                    if (enemyStringArr.Length > 1)
                    {
                        cell.enemyColor = (EnemyColor)System.Enum.Parse(typeof(EnemyColor), enemyStringArr[1]);
                        cell.enemyPos = enemyStringArr[0];
                    }
                    listSelectedEnemies.Add(cell);
                }
            }
        }
        var enemyCell = listSelectedEnemies.Find(c => c.enemyPos == enemyPos);
        if (enemyCell == null) return new Vector3(0, 0, 0);
        formation.enemyGridCells = listSelectedEnemies;
        formation.colLength = colLength;
        formation.rowLength = rowLength;
        var cellWidth = enemySettings.gridEnemyWidth / colLength;
        var destination = new Vector3(-enemySettings.gridEnemyWidth / 2 + cellWidth * (enemyCell.col), 5 - (cellWidth * (enemyCell.row)), 0f);
        destination += new Vector3(cellWidth / 2, 0, 0);
        var offset = WaveManager.Instance.GetPreviewPanelOffset();
        //Debug.Log($"enemyPos {enemyPos} enemyCell {enemyCell.col} {enemyCell.row}  i {i}");
        destination += offset;
        return destination;
    }

    private void OnEnable()
    {
        //EventDispatcher.AddListener(EventMessages.ON_LOAD_MAP_COMPLETE, OnGetMapSuccess);
    }

    private void OnDisable()
    {
        //EventDispatcher.RemoveListener(EventMessages.ON_LOAD_MAP_COMPLETE, OnGetMapSuccess);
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

    public void ChangeResolution(int sizeIndex = 4)
    {
#if UNITY_EDITOR
        var assembly = typeof(Editor).Assembly;
        var gameView = assembly.GetType("UnityEditor.GameView");
        var instance = EditorWindow.GetWindow(gameView);
        gameView.GetMethod("SizeSelectionCallback")!.Invoke(instance, new object[] { sizeIndex, null });
#endif
    }
}
