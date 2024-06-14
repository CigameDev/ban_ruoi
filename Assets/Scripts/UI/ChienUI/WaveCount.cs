using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveCount : UIElement
{
    [SerializeField] TextMeshProUGUI waveText;

    private void OnEnable()
    {
        Invoke(nameof(close), 2f);
    }
    public void SetWaveText(int waveCurrent, int totalWave)
    {
        waveText.text = $"Wave {waveCurrent}";
    }
}
