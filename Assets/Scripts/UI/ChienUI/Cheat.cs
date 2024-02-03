using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cheat : MonoBehaviour
{
    [SerializeField] Button x1, x2, x3, hit, notHit, offCheat,nextWave;
    [SerializeField] ImmortalManager immortalPlayer;

    private void Start()
    {
        x1.onClick.AddListener(OnClickX1);
        x2.onClick.AddListener(OnClickX2);
        x3.onClick.AddListener(OnClickX3);
        hit.onClick.AddListener(OnClickHit);
        notHit.onClick.AddListener(OnClickNotHit);
        offCheat.onClick.AddListener(OnClickOffCheat);
        nextWave.onClick.AddListener(OnClickNextWave);
    }

    private void OnClickNextWave()
    {
        //Code here
        this.gameObject.SetActive(false);
    }

    private void OnClickOffCheat()
    {
        this.gameObject.SetActive(false);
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
