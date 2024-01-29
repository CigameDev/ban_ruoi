using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cheat : MonoBehaviour
{
    [SerializeField] Button x1, x3, x5, hit, notHit, offCheat;
    [SerializeField] ImmortalManager immortalPlayer;

    private void Start()
    {
        x1.onClick.AddListener(OnClickX1);
        x3.onClick.AddListener(OnClickX3);
        x5.onClick.AddListener(OnClickX5);
        hit.onClick.AddListener(OnClickHit);
        notHit.onClick.AddListener(OnClickNotHit);
        offCheat.onClick.AddListener(OnClickOffCheat);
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

    private void OnClickX5()
    {
        Time.timeScale = 5f;
    }

    private void OnClickX3()
    {
        Time.timeScale = 3f;
    }

    private void OnClickX1()
    {
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        x1.onClick.RemoveListener(OnClickX1);
        x3.onClick.RemoveListener(OnClickX3);
        x5.onClick.RemoveListener(OnClickX5);
        hit.onClick.RemoveListener(OnClickHit);
        notHit.onClick.RemoveListener(OnClickNotHit);
        notHit.onClick.RemoveListener(OnClickOffCheat);
    }
}
