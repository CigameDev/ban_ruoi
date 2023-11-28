using com.ootii.Messages;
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
        isMusic = DataPlayer.GetHasMusic();
    }
    private void Start()
    {
        audioSource.enabled = isMusic;

        MessageDispatcher.AddListener(EventsMessages.CHANGE_BG_MUSIC, OnChangeMusic);
    }

    private void OnChangeMusic(IMessage rMessage)
    {
        isMusic = !isMusic;
        audioSource.enabled=isMusic;
        
    }

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_BG_MUSIC, OnChangeMusic);
    }
}
