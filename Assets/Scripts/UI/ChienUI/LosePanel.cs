using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LosePanel : MonoBehaviour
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
        SceneManager.LoadScene("HomeScene");
    }

    private void SetLevelText()
    {
        levelText.text = string.Empty + (UIManager.Instance.genEnemy_Left.level + 1);
    }    
}
