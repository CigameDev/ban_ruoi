#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using AudioManager;
using EazyEngine.Core;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.Editor
{
    [CreateAssetMenu(menuName = "EazyEngine/AudioDatabaseHelper", fileName = "AudioDatabaseHelper")]
    public class AudioDatabaseHelper : GlobalConfig<AudioDatabaseHelper>
    {
        public AudioDatabase targetDatabase;

        [OnValueChanged("changeFindField")] public string findField = "";

        [FoldoutGroup("Search Result")] [HideLabel]
        public AudioGroupInfo searchResult;

        public void changeFindField()
        {
            if (targetDatabase == null) return;
            foreach (var pGroup in targetDatabase.groups)
            {
                if (pGroup.groupName.Contains(findField))
                {
                    searchResult = pGroup;
                    break;
                }
            }
        }

        [ShowInInspector, HideLabel] [GUIColor(0, 0, 0, 0)] [PropertySpace(20)]
        private string _emptyLine;

        [BoxGroup("Target Edit")] public List<string> targetGroups = new();

        [Button]
        [BoxGroup("Target Edit")]
        private void LoadTargetGroupsByFindField()
        {
            if (targetDatabase == null) return;
            foreach (var pGroup in targetDatabase.groups)
            {
                if (pGroup.groupName.Contains(findField))
                {
                    if (!targetGroups.Contains(pGroup.groupName))
                    {
                        targetGroups.Add(pGroup.groupName);
                    }
                }
            }
        }

        [BoxGroup("Target Edit")] public bool findByAudioClip;

        [BoxGroup("Target Edit")] [ShowIf("@findByAudioClip")]
        public List<AudioClip> clips;

        [BoxGroup("Target Edit")]
        [ShowIf("@findByAudioClip")]
        [Button]
        private void FindTargetGroupByAudioClip()
        {
            foreach (var a in clips)
            {
                foreach (var g in targetDatabase.groups)
                {
                    foreach (var info in g.clips)
                    {
                        foreach (var e in info.elements)
                        {
                            if (e.clip == a)
                            {
                                if (!targetGroups.Contains(g.groupName))
                                {
                                    targetGroups.Add(g.groupName);
                                }
                            }
                        }
                    }
                }
            }
        }


        [ShowInInspector, HideLabel] [GUIColor(0, 0, 0, 0)] [PropertySpace(20)]
        private string _emptyLine2;

        [ListDrawerSettings(ShowFoldout = true)] [BoxGroup("Change Volume")]
        public List<AudioGroupVolumeMemory> memoryAudioVolume;

        [Button]
        [BoxGroup("Change Volume")]
        private void RestoreAllVolumeMemory()
        {
            foreach (var a in memoryAudioVolume)
            {
                a.Restore();
            }
        }

        [BoxGroup("Change Volume")]
        [Button]
        private void ChangeVolumeTargetGroupsExclude(float newValue, bool isMemory = false)
        {
            foreach (var g in targetDatabase.groups)
            {
                if (!targetGroups.Contains(g.groupName))
                {
                    ChangeVolumeGroup(g, newValue, isMemory);
                }
            }
            EditorUtility.SetDirty(this);
            EditorUtility.SetDirty(targetDatabase);
            AssetDatabase.Refresh();
        }

        [BoxGroup("Change Volume")]
        [Button]
        private void ChangeVolumeTargetGroups(float newValue, bool isMemory = false)
        {
            foreach (var target in targetGroups)
            {
                var group = targetDatabase.groups.FirstOrDefault(g => g.groupName == target);
                if (group != null)
                {
                    ChangeVolumeGroup(group, newValue, isMemory);
                }
            }
            EditorUtility.SetDirty(this);
            EditorUtility.SetDirty(targetDatabase);
            AssetDatabase.Refresh();
        }

        private void ChangeVolumeGroup(AudioGroupInfo group, float newValue, bool isMemory = false)
        {
            if (isMemory)
            {
                var exists = memoryAudioVolume.FirstOrDefault(x => x.groupName == group.groupName);
                if (exists == null)
                {
                    exists = new AudioGroupVolumeMemory()
                    {
                        groupName = group.groupName,
                        volume = group.volume
                    };
                    memoryAudioVolume.Add(exists);
                }
                else
                {
                    exists.volume = group.volume;
                }
            }

            group.volume = newValue;
        }

        public void ChangeVolumeGroup(string target, float volume)
        {
            var group = targetDatabase.groups.FirstOrDefault(g => g.groupName == target);
            if (group != null)
            {
                Debug.Log($"Change Group {group.groupName} volume from {group.volume} to {volume}");
                group.volume = volume;
            }
            else
            {
                Debug.LogError("Not Found group for change volume");
            }
        }
    }

    [System.Serializable]
    public class AudioGroupVolumeMemory
    {
        public string groupName;
        public float volume;

        [Button]
        public void Restore()
        {
            AudioDatabaseHelper.Instance.ChangeVolumeGroup(groupName, volume);
        }
    }
}
#endif