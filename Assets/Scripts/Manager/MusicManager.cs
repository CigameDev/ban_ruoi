using com.ootii.Messages;
using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource audioSource;
    private bool isMusic;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        isMusic = DataManager.Instance.settting.hasMusic;
    }
    private void Start()
    {
        audioSource.enabled = isMusic;

        MessageDispatcher.AddListener(EventsMessages.ON_OFF_MUSIC, OnChangeMusic);
    }

    private void OnChangeMusic(IMessage rMessage)
    {
        isMusic = !isMusic;
        audioSource.enabled=isMusic;

    }

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_OFF_MUSIC, OnChangeMusic);
    }
}
