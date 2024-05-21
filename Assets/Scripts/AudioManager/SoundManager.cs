using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;
using EazyEngine.Core;
// using MoreMountains.NiceVibrations;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;
using Sequence = DG.Tweening.Sequence;

namespace AudioManager
{
    public enum TypeNotifySfx
    {
        TurnSound,
        TurnMusic,
        PlaySound,
        PlayMusic,
        TurnVibration
    }

    public struct SfxNotifi
    {
        public object value;
        public TypeNotifySfx type;

        public SfxNotifi(TypeNotifySfx pType, object pValue)
        {
            value = pValue;
            type = pType;
        }
    }

    public class SoundCallerInfo
    {
        public GameObject owner;
        public List<SoundInfoFromCaller> dictAudios = new List<SoundInfoFromCaller>();
    }


    public class SoundInfoFromCaller
    {
        public string groupName;
        public string conditionstate;
        public List<AudioSource> audios = new List<AudioSource>();
    }

    public class LoadNewSceneEvent
    {
    }


    public class SoundManager : PersistentSingleton<SoundManager>, MMEventListener<LoadNewSceneEvent>
    {
        [Header("Music")] public bool musicOn = true;

        /// the music volume
        [Range(0, 1)] public float MusicVolume = 0.3f;

        [Header("Sound Effects")] public bool sfxOn = true;

        /// the sound fx volume
        [Range(0, 1)] public float SfxVolume = 1f;

        public BoolVariable sfx, music, vibrate;


        public AudioSource _backgroundMusic;

        public AudioDatabase database;

        public static List<AudioSource> PoolInGameAudios = new List<AudioSource>();

        protected GameObject parrentSound;

        //  public List<AudioClip> ingnoreClips = new List<AudioClip>();
        public List<string> states = new List<string>();
        [ShowInInspector] public List<SoundCallerInfo> callers = new List<SoundCallerInfo>();
        [ShowInInspector] public List<SoundCallerInfo> musicCallers = new List<SoundCallerInfo>();
        public AudioSource[] preloadSource;


        public static new SoundManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SoundManager>();
                }

