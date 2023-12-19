using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Game02/Buffs/EnemyBuff")]
    public class BuffEnemy : ScriptableBuff
    {
        public EnemyActionCanSub applyEvent;

        public EnemyActionCanSub endEvent;

        public List<AbilitiParams> abilitiParams;
        public override BuffAbstract InitializeBuff(GameObject obj)
        {
            return new BuffActionEnemy(this, obj);
        }
    }
}