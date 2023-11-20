using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game02ToolEditor
{
    [Serializable]
    public class SavedPaths
    {
        public List<PathData> paths;
        public int curId;
    }

    [Serializable]
    public class PathData
    {
        public int id;
        public List<PointData> points;
        public bool isLoop;
        public int loopStartIndex;
        public float loopSpeed;
        public string name;
        public string imagePath;
        public Sprite thumbnail;
        public float totalTime;
        public float totalLoopTime;
        public string groupName;
        public string subName;

        public PathData Clone(PathData newPathData)
        {
            newPathData.id = id;
            newPathData.points = new List<PointData>(points);
            newPathData.isLoop = isLoop;
            newPathData.loopStartIndex = loopStartIndex;
            newPathData.loopSpeed = loopSpeed;
            newPathData.name = name;
            newPathData.imagePath = imagePath;
            newPathData.thumbnail = thumbnail;
            newPathData.totalTime = totalTime;
            newPathData.totalLoopTime = totalLoopTime;
            newPathData.groupName = groupName;
            return newPathData;
        }
    }

    [Serializable]

    public class PointData
    {
        public Vector3 position;
        public float speed;
        public float realSpeed;
        public int index;
        public List<Vector3> segments;
        public string subName;

        public void UpdateSegments(List<Vector3> s)
        {
            segments = s;
        }

        public void UpdateRealSpeed(float s)
        {
            realSpeed = s;
        }

        public PointData Clone(PointData newPoint)
        {
            newPoint.position = position;
            newPoint.speed = speed;
            newPoint.realSpeed = realSpeed;
            newPoint.index = index;
            newPoint.segments = new List<Vector3>(segments);
            newPoint.subName = subName;
            return newPoint;
        }
    }
}