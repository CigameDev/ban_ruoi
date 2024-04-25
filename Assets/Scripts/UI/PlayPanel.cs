using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using Game02ToolEditor;
using DG.Tweening;
using System;
using MoreMountains.Tools;
using SpaceShip.Core;
using SpaceShip.Data;
using System.Data.Common;
using ScriptableObjectArchitecture;

public class PlayPanel : MonoBehaviour, MMEventListener<DropCoinValue>, MMEventListener<LevelUpValue>,MMEventListener<AddExpEvent>
{
    [SerializeField] Image fillImageExp;
    [SerializeField] GameObject expSlider;
    [SerializeField] TMP_Text levelText;
    [SerializeField] CardPanel cardPanel;
    [SerializeField] TMP_Text txtFps;
    [SerializeField] TMP_Text txtClock;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] Button cheatButton;
    public GameEvent eventPlaneLevelUp;

    [Header("Gold UI")]
    public TMP_Text txtGold;

    private float expIncreaseTime = 1f;

    private List<ExpConfig> listExps;
    private float curExp = 0;
    private float remainExp = 0;
    private float level = 1;
    private int lastWaveIndex;

    public float updateInterval = 0.5f;

    float accum = 0.0f;
    int frames = 0;
    float timeleft;
    float fps;
    int totalWave;
    int currentWave;
    private float _goldValue;
    private float _curGoldValue;
    private float waveTime;
    private bool countTime;
    private float expRate = 1f;

    public List<EffectInstance> effectInstances = new();
    public CharacterStatComponent target;

    private void Awake()
    {
        totalWave = MapManager.Instance._mapData.waveIds.Count;
        currentWave = Manager.Instance.saveData.waveId + 1;

        Debug.Log("map hien tai co " + totalWave);
    }
    private void Start()
    {
        
        _goldValue = Manager.Instance.saveData.pickedGold;
        txtGold.text = _goldValue.ToString();


        var dataExp = Resources.Load<ListExpConfig>("ListExpConfig");
        listExps = dataExp.listExpConfig;
        if (GameServiceManager.Instance.isResumeGame)
        {
            StartCoroutine(LoadData());
        }
        countTime = true;
        cheatButton.onClick.AddListener(OnClickCheatButton);

    }

    private void OnClickCheatButton()
    {
        UIManager.Instance.ShowCheatPanel();
    }

    private IEnumerator LoadData()
    {
        if (!GameServiceManager.Instance.isResumeGame) yield break;
        yield return new WaitUntil(() => { return Manager.Instance.saveData != null; });

        level = Manager.Instance.saveData.level;
        curExp = Manager.Instance.saveData.exp;
        remainExp = Manager.Instance.saveData.expRemain;
        levelText.text = "Lv " + level;
        fillImageExp.fillAmount = remainExp / 1000;

    }

    private void OnEnable()
    {
       // _goldValue = GameDatabase.Instance.dataPlayer.Value.saveLevelData.pickedGold;

        waveText.text = $"{currentWave}/{totalWave}";
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.AddListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        MMEventManager.AddListener<DropCoinValue>(this);
        MMEventManager.AddListener<LevelUpValue>(this);
        MMEventManager.AddListener<AddExpEvent>(this);
        txtGold.text = _goldValue.ToString();


    }
    
    private void OnShowExpSlider(IMessage rMessage)
    {
        bool isShow = (bool)rMessage.Data;
        expSlider.SetActive(isShow);
    }
   

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.RemoveListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        MMEventManager.RemoveListener<DropCoinValue>(this);
        MMEventManager.RemoveListener<LevelUpValue>(this);
        MMEventManager.RemoveListener<AddExpEvent>(this);
    }

    private void OnDestroy()
    {
        cheatButton.onClick.RemoveListener(OnClickCheatButton);
    }

    void Update()
    {
        timeleft -= Time.deltaTime;
        accum += Time.timeScale / Time.deltaTime;
        ++frames;

        // Interval ended - update GUI text and start new interval
        if (timeleft <= 0.0)
        {
            // display two fractional digits (f2 format)
            fps = (accum / frames);
            timeleft = updateInterval;
            accum = 0.0f;
            frames = 0;
            txtFps.text = $"{fps} FPS";
        }
        if (!countTime) return;
        waveTime += Time.deltaTime;
        txtClock.text = TimeSpan.FromSeconds(waveTime).ToString("mm\\:ss\\.fff");
    }

    private void WinMap()
    {
        int mapUnlocked = DataManager.Instance.map.mapUnlocked;
        int mapCurrent = DataManager.Instance.map.mapCurrent;

        if (mapCurrent == mapUnlocked && mapUnlocked < MapManager.Instance.NumberMap)
        {
            mapUnlocked++;
            DataManager.Instance.map.mapUnlocked = mapUnlocked;
            DataManager.Instance.map.wavePassed = 0;
            DataManager.Instance.SaveData();
        }
        if (mapUnlocked == MapManager.Instance.NumberMap)
        {
            DataManager.Instance.map.winAll = true;
            // DataManager.Instance.SaveData();
        }    
        //UIManager.Instance.ShowWinPanel();
        UIManager.Instance.SetPlayerControll(false);
    }

    public void AddExp(float amount)
    {
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.ReceiveExp);
        bool levelUp = amount + remainExp >= 1000;
        curExp += amount;
        var time = (int)Math.Floor((amount + remainExp) / 1000);
        remainExp = ( amount + remainExp) % 1000;

        if (levelUp)
        {
            GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.SelectingAbility);
            fillImageExp.DOFillAmount(1, expIncreaseTime).SetLoops(time - 1 > -1 ? time - 1 : 0).OnComplete(() =>
            {
                TweenRemain(true);
            });
        }
        else
        {
            TweenRemain(false);
        }
    }

    private void OnWaveEnd(IMessage mes)
    {
        countTime = false;
        // Debug.Log("Da vuot qua " + Manager.Instance.saveData.waveId + " Wave" + currentWave);
        int indexCurWave = Manager.Instance.saveData.waveId;
        int indexCurMap = DataManager.Instance.map.mapCurrent;

        if (indexCurMap == DataManager.Instance.map.mapUnlocked)
        {
            int wavePassed = DataManager.Instance.map.wavePassed;
            //if (Manager.Instance.saveData.waveId > wavePassed)
            if (indexCurWave > wavePassed)
            {
                wavePassed++;
                DataManager.Instance.map.wavePassed = wavePassed;
            }    
        }    

        UIManager.Instance.ShowClearImage();

        var waveIndex = (int)mes.Data;

        //if (Manager.Instance.saveData.waveId == totalWave)
        if (indexCurWave == totalWave)
        {
            Manager.Instance.isEndGame = true;
            //Dien may bay bay nhanh
            UIManager.Instance.EffectWinMap();
            //Invoke(nameof(WinMap), 3f);
            WinMap();
            return;
        }
        //Time.timeScale = 0f;
        var mapIndex = MapManager.Instance.GetCurrentMapIndex() + 1;
        var expConfig = listExps.Find(e => e.wave == waveIndex && e.level == mapIndex);

        //if (expConfig == null)
        //{
        //    waveIndex = lastWaveIndex;
        //    expConfig = listExps.Find(e => e.wave == waveIndex && e.level == mapIndex); // for endless play
        //}

        //Debug.Log($"update exp {waveIndex} {remainExp} {expConfig.wave} {expConfig.expReward}");
        bool isGameOver = expConfig == null;
        if (isGameOver)
        {
            UIManager.Instance.OnGameOver();
            
        }
        else
        {
            float expAdd = expConfig.expReward * Manager.Instance.rateExp;
            AddExp(expAdd);
        }
        /*if (expConfig != null && expConfig.expReward * Manager.Instance.rateExp + remainExp >= 1000)
        {
            // lastWaveIndex = waveIndex;
            curExp += expConfig.expReward * Manager.Instance.rateExp;
            remainExp = (expConfig.expReward * Manager.Instance.rateExp + remainExp) % 1000;
            var time = (int)Math.Floor((expConfig.expReward * Manager.Instance.rateExp + remainExp) / 1000);

            fillImageExp.DOFillAmount(1, expIncreaseTime).SetLoops(time - 1 > -1 ? time - 1 : 0).OnComplete(() => {
                TweenRemain(true);
            });
            //
        } else if (expConfig != null && expConfig.expReward  * Manager.Instance.rateExp + remainExp < 1000)
        {
            curExp += expConfig.expReward * Manager.Instance.rateExp;
            remainExp += expConfig.expReward * Manager.Instance.rateExp;
            TweenRemain(false);
        } else
        {
        }*/
        Manager.Instance.saveData.exp = curExp;
        Manager.Instance.saveData.level = level;
        Manager.Instance.saveData.expRemain = remainExp;

    }

    private void TweenRemain(bool levelUp) {
        if (UIManager.Instance.CheckLuckyWheelOpen())
        {
            Manager.Instance.levelUpNumb += 1;

            return;
        }
        if (levelUp)
        {
            eventPlaneLevelUp?.Raise();
            levelText.text = $"Lv {++level}";
            fillImageExp.fillAmount = 0;
            Manager.Instance.UpdateLevel();

        }

        if (remainExp == 0)
        {
            //VfxManager.instance.SpawnPowerUpVfx(PlaneController.Instance.GetPlanePosition());
            
            StartCoroutine(WaitShowCardPanel());
            UIManager.Instance.SetPlayerControll(false);
        }
        else
        {
            fillImageExp.DOFillAmount(remainExp / 1000, expIncreaseTime).OnComplete(() =>
            {
                if (!levelUp)
                {
                    //Check xem start wave hay 
                    bool isMotherShip = GameManager.Instance.IsWaveMotherShip(currentWave);
                    if (isMotherShip)
                    {
                        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.Mothership);
                    }
                    else
                    {
                        MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 0f);
                    }
                    MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, false, 1f);
                    return;
                }
                //VfxManager.instance.SpawnPowerUpVfx(PlaneController.Instance.GetPlanePosition());
                
                StartCoroutine(WaitShowCardPanel());
                UIManager.Instance.SetPlayerControll(false);
            });
        }
    }
    private IEnumerator WaitShowCardPanel()
    {
        string des = I2.Loc.LocalizationManager.GetTranslation("UI/LevelUp");

        UIManager.Instance.SpawnLevelUptext(des);
        yield return new WaitForSeconds(GameConst.WAIT_TIME_SHOW_CARDPANEL);
        cardPanel.Show();
    }    
    private void OnStartWave(IMessage mes)
    {
        bool canStart = (bool)mes.Data;
        if (!canStart)
        {
            LevelUpByItem();
            return;
        } 
        currentWave++;
        waveText.text = $"{currentWave}/{totalWave}";
        cardPanel.Hide();
        waveTime = 0;
        countTime = true;
    }

   
    public void OnMMEvent(DropCoinValue eventType)
    {
        float pickGold = Mathf.Floor(eventType.coinValue * Manager.Instance.rateGold);
        _goldValue += pickGold;
        txtGold.text = _goldValue.ToString();
        Manager.Instance.saveData.pickedGold = _goldValue;
        DataManager.Instance.currency.goldNumber += pickGold;
        // DataManager.Instance.SaveData();
    }

    public void LevelUpByItem()
    {
        Manager.Instance.levelUpNumb -= 1;
        MMEventManager.TriggerEvent(new LevelUpNumbDecreased()
        {
            levelUpNumb = Manager.Instance.levelUpNumb
        });
        levelText.text = $"Lv {++level}";
        fillImageExp.fillAmount = 0;
        Manager.Instance.UpdateLevel();
        cardPanel.Show();
        UIManager.Instance.SetPlayerControll(false);
    }

    public void OnMMEvent(LevelUpValue eventType)
    {
        Manager.Instance.levelUpNumb = eventType.levelUpNumb;
    }

    public void OnMMEvent(AddExpEvent addExpEventType)
    {
       AddExp(addExpEventType.amount);
    }
}


[System.Serializable]
public class AddExpEvent
{
    public float amount;
}
