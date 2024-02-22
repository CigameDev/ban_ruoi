using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LosePanel : ViewBase
{
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    
    [SerializeField] PlayerDataVariable playerDataVariable;

    private bool initialized = false;
    private void OnEnable()
    {
        if(!initialized)
        {
            initialized = true;
            return;
        }    
        playerDataVariable.ClearSaveGame();
        SetLevelText();
        SetWavetext();
        SetChapterText();
        UIManager.Instance.SetPlayerControll(false);

    }
    private void Start()
    {
        continueButton.onClick.AddListener(ClickContinueButton);
    }
    private void OnDestroy()
    {
        continueButton.onClick.RemoveListener(ClickContinueButton);
    }
    private void ClickContinueButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameConst.HOMESCENE);
    }

    private void SetLevelText()
    {
        int value = UIManager.Instance.genEnemy_Left.level + 1;
        levelText.text = $"{value}";
        fillImageLevel.fillAmount = value * 1.0f / GameConst.ALL_LEVEL;
    }    

    private void SetWavetext()
    {
        waveText.text = $"Wave\n{Manager.Instance.saveData.waveId}";
    }    

    private void SetChapterText()
    {
        chapterText.text = $"CHAPTER {DataPlayer.alldata.mapCurrent}";
    }

    public override void OnStartShow()
    {
        base.OnStartShow();
        //playerDataVariable.ClearSaveGame();

        //SetLevelText();
        //SetWavetext();
        //SetChapterText();
    }
}
