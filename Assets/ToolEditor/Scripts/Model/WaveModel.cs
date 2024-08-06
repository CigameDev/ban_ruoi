using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;

namespace Game02ToolEditor
{
    [Serializable]
    public class Maps
    {
        public List<MapData> maps;
        public int curWaveId;
        public int curMapId;
    }

    [Serializable]
    public class MapData
    {
        public int id;
        public List<int> waveIds;

        public MapData(int i, List<int> w = null)
        {
            id = i;
            waveIds = w != null ? w : new List<int>();
        }
    }

    [Serializable]
    public class Waves
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "ID")]
        public List<WaveData> waveDatas;
    }

    [Serializable]
    public class WaveData
    {
        public string ID => "Wave ID:" + id.ToString();
        public int id;
        public List<PathInWave> paths;
        public List<FormationInWave> formations;
        public List<AttackPartern> attackParterns;
        public float timeShift;
        public bool isSelfDestroy;
        public bool isPre;
        public int reinforcement;
        public float reinfocementTime;
        public int waveGroup;
        public float hpMul;
        public float dmgMul;
        public float reduceDmgMul;
        public List<Dictionary<string, Vector3>> formationsDes;
        public bool moveHorizontal;
        public bool moveVertical;
        public DG.Tweening.Ease easing;
        public bool isTrap;
        public List<TrapInWave> listTraps;

        public void CopyTo(WaveData newWave)
        {
            newWave.paths = paths;
            newWave.formations = formations;
            newWave.attackParterns = attackParterns;
            newWave.timeShift = timeShift;
            newWave.isSelfDestroy = isSelfDestroy;
            newWave.isPre = isPre;
            newWave.reinforcement = reinforcement;
            newWave.reinfocementTime = reinfocementTime;
            newWave.waveGroup = waveGroup;
            newWave.hpMul = hpMul;
            newWave.dmgMul = dmgMul;
            newWave.reduceDmgMul = reduceDmgMul;
            newWave.moveHorizontal = moveHorizontal;
            newWave.moveVertical = moveVertical;
            newWave.easing = easing;
            newWave.isTrap = isTrap;
            newWave.listTraps = listTraps;
        }
    }

    [Serializable]
    public class PathInWave
    {
        public int index = -1;
        public PathData pathData;
        public float delayTime;
        public float spawnInterval;
        public string enemyName;
        public int totalEnemy;
        public float returnTime;
        public bool isBoss;
        public bool isMinions;
        public Dictionary<string, Vector3> spawnPoints;
        public Dictionary<string, Vector3> destOffsets;
        public bool isFlipX;
        public bool isFlipY;
        public EnemyData enemy;
        public EnemyRank enemyRank;
        public EnemyType enemyType;
    }

    [Serializable]
    public class FormationInWave
    {
        public int index;
        public FormationData formationData;
        public string enemyPositions;
        public List<EnemyGridCell> enemyGridCells;
        public int rowLength;
        public int colLength;
    }

    [Serializable]
    public class AttackPartern
    {
        public int index;
        public int id;
        public AttackParternName name;
        public float cdMin;
        public float cdMax;
        public int numAttackMin;
        public int numAttackMax;

        public float returnTime;
        public float chargeTime;
    }

    [Serializable]
    public class EnemyGridCell
    {
        public int col;
        public int row;
        public string enemyPos;
        public EnemyColor enemyColor;
        public EnemyType enemyType;
        public EnemyRank enemyRank;

        public EnemyGridCell(int c = 0, int r = 0, string pos = "", EnemyColor color = EnemyColor.none)
        {
            col = c;
            row = r;
            enemyPos = pos;
            enemyColor = color;
        }
    }

    public enum EnemyColor
    {
        none,
        red,
        green,
        blue,
        yellow,
        purple
    }

    [Serializable]
    public class EnemyInWave
    {
        public string enemyPos;
        public EnemyType enemyType;
        public EnemyRank enemyRank;
    }

    [Serializable]
    public class TrapInWave
    {
        public int index;
        public EnemyData trap;
        public int numberOfTraps;
        public int position;
        public float delay;
        public float moveSpeed;
        public float spawnInterval;
    }
}