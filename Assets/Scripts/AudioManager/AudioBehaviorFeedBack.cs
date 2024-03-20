using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace AudioManager
{
    [FeedbackPath("Archer/Audio")]
    [System.Serializable]
    public class AudioBehaviorFeedBack : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)]
        public AudioAction audioAction;
        public bool stopAction;
        [ShowIf("stopAction")]
        public AudioAction stopAudioAction;
        protected override void CustomPlayFeedback(Vector3 position, float attenuation = 1)
        {
            if (!SoundManager.Instance.IsDestroyed())
            {
                switch (audioAction.actionType)
                {
                    case AudioActionType.PlaySoundGroup:
                        SoundManager.Instance.PlaySound(audioAction.groupName,audioAction.singleton, audioAction.owner == null ? Owner.gameObject : audioAction.owner, audioAction.conditionState,audioAction.delay);
                        break;
                    case AudioActionType.Playlist:
                        SoundManager.Instance.PlayMusic(audioAction.groupName, audioAction.singleton, audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner, audioAction.conditionState, audioAction.smoothTime);
                        break;
                    case AudioActionType.StopSoundGroup:
                        SoundManager.Instance.StopSoundGroupName(audioAction.groupName, audioAction.owner == null ? Owner.gameObject : audioAction.owner);
                        break;
                    case AudioActionType.StopPlaylist:
                        SoundManager.Instance.StopMusicGroupName(audioAction.groupName, audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner, audioAction.smoothTime);
                        break;
                    case AudioActionType.StopAllPlaylist:
                        SoundManager.Instance.StopAllMusic(audioAction.smoothTime);
                        break;
                    case AudioActionType.PreloadMusicGroup:
                        SoundManager.Instance.Preload(audioAction.groupName);
                        break;
                    case AudioActionType.ChangeVolumePLaylist:
                        SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName,audioAction.volumeChange,audioAction.duration,audioAction.owner,audioAction.smoothTime,audioAction.delay);
                        break;
                    case AudioActionType.ChangeVolumeSoundGroup:
                        SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,audioAction.volumeChange,audioAction.smoothTime,audioAction.duration,audioAction.delay,audioAction.owner);
                        break;
                }
            }
        }

        protected override void CustomStopFeedback(Vector3 position, float attenuation = 1)
        {
            base.CustomStopFeedback(position, attenuation);
            if (SoundManager.InstanceRaw.IsDestroyed()) return;
            SoundManager.Instance.StopSoundGroupName(audioAction.groupName, audioAction.owner == null ? Owner.gameObject : audioAction.owner);
            if(stopAction)
                if (!SoundManager.Instance.IsDestroyed())
                {
                    switch (stopAudioAction.actionType)
                    {
                        case AudioActionType.PlaySoundGroup:
                            SoundManager.Instance.PlaySound(stopAudioAction.groupName,stopAudioAction.singleton, stopAudioAction.owner == null ? Owner.gameObject : stopAudioAction.owner, stopAudioAction.conditionState);
                            break;
                        case AudioActionType.Playlist:
                            SoundManager.Instance.PlayMusic(stopAudioAction.groupName, stopAudioAction.singleton, stopAudioAction.owner == null ? SoundManager.Instance.gameObject : stopAudioAction.owner, stopAudioAction.conditionState, stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopSoundGroup:
                            SoundManager.Instance.StopSoundGroupName(stopAudioAction.groupName, stopAudioAction.owner == null ? Owner.gameObject : stopAudioAction.owner);
                            break;
                        case AudioActionType.StopPlaylist:
                            SoundManager.Instance.StopMusicGroupName(stopAudioAction.groupName, stopAudioAction.owner == null ? SoundManager.Instance.gameObject : stopAudioAction.owner, stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopAllPlaylist:
                            SoundManager.Instance.StopAllMusic(stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.PreloadMusicGroup:
                            SoundManager.Instance.Preload(stopAudioAction.groupName);
                            break;
                        case AudioActionType.ChangeVolumePLaylist:
                            SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName,audioAction.volumeChange,audioAction.duration,audioAction.owner,audioAction.smoothTime,audioAction.delay);
                            break;
                        case AudioActionType.ChangeVolumeSoundGroup:
                            SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,audioAction.volumeChange,audioAction.smoothTime,audioAction.duration,audioAction.delay,audioAction.owner);
                            break;
                    }
                }
        }


    }

    
    [FeedbackPath("Archer/Audio")]
    [System.Serializable]
    public class AudioBehaviorFeedBackFB : MMFeedback
    {
        [MMFInspectorGroup("Info", true, 16)]
        public AudioAction audioAction;
        public bool stopAction;
        [ShowIf("stopAction")]
        public AudioAction stopAudioAction;
        protected override void CustomPlayFeedback(Vector3 position, float attenuation = 1)
        {
            if (!SoundManager.Instance.IsDestroyed())
            {
                switch (audioAction.actionType)
                {
                    case AudioActionType.PlaySoundGroup:
                        SoundManager.Instance.PlaySound(audioAction.groupName,audioAction.singleton, audioAction.owner == null ? gameObject : audioAction.owner, audioAction.conditionState,audioAction.delay);
                        break;
                    case AudioActionType.Playlist:
                        SoundManager.Instance.PlayMusic(audioAction.groupName, audioAction.singleton, audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner, audioAction.conditionState, audioAction.smoothTime);
                        break;
                    case AudioActionType.StopSoundGroup:
                        SoundManager.Instance.StopSoundGroupName(audioAction.groupName, audioAction.owner == null ? gameObject : audioAction.owner);
                        break;
                    case AudioActionType.StopPlaylist:
                        SoundManager.Instance.StopMusicGroupName(audioAction.groupName, audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner, audioAction.smoothTime);
                        break;
                    case AudioActionType.StopAllPlaylist:
                        SoundManager.Instance.StopAllMusic(audioAction.smoothTime);
                        break;
                    case AudioActionType.PreloadMusicGroup:
                        SoundManager.Instance.Preload(audioAction.groupName);
                        break;
                    case AudioActionType.ChangeVolumePLaylist:
                        SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName,audioAction.volumeChange,audioAction.duration,audioAction.owner,audioAction.smoothTime,audioAction.delay);
                        break;
                    case AudioActionType.ChangeVolumeSoundGroup:
                        SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,audioAction.volumeChange,audioAction.smoothTime,audioAction.duration,audioAction.delay,audioAction.owner);
                        break;
                }
            }
        }

        protected override void CustomStopFeedback(Vector3 position, float attenuation = 1)
        {
            base.CustomStopFeedback(position, attenuation);
            if (SoundManager.InstanceRaw.IsDestroyed()) return;
            SoundManager.Instance.StopSoundGroupName(audioAction.groupName, audioAction.owner == null ? gameObject : audioAction.owner);
            if(stopAction)
                if (!SoundManager.Instance.IsDestroyed())
                {
                    switch (stopAudioAction.actionType)
                    {
                        case AudioActionType.PlaySoundGroup:
                            SoundManager.Instance.PlaySound(stopAudioAction.groupName,stopAudioAction.singleton, stopAudioAction.owner == null ? gameObject : stopAudioAction.owner, stopAudioAction.conditionState);
                            break;
                        case AudioActionType.Playlist:
                            SoundManager.Instance.PlayMusic(stopAudioAction.groupName, stopAudioAction.singleton, stopAudioAction.owner == null ? SoundManager.Instance.gameObject : stopAudioAction.owner, stopAudioAction.conditionState, stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopSoundGroup:
                            SoundManager.Instance.StopSoundGroupName(stopAudioAction.groupName, stopAudioAction.owner == null ? gameObject : stopAudioAction.owner);
                            break;
                        case AudioActionType.StopPlaylist:
                            SoundManager.Instance.StopMusicGroupName(stopAudioAction.groupName, stopAudioAction.owner == null ? SoundManager.Instance.gameObject : stopAudioAction.owner, stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopAllPlaylist:
                            SoundManager.Instance.StopAllMusic(stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.PreloadMusicGroup:
                            SoundManager.Instance.Preload(stopAudioAction.groupName);
                            break;
                        case AudioActionType.ChangeVolumePLaylist:
                            SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName,audioAction.volumeChange,audioAction.duration,audioAction.owner,audioAction.smoothTime,audioAction.delay);
                            break;
                        case AudioActionType.ChangeVolumeSoundGroup:
                            SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,audioAction.volumeChange,audioAction.smoothTime,audioAction.duration,audioAction.delay,audioAction.owner);
                            break;
                    }
                }
        }


    }
}
