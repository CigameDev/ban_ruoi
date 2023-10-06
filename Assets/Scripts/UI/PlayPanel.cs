using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;

public class PlayPanel : MonoBehaviour
{
    [SerializeField] Slider sliderExp;
    [SerializeField] TMP_Text levelText;
    [SerializeField] CardPanel cardPanel;

    private void Start()
    {
        
    }

    private void OnEnable()
    {
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
    }

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
    }

    private void OnWaveEnd(IMessage mes)
    {
        var waveIndex = (int)mes.Data;
        Time.timeScale = 0f;
        levelText.text = $"{waveIndex}";
        cardPanel.Show();
    }
}
