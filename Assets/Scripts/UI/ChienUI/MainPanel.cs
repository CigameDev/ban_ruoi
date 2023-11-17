using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
    [SerializeField] private Button classicButton;

    private void Start()
    {
        classicButton.onClick.AddListener(ClickClassicButton);
    }

    private void ClickClassicButton()
    {
        DataPlayer.SetMoveMode(0);
        UIManager.Instance.OnStartGame();
    }    
}
