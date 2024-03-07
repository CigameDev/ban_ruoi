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

public class PlayPanel : MonoBehaviour, MMEventListener<DropCoinValue>, MMEventListener<LevelUpValue>
{
    [SerializeField] Slider sliderExp;
    [SerializeField] TMP_Text levelText;
    [SerializeField] CardPanel cardPanel;
    [SerializeField] TMP_Text txtFps;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] Button cheatButton;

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

    public List<EffectInstance> effectInstances = new();
    public CharacterStatComponent target;

    private void Awake()
    {
        totalWave = MapManager.Instance._mapData.waveIds.Count;
        currentWave = Manager.Instance.saveData.waveId + 1;

        _goldValue = GameDatabase.Instance.dataPlayer.Value.goldNumber;
        Debug.Log("map hien tai co " + totalWave);
    }
    private void Start()
    {
        var dataExp = Resources.Load<ListExpConfig>("ListExpConfig");
        listExps = dataExp.listExpConfig;
        if (GameServiceManager.Instance.isResumeGame)
        {
            StartCoroutine(LoadData());
        }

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
        levelText.text = level.ToString();
        sliderExp.value = remainExp / 1000;
    }

    private void OnEnable()
    {
        waveText.text = $"{currentWave}/{totalWave}";
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.AddListener(EventsMessages.LUCKY_WHEEL_CLAIM_REWARD, OnLuckyWheelClaim);
        MMEventManager.AddListener<DropCoinValue>(this);
        MMEventManager.AddListener<LevelUpValue>(this);
        txtGold.text = _goldValue.ToString();
    }

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_START, OnStartWave);
        MessageDispatcher.RemoveListener(EventsMessages.LUCKY_WHEEL_CLAIM_REWARD, OnLuckyWheelClaim);
        MMEventManager.RemoveListener<DropCoinValue>(this);
        MMEventManager.RemoveListener<LevelUpValue>(this);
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
    }

    private void WinMap()
    {
        int mapUnlocked = DataPlayer.alldata.mapUnlocked;
        int mapCurrent = DataPlayer.alldata.mapCurrent;

        if (mapCurrent == mapUnlocked && mapUnlocked < MapManager.Instance.NumberMap)
        {
            mapUnlocked++;
            DataPlayer.alldata.mapUnlocked = mapUnlocked;
            //DataPlayer.SetMapCurrent(mapUnlocked);
            DataPlayer.alldata.mapCurrent = mapUnlocked;
            DataPlayer.alldata.wavePassed = 0;
        }
        if (mapUnlocked == MapManager.Instance.NumberMap)
        {
            DataPlayer.alldata.winAll = true;
        }    
        UIManager.Instance.ShowWinPanel();
        UIManager.Instance.SetPlayerControll(false);
    }
    private void OnWaveEnd(IMessage mes)
    {
        Debug.Log("Da vuot qua " + Manager.Instance.saveData.waveId + " Wave");
        int indexCurMap = DataPlayer.alldata.mapCurrent;

        if (DataPlayer.alldata.mapCurrent == DataPlayer.alldata.mapUnlocked)
        {
            int wavePassed = DataPlayer.alldata.wavePassed;
            if (Manager.Instance.saveData.waveId > wavePassed)
            {
                wavePassed++;
                DataPlayer.alldata.wavePassed = wavePassed;
            }    
        }    

        UIManager.Instance.ShowClearImage();

        var waveIndex = (int)mes.Data;

        if (Manager.Instance.saveData.waveId == totalWave)
        {
            Invoke(nameof(WinMap), 1.5f);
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
        if (expConfig != null && expConfig.expReward + remainExp >= 1000)
        {
            lastWaveIndex = waveIndex;
            curExp += expConfig.expReward;
            remainExp = (expConfig.expReward + remainExp) % 1000;
            var time = (int)Math.Floor((expConfig.expReward + remainExp) / 1000);
            sliderExp.DOValue(1, expIncreaseTime).SetLoops(time - 1 > -1 ? time - 1 : 0).OnComplete(() => {

                TweenRemain(true);
            });
            //
        } else if (expConfig != null && expConfig.expReward + remainExp < 1000)
        {
            curExp += expConfig.expReward;
            remainExp += expConfig.expReward;
            TweenRemain(false);
        } else
        {
            UIManager.Instance.OnGameOver();
        }
        Manager.Instance.saveData.exp = curExp;
        Manager.Instance.saveData.level = level;
        Manager.Instance.saveData.expRemain = remainExp;

    }

    private void TweenRemain(bool levelUp) {
        if (levelUp)
        {
            levelText.text = $"{++level}";
            sliderExp.value = 0;
            Manager.Instance.UpdateLevel();
        }

        if (remainExp == 0)
        {
            cardPanel.Show();
            UIManager.Instance.SetPlayerControll(false);
        }
        else
        {
            sliderExp.DOValue(remainExp / 1000, expIncreaseTime).OnComplete(() =>
            {
                if (!levelUp)
                {
                    MessageDispatcher.SendMessage(EventsMessages.PLAY_WAVE_START, 0f);
                    return;
                }
                cardPanel.Show();
                UIManager.Instance.SetPlayerControll(false);
            });
        }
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
    }

    public void OnMMEvent(DropCoinValue eventType)
    {
        _goldValue += eventType.coinValue;
        txtGold.text = _goldValue.ToString();
        GameDatabase.Instance.dataPlayer.Value.goldNumber = _goldValue;
        GameDatabase.Instance.dataPlayer.Raise();
    }

    private void OnLuckyWheelClaim(IMessage message)
    {
        var listRewardItems = (List<RewardItem>)message.Data;
        foreach (RewardItem rewardItem in listRewardItems)
        {
            ReceiRewardItem(rewardItem);
        }
    }

    private void ReceiRewardItem(RewardItem rewardItem) {
        bool isStack = false;
        var effect = rewardItem.itemConfig.item;
        foreach (var effExists in effectInstances)
        {
            if (effExists.effectItem == effect)
            {
                isStack = effExists.effectController.DoStack(effExists);
            }

            if (isStack)
            {
                effExists.effectController.ApplyEffectData(target);
                return;
            }
        }
        var newEffectInstance = new EffectInstance()
        {
            effectController = effect.effectController.Clone(), 
            effectItem = effect
        };
        var dropItemController = (EffectDropItem)newEffectInstance.effectController;
        dropItemController.dropItemConfig = rewardItem.itemConfig;
        effectInstances.Add(newEffectInstance);
        effectInstances[^1].effectController.ApplyEffectData(target);
    }

    public void LevelUpByItem()
    {
        Manager.Instance.levelUpNumb -= 1;
        MMEventManager.TriggerEvent(new LevelUpNumbDecreased()
        {
            levelUpNumb = Manager.Instance.levelUpNumb
        });
        levelText.text = $"{++level}";
        sliderExp.value = 0;
        Manager.Instance.UpdateLevel();
        cardPanel.Show();
        UIManager.Instance.SetPlayerControll(false);
    }

    public void OnMMEvent(LevelUpValue eventType)
    {
        Manager.Instance.levelUpNumb = eventType.levelUpNumb;
    }
}
