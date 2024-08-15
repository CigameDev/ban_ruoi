using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cheat : MonoBehaviour
{
    private float maxDistanceTimeTap = 0.3f;
    private float lastTapTime;
    private int tapCount;
    private int tapTotal = 4;

    [SerializeField] Button x1, x2, x3, hit, notHit, offCheat, nextWave;
    [SerializeField] ImmortalManager immortalPlayer;
    [SerializeField] GameObject visual;
    [SerializeField] TMP_Text txtABTestName;

    private void Start()
    {
        x1.onClick.AddListener(OnClickX1);
        x2.onClick.AddListener(OnClickX2);
        x3.onClick.AddListener(OnClickX3);
        hit.onClick.AddListener(OnClickHit);
        notHit.onClick.AddListener(OnClickNotHit);
        offCheat.onClick.AddListener(OnClickOffCheat);
        nextWave.onClick.AddListener(OnClickNextWave);
        txtABTestName.text = GameDatabase.Instance.ABTestEnabled ? "Ver A" : "Ver B";
    }
    private void Update()
    {
#if ENABLE_CHEAT
        if (Input.GetMouseButtonDown(0))
        {
            if (Time.realtimeSinceStartup - lastTapTime < maxDistanceTimeTap)
            {
                tapCount++;
            }
            else
            {
                tapCount = 1;
            }

            lastTapTime = Time.realtimeSinceStartup;

            if (tapCount == tapTotal)
            {
                visual.SetActive(true);
                tapCount = 0;
            }
        }
#endif
    }
    private void OnClickNextWave()
    {
        //Code here
    }

    private void OnClickOffCheat()
    {
        visual.SetActive(false);
    }

    private void OnClickNotHit()
    {
        immortalPlayer.SetImmortal(true);
    }

    private void OnClickHit()
    {
        immortalPlayer.SetImmortal(false);
    }

    private void OnClickX3()
    {
        Time.timeScale = 3f;
    }

    private void OnClickX2()
    {
        Time.timeScale = 2f;
    }

    private void OnClickX1()
    {
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        x1.onClick.RemoveListener(OnClickX1);
        x2.onClick.RemoveListener(OnClickX2);
        x3.onClick.RemoveListener(OnClickX3);
        hit.onClick.RemoveListener(OnClickHit);
        notHit.onClick.RemoveListener(OnClickNotHit);
        notHit.onClick.RemoveListener(OnClickOffCheat);
        nextWave.onClick.RemoveListener(OnClickNextWave);

    }
}
