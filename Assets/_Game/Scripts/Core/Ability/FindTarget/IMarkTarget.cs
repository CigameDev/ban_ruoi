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

        public bool IsCanTarget();
    }

    public interface IDoMarkTarget
    {
        public void DoMarkTarget(object source,IMarkTarget target);
        public void DoUnMarkTarget(object source,IMarkTarget target);
    }

    [Serializable]
    public class TargetMarkInfo
    {
        public int channel;
        public object source;
    }
}