using System;
using System.Collections;
using UnityEngine;

namespace SdkService.Runtime
{
    public enum SdkType
    {
        Adjust = 1,
        Firebase = 2,
        AppsFlyer = 3,
        Applovin = 4,
        IronSource = 5,
        Facebook = 6,
        Google = 7,
        AppleCenter = 8,
    }

    [Serializable]
    public class SdkInfo
    {
        [SerializeField] public int ID;
        [SerializeField] public string Name;
        [SerializeField] public bool IsInstalled;
        [SerializeField] public string InstalledVersion;
        [SerializeField] public string AssetPath;
        [SerializeField] public string[] DependencyDirectories;
        [SerializeField] public string[] DependencyFiles;
    }

    [Serializable]
    public class SdkCollection : IEnumerable
    {
        [SerializeField] public SdkInfo[] Sdks;

        public SdkInfo this[int index]
        {
            get => Sdks[index];
            set => Sdks[index] = value;
        }

        public IEnumerator GetEnumerator()
        {
            return Sdks.GetEnumerator();
        }

        public SdkCollection(int length)
        {
            Sdks = new SdkInfo[length];
        }

        public int Length => Sdks.Length;
    }
}