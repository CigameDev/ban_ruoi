using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LosePanel : PopupBase
{
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    
    [SerializeField] PlayerDataVariable playerDataVariable;
 
    private void OnEnable()
    {
        playerDataVariable.ClearSaveGame();
        SetLevelText();
        SetWavetext();
        SetChapterText();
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
        levelText.text = string.Empty + value;
        fillImageLevel.fillAmount = value * 1.0f / GameConst.ALL_LEVEL;
    }    

    private void SetWavetext()
    {
        waveText.text = "Wave\n" + GameManager.Instance.countWavePass;
    }    

    private void SetChapterText()
    {
        chapterText.text = "CHAPTER " + DataPlayer.alldata.mapCurrent;
    }    

}
