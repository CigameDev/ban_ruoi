using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IMarkTarget
    {
        public void MarkTarget(int chanel, object source);

        public void UnMarkTarget(object source);

        public List<TargetMarkInfo> GetCurrentMarkInfos();

        public bool IsMarkByChannel(int channel);
    }
    
    

    [Serializable]
    public class TargetMarkInfo
    {
        public int channel;
        public object source;
    }
}