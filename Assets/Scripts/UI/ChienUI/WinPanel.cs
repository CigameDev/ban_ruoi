using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : MonoBehaviour
{
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] PlayerDataVariable playerDataVariable;

    private void Start()
    {
        playerDataVariable.ClearSaveGame();
        continueButton.onClick.AddListener(ClickContinueButton);
    }
    private void OnDestroy()
    {
        continueButton.onClick.RemoveListener(ClickContinueButton);

    }
    private void ClickContinueButton()
    {
        SceneManager.LoadScene("HomeScene");
    }
}
