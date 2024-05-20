
using System.Collections.Generic;
using System.Text.RegularExpressions;
using EazyEngine.Core;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Serialization;
// using UnityEngine.AddressableAssets;

#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif
namespace AudioManager
{
    [System.Serializable]
    public class AudioGroupInfo
    {
#if UNITY_EDITOR
        public string labelGroup()
        {
            return groupName + "(" +( clips == null ? "0" : clips.Length.ToString() )+ ")";
        }
#endif
        public string groupName;
        [Range(0, 1)]
        public float volume = 1;
        public AudioElementInfos[] clips;
        [FoldoutGroup("Advance Settings")][InfoBox("Minimum time before play next time",InfoMessageType.Info)]
        public float cooldown = 0f;
        [FoldoutGroup("Advance Settings")][InfoBox("Minimum time before play next time",InfoMessageType.Info)]
        public bool stopMatchCall;
        // [FoldoutGroup("Advance Settings")][InfoBox("Only use if Owner persistent",InfoMessageType.Info)]
        // public bool hasOwner;
    }
    [System.Serializable]
    public class MusicGroupInfo 
    {
#if UNITY_EDITOR
        public string labelGroup()
        {
            return groupName + "(" + (clips == null ? "0" : clips.Length.ToString()) + ")";
        }
#endif
        public string groupName;
        [Range(0, 1)]
        public float volume = 1;
        public MusicElementInfos[] clips;
    }
    [System.Serializable]
    public class AudioElementInfo
    {
//#if UNITY_EDITOR
        [SerializeField]
        public AudioClip clip;
//#endif
        // public AssetReference clipRef;
        [Range(0,1)]
        public float volume = 1;
        public float delay = 0;
        public bool isLoop = false;
        [System.NonSerialized]
        protected AudioClip cacheClip;
        public AudioClip Clip {
            get
            {
                return cacheClip ? cacheClip : cacheClip = clip;
            }
            set
            {
                cacheClip = value;
            }
            
        }
    }
    [System.Serializable]
    public class AudioElementInfos
    {
        public AudioElementInfo[] elements;
        public int weight = 1;
    }
    public enum MusicPlayType
    {
        Sequence,
        All
    }
    [System.Serializable]
    public class MusicElementInfos : AudioElementInfos
    {
        [PropertyOrder(0)]
        public MusicPlayType playType;
    }
    [CreateAssetMenu(menuName = "EazyEngine/AudioDatabase",fileName = "AudioDatabase")]
    public class AudioDatabase : GlobalConfig<AudioDatabase>
    {

#if UNITY_EDITOR
        [OnValueChanged("changeFindField")]
        public string findField = "";
        [FoldoutGroup("Search Result")]
        [HideLabel]
        public AudioGroupInfo seatchResult;
        public void changeFindField()
        {
            foreach (var pGroup in groups)
            {
                if (pGroup.groupName.Contains(findField))
                {
                    seatchResult = pGroup;
                    break;
                }
            }
        }
#endif

