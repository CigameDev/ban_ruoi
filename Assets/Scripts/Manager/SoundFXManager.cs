using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    private AudioSource audioSource;
    private bool isSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        isSound = DataPlayer.GetHasSoundEffect();
        audioSource.enabled = isSound;
    }

}
