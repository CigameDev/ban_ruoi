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
using MoreMountains.Feedbacks;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using AudioManager;
using SpaceShip.Audio;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class PlayPanel : MonoBehaviour, MMEventListener<DropCoinValue>, MMEventListener<LevelUpValue>, MMEventListener<AddExpEvent>, MMEventListener<SelectCardEventData>
{
    [SerializeField] Image fillImageExp;
    [SerializeField] GameObject expSlider;
    [SerializeField] TMP_Text levelText;
    [SerializeField] CardPanel cardPanel;
    [SerializeField] TMP_Text txtFps;
    [SerializeField] TMP_Text txtClock;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] Button pauseButton;
    public GameEvent eventPlaneLevelUp;

    [Header("Gold UI")]
    public TMP_Text txtGold;
    [Header("Hide")]
    [SerializeField] GameObject hideObject;
    [SerializeField] CanvasGroup sliderCanvasGroup, fillExpCanvasGroup, levelTextCanvasGroup;
    [SerializeField] Button cheatButton;
    [SerializeField] IntVariable allGoldVariable;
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
    public float baseExpAmount = 1000f;

    private Inventory inventory;
    private BaseItem goldItem;
    private void Start()
    {
        currentWave = Manager.Instance.saveData.waveId + 1;
        _goldValue = Manager.Instance.saveData.pickedGold;
        inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
        goldItem = GameDatabase.instance.goldItem;
        StartCoroutine(IELoadMap());

        MMEventManager.TriggerEvent(new LoadNewSceneEvent());
        //waveText.text = $"{currentWave}/{totalWave}";

        txtGold.text = _goldValue.ToString();


        var dataExp = Resources.Load<ListExpConfig>("ListExpConfig");
        listExps = dataExp.listExpConfig;
        if (GameServiceManager.Instance.isResumeGame)
        {
            StartCoroutine(LoadData());
        }
        countTime = true;
        pauseButton.onClick.AddListener(OnClickPauseButton);

        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.AddListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        MMEventManager.AddListener<DropCoinValue>(this);
        MMEventManager.AddListener<LevelUpValue>(this);
        MMEventManager.AddListener<AddExpEvent>(this);
        MMEventManager.AddListener<SelectCardEventData>(this);
#if ENABLE_CHEAT
        if (cheatButton != null)
        {
            cheatButton.gameObject.SetActive(true);
        }
#endif
    }
    private IEnumerator IELoadMap()
    {
        yield return new WaitUntil(() => (MapManager.Instance && MapManager.Instance._mapData != null));
        totalWave = MapManager.Instance._mapData.waveIds.Count;
        waveText.text = $"{currentWave}/{totalWave}";

    }
    public void OnClickHideHUDBtn()//Inspector ,cheatpanel=>show hide HUD Btn
    {
        if (hideObject.activeInHierarchy == true)
        {
            hideObject.SetActive(false);
            sliderCanvasGroup.alpha = 0f;
            fillExpCanvasGroup.alpha = 0f;
            levelTextCanvasGroup.alpha = 0f;
            UIManager.Instance.hideHUD = true;
            PlaneController.Instance.hPPlaneManager.Hide();
        }
        else
        {
            hideObject.SetActive(true);
            sliderCanvasGroup.alpha = 1f;
            fillExpCanvasGroup.alpha = 1f;
            levelTextCanvasGroup.alpha = 1f;
            UIManager.Instance.hideHUD = false;
            PlaneController.Instance.hPPlaneManager.Show();
        }
    }

    private void OnClickPauseButton()
    {
        UIManager.Instance.ShowPauseSettingPanel();
    }



    private IEnumerator LoadData()
    {
        if (!GameServiceManager.Instance.isResumeGame) yield break;
        yield return new WaitUntil(() => { return Manager.Instance.saveData != null; });
        currentWave = Manager.Instance.saveData.waveId + 1;
        waveText.text = $"{currentWave}/{totalWave}";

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
        //MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        //MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        //MessageDispatcher.AddListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        //MMEventManager.AddListener<DropCoinValue>(this);
        //MMEventManager.AddListener<LevelUpValue>(this);
        //MMEventManager.AddListener<AddExpEvent>(this);
        txtGold.text = _goldValue.ToString();

    }

    private void OnShowExpSlider(IMessage rMessage)
    {
        bool isShow = (bool)rMessage.Data;
        expSlider.SetActive(isShow);
    }


    private void OnDisable()
    {
        //MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        //MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        //MessageDispatcher.RemoveListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        //MMEventManager.RemoveListener<DropCoinValue>(this);
        //MMEventManager.RemoveListener<LevelUpValue>(this);
        //MMEventManager.RemoveListener<AddExpEvent>(this);
    }

    private void OnDestroy()
    {
        pauseButton.onClick.RemoveListener(OnClickPauseButton);


        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.RemoveListener(EventsMessages.SHOW_EXP_SLIDER, OnShowExpSlider);

        MMEventManager.RemoveListener<DropCoinValue>(this);
        MMEventManager.RemoveListener<LevelUpValue>(this);
        MMEventManager.RemoveListener<AddExpEvent>(this);
        MMEventManager.RemoveListener<SelectCardEventData>(this);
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

    [Button]
    private void WinMap()
    {
        SoundManager.FastPlaySound(AudioConstant.WIN_SFX);
        int mapUnlocked = DataManager.Instance.map.mapUnlocked;
        int mapCurrent = DataManager.Instance.map.mapCurrent;
        if (mapCurrent == mapUnlocked)
        {
            mapUnlocked++;
            PlayerPrefs.SetInt("UnlockMap", mapUnlocked);
            DataManager.Instance.map.mapUnlocked = mapUnlocked;
            DataManager.Instance.map.wavePassed = 0;
            DataManager.Instance.SaveData();
            MMEventManager.TriggerEvent(new FirstWinMapEvent()
            {
                map = DataManager.Instance.map.GetBestMap()
            });

        }
        UIManager.Instance.SetPlayerControll(false);
    }

    private void PlayUXExpUp(int loop = 1)
    {
        var mat = fillImageExp.material;
        mat.SetFloat("_ShineLocation", 0f);
        DOTween.To(() => mat.GetFloat("_ShineLocation"),
            x => mat.SetFloat("_ShineLocation", x),
            1, expIncreaseTime).SetEase(Ease.InOutQuad).SetLoops(loop);
    }
    public MMF_Player mmAddExp;
    public void AddExp(float amount)
    {
        var expBonus = PlaneController.Instance.GetOwner().GetStatValue(StatType.expBonus);
        if (GameDatabase.Instance.ABTestEnabled)
        {
            amount = baseExpAmount;
        }
        amount *= (1f + expBonus);
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.ReceiveExp);
        fillImageExp.fillAmount = remainExp / 1000;
        bool levelUp = amount + remainExp >= 1000;
        curExp += amount;
        var time = (int)Math.Floor((amount + remainExp) / 1000);
        remainExp = (amount + remainExp) % 1000;

        if (levelUp)
        {
            GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.SelectingAbility);

            int loop = time - 1 > -1 ? time - 1 : 0;
            PlayUXExpUp(loop);
            // if (mmAddExp != null)
            // {
            //     mmAddExp.PlayFeedbacks();
            // }
            fillImageExp.DOFillAmount(1, expIncreaseTime).SetLoops(loop).OnComplete(() =>
            {
                TweenRemain(true);
            });
        }
        else
        {
            TweenRemain(false);
        }
    }

    public bool IsWin => currentWave == totalWave;
    private void OnWaveEnd(IMessage mes)
    {
        countTime = false;
        int indexCurMap = DataManager.Instance.map.mapCurrent;
        Debug.Log("Current wave " + currentWave);
        if (indexCurMap == DataManager.Instance.map.mapUnlocked)
        {
            int wavePassed = DataManager.Instance.map.wavePassed;
            if (currentWave > wavePassed)
            {
                wavePassed++;
                DataManager.Instance.map.wavePassed = wavePassed;
                DataManager.Instance.SaveData();
            }
        }

        UIManager.Instance.ShowClearImage();

        if (currentWave == totalWave)
        {
            Debug.Log("win roi");
            Manager.Instance.isEndGame = true;
            //Dien may bay bay nhanh
            UIManager.Instance.EffectWinMap();
            WinMap();
            return;
        }
        var mapIndex = MapManager.Instance.GetCurrentMapIndex() + 1;
        var expConfig = listExps.Find(e => e.wave == currentWave && e.level == mapIndex);
        if (UIManager.Instance.hideHUD)
        {
            expConfig.expReward = 1f;
        }
        bool isGameOver = expConfig == null;
        if (isGameOver)
        {
            UIManager.Instance.OnGameOver();

        }
        else
        {
            float expAdd = expConfig.expReward;
            AddExp(expAdd);
        }
    }

    private void SaveDataExp()
    {
        Manager.Instance.saveData.exp = curExp;
        Manager.Instance.saveData.level = level;
        Manager.Instance.saveData.expRemain = remainExp;
    }

    public MMF_Player mmLevelUp;
    private void TweenRemain(bool levelUp)
    {
        if (UIManager.Instance.CheckLuckyWheelOpen())
        {
            Manager.Instance.levelUpNumb += 1;

            return;
        }

        if (levelUp)
        {
            eventPlaneLevelUp?.Raise();
            levelText.text = $"Lv {++level}";
            Manager.Instance.UpdateLevel();

            if (mmLevelUp != null)
            {
                mmLevelUp.PlayFeedbacks();
            }
        }

        if (remainExp == 0)
        {
            //VfxManager.instance.SpawnPowerUpVfx(PlaneController.Instance.GetPlanePosition());

            StartCoroutine(WaitShowCardPanel());
            UIManager.Instance.SetPlayerControll(false);
        }
        else
        {
            PlayUXExpUp();

            fillImageExp.fillAmount = 0;
            // if (mmAddExp != null)
            // {
            //     mmAddExp.PlayFeedbacks();
            // }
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
                StartCoroutine(WaitShowCardPanel());
                UIManager.Instance.SetPlayerControll(false);
            });
        }
    }


    public void OnMMEvent(SelectCardEventData eventType)
    {
        SaveDataExp();
    }
    private IEnumerator WaitShowCardPanel()
    {
        string des = I2.Loc.LocalizationManager.GetTranslation("UI/LevelUp");

        UIManager.Instance.SpawnLevelUptext(des);
        yield return new WaitForSeconds(GameConst.WAIT_TIME_SHOW_CARDPANEL);

        MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, false, 0f);
        Debug.Log("Show card panel");
        cardPanel.Show();
    }
    private void OnStartWave(IMessage mes)
    {
        fillImageExp.fillAmount = remainExp / 1000;
        Debug.Log("startwave");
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
        // float pickGold = Mathf.Floor(eventType.coinValue * Manager.Instance.rateGold);
        var bonusGold = PlaneController.Instance.GetOwner().GetStatValue(StatType.goldBonus);
        float pickGold = Mathf.Floor(eventType.coinValue * (1f + bonusGold));
        _goldValue += pickGold;
        txtGold.text = _goldValue.ToString();
        Manager.Instance.saveData.pickedGold = _goldValue;

        //DataManager.Instance.currency.goldNumber += pickGold;

        //inventory.AddItem(goldItem, (int)pickGold);
        //GameDatabase.instance.playerDataVariable.Raise();

        //GameDatabase.Instance.ClaimGold((int)pickGold);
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
        fillImageExp.fillAmount = 1f;
        if (mmLevelUp != null) mmLevelUp.PlayFeedbacks();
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
    public void ShowPauseButton(bool isShow)
    {
        pauseButton.gameObject.SetActive(isShow);
    }
}


[System.Serializable]
public class AddExpEvent
{
    public float amount;
}

[System.Serializable]
public class FirstWinMapEvent
{
    public int map;
}