        [ListDrawerSettings(ListElementLabelName = "labelGroup")]
        public AudioGroupInfo[] groups;
        [ListDrawerSettings(ListElementLabelName = "labelGroup")]
        public MusicGroupInfo[] musics;
        public string[] ArrayGroupNameSound
        {
            get
            {
                List<string> pGroups = new List<string>();
                for(int i = 0; i < groups.Length; ++i)
                {
                    pGroups.Add(groups[i].groupName);
                }
                return pGroups.ToArray();
            } 
        }
        public string[] ArrayGroupNameMusics
        {
            get
            {
                List<string> pGroups = new List<string>();
                for (int i = 0; i < musics.Length; ++i)
                {
                    pGroups.Add(musics[i].groupName);
                }
                return pGroups.ToArray();
            }
        }

#if UNITY_EDITOR
        /*[Button("ConvertAdressable")]
        public void ConvertAdressable()
        {
            foreach (var group in groups)
            {
                foreach (var clip in group.clips)
                {
                    foreach (var element in clip.elements)
                    {
                        element.clipRef.SetEditorAsset(element.clip);
                        element.clip = null;
                    }
          
                }
            }
          
            EditorUtility.SetDirty(this);
        }*/
        public string filePath;
        [Button("Generate Constrant")]
        public void GenerateFileConstrant()
        {
            string pPath = Application.dataPath + filePath;
            Debug.Log(pPath);
            if (!File.Exists(pPath))
            {
                Debug.LogError($"File does not exist: {pPath}");
                return;
            }

            var pFileStream = File.OpenText(pPath);
            var pString = pFileStream.ReadToEnd();
            pFileStream.Close();

            var match = Regex.Match(pString, "//Constraint region(.+?)//end region", RegexOptions.Singleline);
            if (!match.Success)
            {
                Debug.LogError($"Invalid constraints region in {pPath}");
                return;
            }

            var pConstrainRegion = match.Groups[1].Value;
            string pReplaceString = "";
            for(int i = 0; i < groups.Length; ++i)
            {
                if (!string.IsNullOrEmpty(groups[i].groupName))
                {
                    pReplaceString += $"public static string {groups[i].groupName.Replace(" ","_").ToUpper()} = \"{ groups[i].groupName}\";\n";
                }
            }
            string pMusic = "\npublic static class MusicRegion \n{\n $replace \n}\n";
            string pReplaceMusic = "";
            for(int i = 0; i < musics.Length; ++i)
            {
                if (!string.IsNullOrEmpty(musics[i].groupName))
                {
                    pReplaceMusic += $"public static string {musics[i].groupName.Replace(" ", "_").ToUpper()} = \"{ musics[i].groupName}\";\n";
                }
            }
            pMusic = pMusic.Replace("$replace", pReplaceMusic);
            pReplaceString = "\n" + pReplaceString + pMusic; // Add new line at the start
            pString = pString.Replace("//Constraint region"+pConstrainRegion, "//Constraint region"+pReplaceString);
            File.WriteAllText(pPath, pString);
            Debug.Log(pConstrainRegion);
            AssetDatabase.Refresh();
        }

        public List<AudioClip> clipAdd = new List<AudioClip>();
        [Button("GenerateNewGroup")]
        public void GenerateNewGroup()
        {
            foreach (var clip in clipAdd)
            {
                var groupp = groups.Find(x => x.groupName == clip.name);
                if (groupp == null)
                {
                    List<AudioElementInfos> audioElements = new List<AudioElementInfos>();
                    audioElements.Add(new AudioElementInfos()
                    {
                        elements = new AudioElementInfo[]
                        {
                            new AudioElementInfo()
                            {
                                clip =  clip
                            }
                        }
                    });
                    var newGroup = new AudioGroupInfo()
                    {
                        clips = audioElements.ToArray(),
                        groupName =  clip.name
                    };
                    newGroup.AddTo(ref groups);
                }
            }
            EditorUtility.SetDirty(this);
            AssetDatabase.Refresh();
        }
        
        [Button("GenerateNewGroupMusic")]
        public void GenerateNewGroupMusic()
        {
            foreach (var clip in clipAdd)
            {
                var groupp = musics.Find(x => x.groupName == clip.name);
                if (groupp == null)
                {
                    List<MusicElementInfos> audioElements = new List<MusicElementInfos>();
                    audioElements.Add(new MusicElementInfos()
                    {
                        elements = new AudioElementInfo[]
                        {
                            new AudioElementInfo()
                            {
                                clip =  clip
                            }
                        }
                    });
                    var newGroup = new MusicGroupInfo()
                    {
                        clips = audioElements.ToArray(),
                        groupName =  clip.name
                    };
                    newGroup.AddTo(ref musics);
                }
            }
            EditorUtility.SetDirty(this);
            AssetDatabase.Refresh();
        }
        // [Button("Convert Legacy to Addressable")]
        // public void ConvertLegacyToAddressable()
        // {
        //    for(int i = 0; i < groups.Length; ++i)
        //     {
        //         for(int j  = 0; j < groups[i].clips.Length; ++j)
        //         {
        //             foreach(var pelement in groups[i].clips[j].elements)
        //             {
        //                 pelement.clipRef.Asset = pelement.Clip;
        //                 pelement.clipRef.refresh();
        //             }
        //         }
        //     }
        //     for (int i = 0; i < musics.Length; ++i)
        //     {
        //         for (int j = 0; j < musics[i].clips.Length; ++j)
        //         {
        //             foreach (var pelement in musics[i].clips[j].elements)
        //             {
        //                 pelement.clipRef.Asset = pelement.Clip;
        //                 pelement.clipRef.refresh();
        //             }
        //         }
        //     }
        // }
#endif
    }
}
