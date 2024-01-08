using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/Buffs/Buff")]
public class ScriptableBuff : ScriptableObject
{
    /**
     * Effect value is increased each time the buff is applied.
     */
    public int buffId;

    public string buffName;

    public List<StatModifier> statModifiers; 

    public bool canStacked;

    public float duration = -1;

    public string broadcastEventStart;

    public string broadcastEventEnd;

    public ActionCanSub applyEvent;

    public ActionCanSub endEvent;
    
}