                return _instance;
            }
        }

        private void OnEnable()
        {
            sfx.Value = sfxOn;
            music.Value = musicOn;
            vibrate.Value = vibaration;
            sfx.AddListener(OnChangeSoundSetting);
            music.AddListener(OnChangeMusicSetting);
            vibrate.AddListener(OnChangeVibrationSetting);
            MMEventManager.AddListener(this);
            _dictLastTimePlay.Clear();
        }

        private void OnDisable()
        {
            sfx.RemoveListener(OnChangeSoundSetting);
            music.RemoveListener(OnChangeMusicSetting);
            vibrate.RemoveListener(OnChangeVibrationSetting);
            MMEventManager.RemoveListener(this);
        }

        public void MuteAll()
        {
            AudioListener.volume = 0;
        }

        public void UnMuteAll()
        {
            AudioListener.volume = 1;
            StartCoroutine(ResumeVolume());
        }

        IEnumerator ResumeVolume()
        {
            yield return new WaitForEndOfFrame();
            AudioListener.volume = 1;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            //AudioListener.volume = hasFocus ? 1 : 0;
        }

        void OnChangeSoundSetting()
        {
            SfxOn = sfx.Value;
        }

        void OnChangeMusicSetting()
        {
            MusicOn = music.Value;
        }

        void OnChangeVibrationSetting()
        {
            Vibration = vibrate.Value;
        }

        public bool checkStateCondition(string pState)
        {
            return states.Contains(pState);
        }

        public virtual void PlayMusic(string pGroupName, bool singleton = false, GameObject pOwner = null,
            string conditionstate = "", float pSmoothTime = 0, float delay = 0)
        {
            var pDatabase = AudioDatabase.Instance;
            foreach (var pGroup in pDatabase.musics)
            {
                if (pGroup.groupName == pGroupName)
                {
                    PlayMusic(pGroup, singleton, pOwner, conditionstate, pSmoothTime, delay);
                }
            }
        }

        public virtual AudioSource PlayBackgroundMusic(AudioClip Music, bool singleton, float pFactorVolume,
            float pSmoothTime = 0, float delay = 0)
        {
            GameObject pExist = null;
            GameObject pExistActive = null;
            for (int i = 0; i < transform.childCount; ++i)
            {
                if (transform.GetChild(i).name == Music.name && !transform.GetChild(i).gameObject.activeSelf)
                {
                    pExist = transform.GetChild(i).gameObject;
                }

                if (transform.GetChild(i).name == Music.name && transform.GetChild(i).gameObject.activeSelf)
                {
                    pExistActive = transform.GetChild(i).gameObject;
                }
            }

            if (pExistActive && singleton)
            {
                var sourceExist = pExistActive.GetComponent<AudioSource>();
                if (sourceExist)
                {
                    if (pSmoothTime == 0)
                    {
                        sourceExist.volume = MusicVolume * pFactorVolume;
                    }
                    else
                    {
                        sourceExist.volume = 0;
                        DOTween.To(() => sourceExist.volume, x => sourceExist.volume = x, SfxVolume * pFactorVolume,
                            pSmoothTime).SetDelay(delay).SetUpdate(true);
                    }
                }

                return null;
            }

            // we create a temporary game object to host our audio source
            GameObject temporaryAudioHost = pExist ? pExist.gameObject : new GameObject(Music.name);
            temporaryAudioHost.transform.parent = transform;
            var audioSource = temporaryAudioHost.GetComponent<AudioSource>();
            if (!audioSource)
            {
                audioSource = temporaryAudioHost.AddComponent<AudioSource>();
            }

            // we add an audio source to that host
            // audioSource = temporaryAudioHost.AddComponent<AudioSource>() as AudioSource;
            // we set that audio source clip to the one in paramaters
            audioSource.clip = Music;
            audioSource.gameObject.SetActive(true);
            // we set the audio source volume to the one in parameters
            if (pSmoothTime == 0)
            {
                audioSource.volume = MusicVolume * pFactorVolume;
            }
            else
            {
                audioSource.volume = 0;
                DOTween.To(() => audioSource.volume, x => audioSource.volume = x, MusicVolume * pFactorVolume,
                    pSmoothTime).SetDelay(delay).SetUpdate(true);
            }

            // we set our loop setting
            audioSource.loop = true;
            // we start playing the sound
            if (MusicOn)
            {
                audioSource.Play();
            }
            else
            {
                audioSource.Play();
                audioSource.Pause();
            }

            return audioSource;
        }

        public virtual void PlayMusic(MusicGroupInfo pInfo, bool singleton = false, GameObject pOwner = null,
            string conditionstate = "", float pSmoothTime = 0, float delay = 0)
        {
            if (!string.IsNullOrEmpty(conditionstate) && !states.Contains(conditionstate)) return;
            var pExistCaller = musicCallers.Find(x => x.owner == pOwner);
            SoundInfoFromCaller pSoundInfo = null;
            if (pExistCaller == null)
            {
                musicCallers.Add(pExistCaller = new SoundCallerInfo()
                {
                    owner = pOwner
                });
            }

            if ((pSoundInfo = pExistCaller.dictAudios.Find(x =>
                    (x.groupName == pInfo.groupName && x.conditionstate == conditionstate))) != null)
            {
                if (singleton)
                {
                    StopMusicGroupName(pInfo.groupName, pOwner, 0, 0);
                    PlayMusic(pInfo, singleton, pOwner, conditionstate, pSmoothTime, delay);
                    return;
                }
            }

            float pFactor = pInfo.volume;
            int pTotalWeight = 0;
            for (int i = 0; i < pInfo.clips.Length; ++i)
            {
                var pClipInfo1 = pInfo.clips[i];
                pTotalWeight += pClipInfo1.weight;
            }

            int prandom = Random.Range(0, pTotalWeight);
            MusicElementInfos pClipInfo = null;
            if (preloadCache.ContainsKey(pInfo.groupName))
            {
                pClipInfo = pInfo.clips[preloadCache[pInfo.groupName]];
                preloadCache.Remove(pInfo.groupName);
            }

            pTotalWeight = 0;
            if (pClipInfo == null)
            {
                for (int i = 0; i < pInfo.clips.Length; ++i)
                {
                    pTotalWeight += pInfo.clips[i].weight;
                    if (prandom < pTotalWeight)
                    {
                        pClipInfo = pInfo.clips[i];
                        break;
                    }
                }
            }

            for (int j = 0; j < pClipInfo.elements.Length; ++j)
            {
                var pElementInfo = pClipInfo.elements[j];
                System.Action pAction = delegate
                {
                    var sources = PlayBackgroundMusic(pElementInfo.Clip, singleton, pFactor * pElementInfo.volume,
                        pSmoothTime, delay);
                    if (pOwner && sources != null)
                    {
                        if ((pSoundInfo = pExistCaller.dictAudios.Find(x =>
                                (x.groupName == pInfo.groupName && x.conditionstate == conditionstate))) == null)
                        {
                            pSoundInfo = new SoundInfoFromCaller()
                            {
                                audios = new List<AudioSource>(),
                                groupName = pInfo.groupName,
                                conditionstate = conditionstate
                            };
                            pExistCaller.dictAudios.Add(pSoundInfo);
                        }

                        pSoundInfo.audios.Add(sources);
                    }
                };

                //  else
                {
                    if (pElementInfo.delay == 0)
                    {
                        pAction();
                    }
                    else
                    {
                        StartCoroutine(delayAction(pElementInfo.delay, pAction));
                    }
                }
            }
        }

        public void StopMusicGroupName(string pGroupName, GameObject pOwner, float pTimeSmooth = 0, float delay = 0)
        {
            if (pOwner == null)
            {
                pOwner = SoundManager.Instance.gameObject;
            }

            var pFind = musicCallers.Find(x => x.owner == pOwner);
            if (pFind != null)
            {
                SoundInfoFromCaller pInfoSound = null;
                if ((pInfoSound = pFind.dictAudios.Find(x => x.groupName == pGroupName)) != null)
                {
                    foreach (var pAudio in pInfoSound.audios)
                    {
                        if (pAudio.IsDestroyed()) continue;
                        if (pTimeSmooth == 0)
                        {
                            if (delay > 0)
                            {
                                Sequence seq = DOTween.Sequence();
                                seq.SetUpdate(true);
                                seq.AppendInterval(delay);
                                seq.AppendCallback(delegate { pAudio.gameObject.SetActive(false); });
                                seq.Play();
                            }
                            else
                            {
                                pAudio.gameObject.SetActive(false);
                            }
                        }
                        else
                        {
                            Sequence seq = DOTween.Sequence();
                            seq.SetUpdate(true);
                            seq.AppendInterval(delay);
                            seq.Append(DOTween.To(() => pAudio.volume, x => pAudio.volume = x, 0, pTimeSmooth)
                                .SetUpdate(true));
                            seq.AppendCallback(delegate { pAudio.gameObject.SetActive(false); });
                            seq.Play();
                        }
                    }

                    pFind.dictAudios.Remove(pInfoSound);
                }
            }
        }

        public void ChangeVolumePlayList(string groupName, float volume, float duration, GameObject pOwner = null,
            float pTimeSmooth = 0, float delay = 0)
        {
            volume *= MusicVolume;
            if (pOwner == null)
            {
                pOwner = SoundManager.Instance.gameObject;
            }

            var pFind = musicCallers.Find(x => x.owner == pOwner);
            if (pFind != null)
            {
                SoundInfoFromCaller pInfoSound = null;
                if ((pInfoSound = pFind.dictAudios.Find(x => x.groupName == groupName)) != null)
                {
                    foreach (var pAudio in pInfoSound.audios)
                    {
                        if (pAudio.IsDestroyed()) continue;
                        var cacheVolume = pAudio.volume;
                        if (pTimeSmooth == 0)
                        {
                            Sequence seq = DOTween.Sequence();
                            seq.AppendInterval(delay);
                            seq.AppendCallback(delegate { pAudio.volume = volume; });
                            if (duration > 0)
                            {
                                seq.AppendInterval(duration);
                                seq.AppendCallback(delegate { pAudio.volume = cacheVolume; });
                            }

                            seq.SetUpdate(true);
                            seq.Play();
                        }
                        else
                        {
                            Sequence seq = DOTween.Sequence();
                            seq.SetUpdate(true);
                            seq.AppendInterval(delay);
                            seq.Append(DOTween.To(() => pAudio.volume, x => pAudio.volume = x, volume, pTimeSmooth)
                                .SetUpdate(true));

                            seq.AppendCallback(delegate { pAudio.volume = volume; });
                            if (duration > 0)
                            {
                                seq.AppendInterval(duration);
                                seq.AppendCallback(delegate { pAudio.volume = cacheVolume; });
                            }

                            seq.Play();
                        }
                    }

                    //   pFind.dictAudios.Remove(pInfoSound);
                }
            }
        }

        public void StopAllMusic(float pTimeSmooth = 0, float delay = 0)
        {
            foreach (var pFind in musicCallers)
            {
                for (int i = pFind.dictAudios.Count - 1; i >= 0; --i)
                {
                    var pInfoSound = pFind.dictAudios[i];
                    foreach (var pAudio in pInfoSound.audios)
                    {
                        if (pAudio.IsDestroyed()) continue;
                        if (pTimeSmooth == 0)
                        {
                            Sequence seq = DOTween.Sequence();
                            seq.AppendInterval(delay);
                            seq.AppendCallback(delegate { pAudio.gameObject.SetActive(false); });
                            seq.Play();
                        }
                        else
                        {
                            Sequence seq = DOTween.Sequence();
                            seq.Append(DOTween.To(() => pAudio.volume, x => pAudio.volume = x, 0, pTimeSmooth));
                            seq.AppendCallback(delegate { pAudio.gameObject.SetActive(false); });
                            seq.Play();
                        }
                    }

                    pFind.dictAudios.RemoveAt(i);
                }
            }
        }

        public static void FastPlaySound(string pGroupName, bool singleton = false, GameObject pOwner = null,
            string conditionstate = "")
        {
            if (SoundManager.InstanceRaw)
            {
                SoundManager.Instance.PlaySound(pGroupName, singleton, pOwner, conditionstate);
            }
        }

        public static void FastPlayMusic(string pGroupName, bool singleton = false, GameObject pOwner = null,
            string conditionstate = "")
        {
            if (SoundManager.InstanceRaw)
            {
                SoundManager.Instance.PlayMusic(pGroupName, singleton, pOwner, conditionstate);
            }
        }

        public void PlaySound(string pGroupName, bool singleton = false, GameObject pOwner = null,
            string conditionstate = "", float delay = 0)
        {
            // Debug.Log($"<color=green>Play Sound {pGroupName}</color>");
            var pDatabase = AudioDatabase.Instance;
            foreach (var pGroup in pDatabase.groups)
            {
                if (pGroup.groupName == pGroupName)
                {
                    playGroupSound(pGroup, singleton, pOwner, conditionstate, delay);
                }
            }
        }

        Dictionary<string, int> preloadCache = new Dictionary<string, int>();

        public void Preload(string pGroupName)
        {
            var pDatabase = AudioDatabase.Instance;
            foreach (var pGroup in pDatabase.musics)
            {
                if (pGroup.groupName == pGroupName)
                {
                    int pTotalWeight = 0;
                    for (int i = 0; i < pGroup.clips.Length; ++i)
                    {
                        var pClipInfo = pGroup.clips[i];
                        pTotalWeight += pClipInfo.weight;
                    }

                    int prandom = Random.Range(0, pTotalWeight);
                    pTotalWeight = 0;
                    for (int i = 0; i < pGroup.clips.Length; ++i)
                    {
                        pTotalWeight += pGroup.clips[i].weight;
                        var pClipInfo = pGroup.clips[i];
                        if (prandom < pTotalWeight)
                        {
                            if (preloadCache.ContainsKey(pGroupName))
                            {
                                preloadCache[pGroupName] = prandom;
                            }
                            else
                            {
                                preloadCache.Add(pGroupName, prandom);
                            }

                            foreach (var pElement in pClipInfo.elements)
                            {
                                if (pElement.Clip.loadState != AudioDataLoadState.Loaded)
                                {
                                    pElement.Clip.LoadAudioData();
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PlaySound(string pGroupName, bool singleton, Vector3 location, GameObject pOwner = null,
            string conditionstate = "", float delay = 0)
        {
            PlaySound(pGroupName, singleton, pOwner, conditionstate, delay);
        }

        public void StopSoundGroupName(string pGroupName, GameObject pOwner)
        {
            // Debug.Log($"Sound Stop Call 1 {pGroupName} ");
            if (!DecreaseCountAndCheckStop(pGroupName))
            {
                return;
            }

            // Debug.Log($"Sound Stop Call 2 {pGroupName} ");
            var pFinds = callers.FindAll(x => x.owner == pOwner);


            if (pFinds != null)
            {
                foreach (var pFind in pFinds)
                {
                    var pInfoSounds = pFind.dictAudios.FindAll(x => x.groupName == pGroupName);

                    if (pInfoSounds != null)
                    {
                        foreach (var pInfoSound in pInfoSounds)
                        {
                            foreach (var pAudio in pInfoSound.audios)
                            {
                                if (pAudio.IsDestroyed()) continue;
                                pAudio.gameObject.SetActive(false);
                            }

                            pFind.dictAudios.Remove(pInfoSound);
                        }
                    }
                }
            }
        }

        public void ChangeVolumeSoundGroupName(string pGroupName, float volume, float pTimeSmooth, float duration,
            float delay, GameObject pOwner)
        {
            var pFinds = callers.FindAll(x => x.owner == pOwner);

            if (pFinds != null)
            {
                foreach (var pFind in pFinds)
                {
                    var pInfoSounds = pFind.dictAudios.FindAll(x => x.groupName == pGroupName);

                    if (pInfoSounds != null)
                    {
                        foreach (var pInfoSound in pInfoSounds)
                        {
                            foreach (var pAudio in pInfoSound.audios)
                            {
                                if (pAudio.IsDestroyed()) continue;
                                var cacheVolume = pAudio.volume;
                                if (pTimeSmooth == 0)
                                {
                                    Sequence seq = DOTween.Sequence();
                                    seq.AppendInterval(delay);
                                    seq.AppendCallback(delegate { pAudio.volume = volume; });
                                    if (duration > 0)
                                    {
                                        seq.AppendInterval(duration);
                                        seq.AppendCallback(delegate { pAudio.volume = cacheVolume; });
                                    }

                                    seq.SetUpdate(true);
                                    seq.Play();
                                }
                                else
                                {
                                    Sequence seq = DOTween.Sequence();
                                    seq.SetUpdate(true);
                                    seq.AppendInterval(delay);
                                    seq.Append(DOTween.To(() => pAudio.volume, x => pAudio.volume = x, volume,
                                        pTimeSmooth).SetUpdate(true));

                                    seq.AppendCallback(delegate { pAudio.volume = volume; });
                                    if (duration > 0)
                                    {
                                        seq.AppendInterval(duration);
                                        seq.AppendCallback(delegate { pAudio.volume = cacheVolume; });
                                    }

                                    seq.Play();
                                }
                            }
                        }
                    }
                }
            }
        }


        public void StopSoundGroupState(string pState, GameObject pOwner)
        {
            if (string.IsNullOrEmpty(pState)) return;
            var pFind = callers.Find(x => x.owner == pOwner);
            if (pFind != null)
            {
                SoundInfoFromCaller pInfoSound = null;
                if ((pInfoSound = pFind.dictAudios.Find(x => x.conditionstate == pState)) != null)
                {
                    foreach (var pAudio in pInfoSound.audios)
                    {
                        if (pAudio.IsDestroyed()) continue;
                        pAudio.gameObject.SetActive(false);
                    }

                    pFind.dictAudios.Remove(pInfoSound);
                }
            }
        }

        public Dictionary<string, float> _dictLastTimePlay = new();

        private float _cooldown = 0f;

        private bool IsValidCooldown(AudioGroupInfo pInfo)
        {
            // _cooldown = Mathf.Max(0.1f, pInfo.cooldown);
            _cooldown = pInfo.cooldown;
            if (_cooldown > 0)
            {
                var _lastTimePlay = -1f;
                if (_dictLastTimePlay.TryGetValue(pInfo.groupName, out _lastTimePlay))
                {
                    if (Time.realtimeSinceStartup - _lastTimePlay <= _cooldown)
                    {
                        return false;
                    }

                    _dictLastTimePlay[pInfo.groupName] = Time.realtimeSinceStartup;
                }
                else
                {
                    _dictLastTimePlay.Add(pInfo.groupName, Time.realtimeSinceStartup);
                }
            }

            return true;
        }

        private Dictionary<string, int> _countPlayRequest = new Dictionary<string, int>();

        private void IncreaseCountPlay(string groupName)
        {
            if (!_countPlayRequest.Keys.Contains(groupName))
            {
                _countPlayRequest.Add(groupName, 0);
            }

            _countPlayRequest[groupName]++;
        }

        private bool DecreaseCountAndCheckStop(string groupName)
        {
            if (_countPlayRequest.Keys.Contains(groupName))
            {
                _countPlayRequest[groupName] -= 1;
                if (_countPlayRequest[groupName] <= 0)
                {
                    return true;
                }

                return false;
            }

            return true;
        }

        public void playGroupSound(AudioGroupInfo pInfo, bool singleton, GameObject pOwner = null,
            string conditionstate = "", float delay = 0)
        {
            IncreaseCountPlay(pInfo.groupName);
            // Debug.Log($"Sound Play Call {pInfo?.groupName ?? "Empty"} {pOwner.gameObject.name}");
            if (!string.IsNullOrEmpty(conditionstate) && !states.Contains(conditionstate)) return;
            if (pInfo == null) return;

            if (!IsValidCooldown(pInfo)) return;

            float pFactor = pInfo.volume;
            int pTotalWeight = 0;
            for (int i = 0; i < pInfo.clips.Length; ++i)
            {
                var pClipInfo1 = pInfo.clips[i];
                pTotalWeight += pClipInfo1.weight;
            }

            int prandom = Random.Range(0, pTotalWeight);
            AudioElementInfos pClipInfo = null;

            pTotalWeight = 0;
            for (int i = 0; i < pInfo.clips.Length; ++i)
            {
                pTotalWeight += pInfo.clips[i].weight;
                if (prandom < pTotalWeight)
                {
                    pClipInfo = pInfo.clips[i];
                    break;
                }
            }

            for (int j = 0; j < pClipInfo.elements.Length; ++j)
            {
                var pElementInfo = pClipInfo.elements[j];

                if (!pElementInfo.Clip)
                {
                    continue;
                }

                System.Action pAction = delegate
                {
                    if (pOwner)
                    {
                        SoundCallerInfo pExistCaller = null;
                        SoundInfoFromCaller pSoundInfo = null;
                        foreach (var caller in callers)
                        {
                            pSoundInfo = caller.dictAudios.Find(x =>
                                x.groupName == pInfo.groupName && x.conditionstate == conditionstate);
                            if (caller.owner == pOwner && pSoundInfo != null)
                            {
                                pExistCaller = caller;
                            }
                        }

                        var sources = PlaySound(pElementInfo.Clip, Vector3.zero, pElementInfo.isLoop,
                            pFactor * pElementInfo.volume);
                        if (sources && (!singleton || pExistCaller == null))
                        {
                            if (pExistCaller == null)
                            {
                                callers.Add(pExistCaller = new SoundCallerInfo()
                                {
                                    owner = pOwner
                                });
                            }

                            if (pSoundInfo == null)
                            {
                                pSoundInfo = new SoundInfoFromCaller()
                                {
                                    audios = new List<AudioSource>(),
                                    groupName = pInfo.groupName,
                                    conditionstate = conditionstate
                                };
                                pExistCaller.dictAudios.Add(pSoundInfo);
                            }

                            pSoundInfo.audios.Add(sources);
                        }
                        else if (sources && singleton && pExistCaller != null)
                        {
                            if (pExistCaller == null)
                            {
                                callers.Add(pExistCaller = new SoundCallerInfo()
                                {
                                    owner = pOwner
                                });
                            }

                            if (pSoundInfo == null)
                            {
                                pSoundInfo = new SoundInfoFromCaller()
                                {
                                    audios = new List<AudioSource>(),
                                    groupName = pInfo.groupName,
                                    conditionstate = conditionstate
                                };
                                pExistCaller.dictAudios.Add(pSoundInfo);
                            }

                            pSoundInfo.audios.Add(sources);
                            foreach (var audioInfo in pExistCaller.dictAudios)
                            {
                                foreach (var audioSource in audioInfo.audios)
                                {
                                    if (audioSource != sources)
                                        audioSource.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    else
                    {
                        var sources = PlaySound(pElementInfo.Clip, Vector3.zero, pElementInfo.isLoop,
                            pFactor * pElementInfo.volume);
                    }
                };

                delay = delay > 0 ? delay : pElementInfo.delay;

                //else
                {
                    if (delay == 0)
                    {
                        pAction();
                    }
                    else
                    {
                        StartCoroutine(delayAction(delay, pAction));
                    }
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();

            SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
            // setvibration = 1

            // sfxOn = PlayerPrefs.GetInt("Sound", 1) == 1 ? true : false;
            // musicOn = PlayerPrefs.GetInt("Music", 1) == 1 ? true : false;
            // vibaration = PlayerPrefs.GetInt("Vibration", 1) == 1 ? true : false;
            sfxOn = DataPlayer.alldata.hasSoundEffect;
            musicOn = DataPlayer.alldata.hasMusic;
            vibaration = DataPlayer.alldata.hasVibration;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
        }

        private void SceneManagerOnsceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            CleanPool();
        }

        // public  void Haptic(HapticTypes type, bool defaultToRegularVibrate = false, bool alsoRumble = false,
        //     MonoBehaviour coroutineSupport = null, int controllerID = -1)
        // {
        //     if (vibrate.Value)
        //     {
        //         MMVibrationManager.Haptic(type,defaultToRegularVibrate,alsoRumble,coroutineSupport,controllerID);
        //     }
        // }


        private void Start()
        {
            foreach (var pAudio in preloadSource)
            {
                pAudio.gameObject.SetActive(false);
            }
        }

        public bool SfxOn
        {
            get { return sfxOn; }

            set
            {
                bool isChange = sfxOn != value;
                sfxOn = value;
                PlayerPrefs.SetInt("Sound", sfxOn ? 1 : 0);
                if (isChange)
                {
                    if (!value)
                    {
                        foreach (var caller in callers)
                        {
                            foreach (var audioInfo in caller.dictAudios)
                            {
                                foreach (var audio in audioInfo.audios)
                                {
                                    if (audio.gameObject.activeSelf && audio.loop)
                                    {
                                        audio.volume = 0;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var caller in callers)
                        {
                            foreach (var audioInfo in caller.dictAudios)
                            {
                                foreach (var audio in audioInfo.audios)
                                {
                                    if (audio.gameObject.activeSelf && audio.isPlaying && audio.loop)
                                    {
                                        audio.volume = 1;
                                    }
                                }
                            }
                        }
                    }

                    MMEventManager.TriggerEvent(new SfxNotifi(TypeNotifySfx.TurnSound, value));
                }
            }
        }

        bool vibaration = false;

        public bool Vibration
        {
            get { return vibaration; }

            set
            {
                bool isChange = vibaration != value;
                vibaration = value;
                PlayerPrefs.SetInt("Vibration", vibaration ? 1 : 0);
                if (isChange)
                {
                    MMEventManager.TriggerEvent(new SfxNotifi(TypeNotifySfx.TurnVibration, value));
                }
            }
        }

        public bool MusicOn
        {
            get { return musicOn; }

            set
            {
                bool isChange = musicOn != value;
                musicOn = value;
                PlayerPrefs.SetInt("Music", musicOn ? 1 : 0);
                if (isChange)
                {
                    MMEventManager.TriggerEvent(new SfxNotifi(TypeNotifySfx.TurnMusic, value));
                }

                if (!value)
                {
                    foreach (var caller in musicCallers)
                    {
                        foreach (var audioInfo in caller.dictAudios)
                        {
                            foreach (var audio in audioInfo.audios)
                            {
                                if (audio.gameObject.activeSelf)
                                {
                                    audio.Pause();
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var caller in musicCallers)
                    {
                        foreach (var audioInfo in caller.dictAudios)
                        {
                            foreach (var audio in audioInfo.audios)
                            {
                                if (audio.gameObject.activeSelf)
                                {
                                    audio.UnPause();
                                }
                            }
                        }
                    }
                }
            }
        }

        public void cleanAudio()
        {
            for (int i = callers.Count - 1; i >= 0; --i)
            {
                if (callers[i].owner.IsDestroyed())
                {
                    var pAudioInfos = callers[i].dictAudios;
                    foreach (var pAudioInfo in pAudioInfos)
                    {
                        foreach (var pAudio in pAudioInfo.audios)
                        {
                            if (pAudio.IsDestroyed()) continue;
                            Destroy(pAudio);
                        }
                    }

                    callers.RemoveAt(i);
                }
            }
        }


        /// <summary>
        /// Plays a background music.
        /// Only one background music can be active at a time.
        /// </summary>
        /// <param name="Clip">Your audio clip.</param>
        public virtual void PlayBackgroundMusic(AudioSource Music)
        {
            if (_backgroundMusic != null && Music.clip == _backgroundMusic.clip) return;

            if (_backgroundMusic != null && _backgroundMusic.clip.name == Music.clip.name)
            {
                return;
            }

            // if we already had a background music playing, we stop it
            if (_backgroundMusic != null)
            {
                _backgroundMusic.Stop();
            }

            // we set the background music clip
            _backgroundMusic = Music;
            // we set the music's volume
            _backgroundMusic.volume = MusicVolume;
            // we set the loop setting to true, the music will loop forever
            _backgroundMusic.loop = true;
            // we start playing the background music
            _backgroundMusic.Play();
        }

        private void OnApplicationPause(bool pause)
        {
            //AudioListener.volume = pause ? 0 : 1;
        }

        //Dictionary<AudioClip,GameObject> sounds = new List<AudioClip,GameObject>();
        /// <summary>
        /// Plays a sound
        /// </summary>
        /// <returns>An audiosource</returns>
        /// <param name="sfx">The sound clip you want to play.</param>
        /// <param name="location">The location of the sound.</param>
        /// <param name="loop">If set to true, the sound will loop.</param>
        public virtual AudioSource PlaySound(AudioClip sfx, Vector3 location, bool loop = false, float pFactorSpeed = 1)
        {
            if (!SfxOn || !sfx)
                return null;


            //if (ingnoreClips.Contains(sfx)) return null;
            if (!parrentSound)
            {
                parrentSound = new GameObject();
                parrentSound.name = "Sound";
            }

            AudioSource audioSource = null;
            for (var i = PoolInGameAudios.Count - 1; i >= 0; --i)
            {
                var audioPool = PoolInGameAudios[i];
                if (PoolInGameAudios[i].IsDestroyed())
                {
                    PoolInGameAudios.RemoveAt(i);
                    continue;
                }

                if (!audioPool.gameObject.activeSelf && audioPool.clip == sfx)
                {
                    audioSource = audioPool;
                    break;
                }
            }

            if (!audioSource)
            {
                // we create a temporary game object to host our audio source
                GameObject temporaryAudioHost = new GameObject(sfx.name);
                temporaryAudioHost.transform.parent = parrentSound.transform;
                // we set the temp audio's position
                temporaryAudioHost.transform.position = location;
                // we add an audio source to that host
                audioSource = temporaryAudioHost.AddComponent<AudioSource>() as AudioSource;
                // we set that audio source clip to the one in paramaters
                audioSource.clip = sfx;
                // if (!loop)
                {
                    PoolInGameAudios.Add(audioSource);
                }
            }

            audioSource.gameObject.SetActive(true);
            // we set the audio source volume to the one in parameters
            audioSource.volume = SfxVolume * pFactorSpeed;
            // we set our loop setting
            audioSource.loop = loop;
            audioSource.time = 0;
            // we start playing the sound
            audioSource.Play();

            if (!loop)
            {
                //if (GameManager.Instance.inGame)
                //{
                //    ingnoreClips.Add(sfx);
                //}

                //StartCoroutine(delayAction(0.1f, delegate
                //{
                //    ingnoreClips.Remove(sfx);
                //}));
                var lifeTime = audioSource.GetOrAddComponent<AudioLifeTime>();
                //       lifeTime.Pool = PoolInGameAudios;
                // StartCoroutine(delayAction(sfx.length, delegate
                // {
                //     if (PoolInGameAudios.Contains(audioSource))
                //     {
                //         if (!audioSource.IsDestroyed())
                //         {
                //             audioSource.gameObject.SetActive(false);
                //         }
                //         else
                //         {
                //             PoolInGameAudios.Remove(audioSource);
                //         }
                //     }
                //     else if (!audioSource.IsDestroyed())
                //     {
                //         Destroy(audioSource.gameObject);
                //     }
                // }));
            }

            // we return the audiosource reference
            return audioSource;
        }

        static void CleanPool()
        {
            PoolInGameAudios.Clear();
            Debug.Log("Clean Pool");
        }


        private IEnumerator delayAction(float pDelay, System.Action pAction)
        {
            yield return new WaitForSecondsRealtime(pDelay);
            pAction();
        }

        /// <summary>
        /// Stops the looping sounds if there are any
        /// </summary>
        /// <param name="source">Source.</param>
        public virtual void StopLoopingSound(AudioSource source)
        {
            if (source != null)
            {
                Destroy(source.gameObject);
            }
        }

        private void LateUpdate()
        {
            //if (_backgroundMusic && MusicOn && !_backgroundMusic.isPlaying)
            //{
            //    AudioSource oldMusic = _backgroundMusic;
            //    _backgroundMusic = Instantiate(_backgroundMusic.gameObject, _backgroundMusic.transform.parent).GetComponent<AudioSource>();
            //    Destroy(oldMusic.gameObject);
            //}
        }

        public void OnMMEvent(LoadNewSceneEvent eventType)
        {
            for (int i = PoolInGameAudios.Count - 1; i >= 0; --i)
            {
                if (PoolInGameAudios[i].IsDestroyed())
                {
                    PoolInGameAudios.RemoveAt(i);
                }
            }

            for (int i = callers.Count - 1; i >= 0; --i)
            {
                var caller = callers[i];
                for (int j = caller.dictAudios.Count - 1; j >= 0; --j)
                {
                    var audioInfo = caller.dictAudios[j];
                    for (int g = audioInfo.audios.Count - 1; g >= 0; --g)
                    {
                        var audio = audioInfo.audios[g];
                        if (audio.IsDestroyed())
                        {
                            audioInfo.audios.RemoveAt(g);
                        }
                    }

                    if (audioInfo.audios.Count == 0)
                    {
                        caller.dictAudios.RemoveAt(j);
                    }
                }

                if (caller.dictAudios.Count == 0)
                {
                    callers.RemoveAt(i);
                }
            }
        }


        private List<AudioSource> _lstPause = new();

        [Button]
        public static void PauseSounds()
        {
            if (_instance == null) return;
            foreach (var sound in PoolInGameAudios)
            {
                if (sound.isPlaying && sound.loop)
                {
                    sound.Pause();
                    _instance._lstPause.Add(sound);
                }
            }
        }

        [Button]
        public static void ResumeSounds()
        {
            if (_instance == null) return;
            foreach (var sound in _instance._lstPause)
            {
                sound.Play();
            }
        }
    }
}