using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveCount : ViewBase
{
    [SerializeField] TextMeshProUGUI waveText;

    public void SetWaveText(int waveCurrent, int totalWave)
    {
        waveText.text = $"Wave {waveCurrent}";
    }

   


}
