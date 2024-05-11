using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System;
using I2.Loc;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Random = UnityEngine.Random;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;
#if UNITY_EDITOR
using Sirenix.Utilities;
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.Serialization;
using Sirenix.Utilities.Editor;
#endif

namespace AudioManager
{
    [FeedbackPath("Audio")]
    [System.Serializable]
    public class MMF_AudioBehaviorFeedBack : MMF_Feedback
    {
        [MMFInspectorGroup("Audio_Config", true, 12, true)]
        public List<AudioAction> listAction;

        public AudioAction audioAction;
        public bool stopAction;
        [ShowIf("stopAction")] public AudioAction stopAudioAction;

        protected override void CustomPlayFeedback(Vector3 position, float attenuation = 1)
        {
            if (audioAction.owner == null && SoundManager.Instance!=null)
            {
                audioAction.owner = SoundManager.Instance.gameObject;
            }
            if (!SoundManager.Instance.IsDestroyed())
            {
                if (listAction.Count > 0)
                    audioAction = listAction[Random.Range(0, listAction.Count)];
                switch (audioAction.actionType)
                {
                    case AudioActionType.PlaySoundGroup:
                        SoundManager.Instance.PlaySound(audioAction.groupName, audioAction.singleton,
                            audioAction.owner == null ? Owner.gameObject : audioAction.owner,
                            audioAction.conditionState, audioAction.delay);
                        break;
                    case AudioActionType.Playlist:
                        SoundManager.Instance.PlayMusic(audioAction.groupName, audioAction.singleton,
                            audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner,
                            audioAction.conditionState, audioAction.smoothTime);
                        break;
                    case AudioActionType.StopSoundGroup:
                        SoundManager.Instance.StopSoundGroupName(audioAction.groupName,
                            audioAction.owner == null ? Owner.gameObject : audioAction.owner);
                        break;
                    case AudioActionType.StopPlaylist:
                        SoundManager.Instance.StopMusicGroupName(audioAction.groupName,
                            audioAction.owner == null ? SoundManager.Instance.gameObject : audioAction.owner,
                            audioAction.smoothTime);
                        break;
                    case AudioActionType.StopAllPlaylist:
                        SoundManager.Instance.StopAllMusic(audioAction.smoothTime);
                        break;
                    case AudioActionType.PreloadMusicGroup:
                        SoundManager.Instance.Preload(audioAction.groupName);
                        break;
                    case AudioActionType.ChangeVolumePLaylist:
                        SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName, audioAction.volumeChange,
                            audioAction.duration, audioAction.owner, audioAction.smoothTime, audioAction.delay);
                        break;
                    case AudioActionType.ChangeVolumeSoundGroup:
                        SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,
                            audioAction.volumeChange, audioAction.smoothTime, audioAction.duration, audioAction.delay,
                            audioAction.owner);
                        break;
                }
            }
        }

        protected override void CustomStopFeedback(Vector3 position, float attenuation = 1)
        {
            base.CustomStopFeedback(position, attenuation);
            if (SoundManager.InstanceRaw.IsDestroyed()) return;
            if (audioAction.owner == null && SoundManager.Instance!=null)
            {
                audioAction.owner = SoundManager.Instance.gameObject;
            }
            SoundManager.Instance.StopSoundGroupName(audioAction.groupName,
                audioAction.owner == null ? Owner.gameObject : audioAction.owner);
            if (stopAction)
                if (!SoundManager.Instance.IsDestroyed())
                {
                    switch (stopAudioAction.actionType)
                    {
                        case AudioActionType.PlaySoundGroup:
                            SoundManager.Instance.PlaySound(stopAudioAction.groupName, stopAudioAction.singleton,
                                stopAudioAction.owner == null ? Owner.gameObject : stopAudioAction.owner,
                                stopAudioAction.conditionState);
                            break;
                        case AudioActionType.Playlist:
                            SoundManager.Instance.PlayMusic(stopAudioAction.groupName, stopAudioAction.singleton,
                                stopAudioAction.owner == null
                                    ? SoundManager.Instance.gameObject
                                    : stopAudioAction.owner, stopAudioAction.conditionState,
                                stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopSoundGroup:
                            SoundManager.Instance.StopSoundGroupName(stopAudioAction.groupName,
                                stopAudioAction.owner == null ? Owner.gameObject : stopAudioAction.owner);
                            break;
                        case AudioActionType.StopPlaylist:
                            SoundManager.Instance.StopMusicGroupName(stopAudioAction.groupName,
                                stopAudioAction.owner == null
                                    ? SoundManager.Instance.gameObject
                                    : stopAudioAction.owner, stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.StopAllPlaylist:
                            SoundManager.Instance.StopAllMusic(stopAudioAction.smoothTime);
                            break;
                        case AudioActionType.PreloadMusicGroup:
                            SoundManager.Instance.Preload(stopAudioAction.groupName);
                            break;
                        case AudioActionType.ChangeVolumePLaylist:
                            SoundManager.Instance.ChangeVolumePlayList(audioAction.groupName, audioAction.volumeChange,
                                audioAction.duration, audioAction.owner, audioAction.smoothTime, audioAction.delay);
                            break;
                        case AudioActionType.ChangeVolumeSoundGroup:
                            SoundManager.Instance.ChangeVolumeSoundGroupName(audioAction.groupName,
                                audioAction.volumeChange, audioAction.smoothTime, audioAction.duration,
                                audioAction.delay, audioAction.owner);
                            break;
                    }
                }
        }
    }

    public struct AudioEvent
    {
        public string eventID;
        public GameObject target;

        public AudioEvent(string pEvent, GameObject pTarget = null)
        {
            target = pTarget;
            eventID = pEvent;
        }
    }

    public enum AudioActionType
    {
        PlaySoundGroup,
        Playlist,
        StopSoundGroup,
        StopPlaylist,
        ChangeVolumeSoundGroup,
        ChangeVolumePLaylist,
        StopAllPlaylist,
        PreloadMusicGroup
    }

    public enum EventAudiBehaviorType
    {
        onEnable,

        onDisable,
        onStart,
        onAwake,
        onCustomEvent,
        onEnableFromSecond,
    }
#if UNITY_EDITOR
    // public class MyStructDrawer : OdinValueDrawer<AudioGroupSelector>
    // {
    //     protected override void DrawPropertyLayout(GUIContent label)
    //     {
    //         Rect rect = EditorGUILayout.GetControlRect();
    //
    //         if (label != null)
    //         {
    //             rect = EditorGUI.PrefixLabel(rect, label);
    //         }
    //
    //         AudioGroupSelector value = this.ValueEntry.SmartValue;
    //         bool oldValue = value.isMusic;
    //         value.isMusic = EditorGUI.Toggle(rect.AlignLeft(rect.width * 0.25f).AddX(rect.width * 0.5f + 20), value.isMusic);
    //         var pStringArray = !value.isMusic ? AudioDatabase.Instance.ArrayGroupNameSound : AudioDatabase.Instance.ArrayGroupNameMusics;
    //         int pIndex = pStringArray.findIndex(value);
    //         if (pIndex == -1)
    //         {
    //             pIndex = 0;
    //         }
    //         var oldIndex = pIndex;
    //         pIndex = EditorGUI.Popup(rect.AlignLeft(rect.width * 0.5f), pIndex, pStringArray);
    //         value.groupName = pStringArray[pIndex];
    //
    //
    //         if(value.isMusic != oldValue || oldIndex != pIndex)
    //         {
    //
    //             this.ValueEntry.SmartValue = value;
    //         }
    //         // GUIHelper.PopLabelWidth();
    //
    //     }
    // }
#endif
    [System.Serializable]
    [InlineProperty]
    [HideLabel]
    public class AudioGroupSelector
    {
        public bool isMusic;
        [ValueDropdown("ArrayGroup")] public string groupName;

        public string[] ArrayGroup
        {
            get
            {
                var t = "stop";
                return !isMusic
                    ? AudioDatabase.Instance.ArrayGroupNameSound
                    : AudioDatabase.Instance.ArrayGroupNameMusics;
            }
        }

        [Button]
        private void Test()
        {
        }

        public override bool Equals(object obj)
        {
            return groupName.Equals(obj);
        }

        public override int GetHashCode()
        {
            return groupName.GetHashCode();
        }

        public override string ToString()
        {
            return groupName.ToString();
        }

        public static bool operator !=(AudioGroupSelector obj1, string obj2)
        {
            return obj1.groupName.Equals(obj2);
        }

        public static bool operator ==(AudioGroupSelector obj1, string obj2)
        {
            return obj1.groupName.Equals(obj2);
        }

        public static implicit operator string(AudioGroupSelector obj2)
        {
            return obj2.groupName;
        }

        public static implicit operator AudioGroupSelector(string v)
        {
            return new AudioGroupSelector() { groupName = v };
        }
    }

    [System.Serializable]
    public class AudioAction
    {
        public string conditionState;
        public AudioActionType actionType;

        [Range(-1, 1)] [ShowIf("visibleVolume")]
        public float volumeChange;

        [ShowIf("visibleVolume")] public float duration;
        [MMFInspectorGroup("Info2", true, 16)]
        [ShowIf("visibleGroupname")] public AudioGroupSelector groupName;

        [ShowIf("@actionType == AudioActionType.Playlist  || actionType == AudioActionType.PlaySoundGroup")]
        public bool singleton;
        

        [ShowIf("visibleGroupname", AudioActionType.StopSoundGroup)]
        public GameObject owner;

        [ShowIf("visibleMusic")] public float smoothTime = 0;
        [ShowIf("visibleMusic")] public float delay = 0;
#if UNITY_EDITOR
        private bool visibleVolume()
        {
            return actionType == AudioActionType.ChangeVolumeSoundGroup ||
                   actionType == AudioActionType.ChangeVolumePLaylist ||
                   actionType == AudioActionType.ChangeVolumeSoundGroup;
        }

        private bool visibleGroupname()
        {
            return actionType == AudioActionType.PlaySoundGroup ||
                   actionType == AudioActionType.ChangeVolumeSoundGroup || actionType == AudioActionType.Playlist ||
                   actionType == AudioActionType.StopPlaylist || actionType == AudioActionType.ChangeVolumePLaylist ||
                   actionType == AudioActionType.StopSoundGroup || actionType == AudioActionType.PreloadMusicGroup;
        }

        private bool visibleMusic()
        {
            return actionType == AudioActionType.StopPlaylist || actionType == AudioActionType.Playlist ||
                   actionType == AudioActionType.StopAllPlaylist ||
                   actionType == AudioActionType.ChangeVolumePLaylist ||
                   actionType == AudioActionType.ChangeVolumeSoundGroup || actionType == AudioActionType.PlaySoundGroup;
        }
#endif
    }

    [System.Serializable]
    public class AudioController
    {
        public EventAudiBehaviorType eventType;

        [ShowIf("eventType", EventAudiBehaviorType.onCustomEvent)]
        public string eventID;

        public AudioAction[] action;
    }

    public class AudioBehavior : MonoBehaviour, MMEventListener<AudioEvent>
    {
#if UNITY_EDITOR
        [FoldoutGroup("Create New Group")] [HideLabel]
        public AudioGroupInfo newGroup;

        [FoldoutGroup("Create New Group")]
        [Button("Add Group")]
        public void createNewGroup()
        {
            var pStringArray = AudioDatabase.Instance.ArrayGroupNameSound;
            if (!string.IsNullOrEmpty(newGroup.groupName) && pStringArray.findIndex<string>(newGroup.groupName) == -1)
            {
                System.Array.Resize(ref AudioDatabase.Instance.groups, AudioDatabase.Instance.groups.Length + 1);
                AudioDatabase.Instance.groups[AudioDatabase.Instance.groups.Length - 1] =
                    (AudioGroupInfo)SerializationUtility.CreateCopy(newGroup);
                SerializedObject pSer = new SerializedObject(AudioDatabase.Instance);
                pSer.ApplyModifiedProperties();
                AssetDatabase.Refresh();
            }
        }
#endif
        public AudioController[] controller;
        protected bool registerListenEvent = false;

        protected int countEnable;

        // Start is called before the first frame update
        void Start()
        {
            foreach (var pControl in controller)
            {
                if (pControl.eventType == EventAudiBehaviorType.onStart)
                {
                    excuteActionAudio(pControl.action);
                }
            }
        }

        private void OnEnable()
        {
            if (registerListenEvent)
            {
                MMEventManager.AddListener(this);
            }

            foreach (var pControl in controller)
            {
                if (pControl.eventType == EventAudiBehaviorType.onEnable)
                {
                    excuteActionAudio(pControl.action);
                }
                else if (pControl.eventType == EventAudiBehaviorType.onEnableFromSecond && countEnable > 0)
                {
                    excuteActionAudio(pControl.action);
                }
            }

            countEnable++;
        }

        private void OnDisable()
        {
            if (registerListenEvent)
            {
                MMEventManager.RemoveListener(this);
            }

            foreach (var pControl in controller)
            {
                if (pControl.eventType == EventAudiBehaviorType.onDisable)
                {
                    excuteActionAudio(pControl.action);
                }
            }
        }

        private void Awake()
        {
            foreach (var pControl in controller)
            {
                if (pControl.eventType == EventAudiBehaviorType.onAwake)
                {
                    excuteActionAudio(pControl.action);
                }

                if (pControl.eventType == EventAudiBehaviorType.onCustomEvent)
                {
                    registerListenEvent = true;
                }
            }

            if (registerListenEvent)
            {
                MMEventManager.AddListener(this);
            }
        }

        public void excuteActionAudio(params AudioAction[] pActions)
        {
            if (pActions == null) return;
            if (SoundManager.Instance.IsDestroyed()) return;
            foreach (var pAction in pActions)
            {
                if (!string.IsNullOrEmpty(pAction.conditionState) &&
                    !SoundManager.Instance.checkStateCondition(pAction.conditionState))
                {
                    continue;
                }

                if (!SoundManager.Instance.IsDestroyed())
                {
                    switch (pAction.actionType)
                    {
                        case AudioActionType.PlaySoundGroup:
                            SoundManager.Instance.PlaySound(pAction.groupName, pAction.singleton,
                                pAction.owner == null ? gameObject : pAction.owner, pAction.conditionState,
                                pAction.delay);
                            break;
                        case AudioActionType.Playlist:
                            SoundManager.Instance.PlayMusic(pAction.groupName, pAction.singleton,
                                pAction.owner == null ? SoundManager.Instance.gameObject : pAction.owner,
                                pAction.conditionState, pAction.smoothTime, pAction.delay);
                            break;
                        case AudioActionType.StopSoundGroup:
                            SoundManager.Instance.StopSoundGroupName(pAction.groupName,
                                pAction.owner == null ? gameObject : pAction.owner);
                            break;
                        case AudioActionType.StopPlaylist:
                            SoundManager.Instance.StopMusicGroupName(pAction.groupName,
                                pAction.owner == null ? SoundManager.Instance.gameObject : pAction.owner,
                                pAction.smoothTime, pAction.delay);
                            break;
                        case AudioActionType.StopAllPlaylist:
                            SoundManager.Instance.StopAllMusic(pAction.smoothTime);
                            break;
                        case AudioActionType.PreloadMusicGroup:
                            SoundManager.Instance.Preload(pAction.groupName);
                            break;
                        case AudioActionType.ChangeVolumePLaylist:
                            SoundManager.Instance.ChangeVolumePlayList(pAction.groupName, pAction.volumeChange,
                                pAction.duration, pAction.owner, pAction.smoothTime, pAction.delay);
                            break;
                        case AudioActionType.ChangeVolumeSoundGroup:
                            SoundManager.Instance.ChangeVolumeSoundGroupName(pAction.groupName, pAction.volumeChange,
                                pAction.smoothTime, pAction.duration, pAction.delay, pAction.owner);
                            break;
                    }
                }
            }
        }


        public void OnMMEvent(AudioEvent eventType)
        {
            if (eventType.target == null || eventType.target == gameObject)
            {
                foreach (var pControler in controller)
                {
                    if (pControler.eventType == EventAudiBehaviorType.onCustomEvent &&
                        pControler.eventID == eventType.eventID)
                    {
                        excuteActionAudio(pControler.action);
                    }
                }
            }
        }
    }
}