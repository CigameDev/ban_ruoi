using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveCount : PopupBase
{
    [SerializeField] TextMeshProUGUI waveText;

    private void OnEnable()
    {
        Invoke(nameof(Close), 2f);
    }

    public void SetWaveText(int waveCurrent, int totalWave)
    {
        //waveText.text = "Wave " + waveCurrent + "/" +totalWave;
        waveText.text = "Wave " + waveCurrent;
    }    


}
