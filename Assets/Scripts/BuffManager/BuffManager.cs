using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public GenEnemy genEnemy;
    public List<ScriptableBuff> listBuffs;
    private readonly Dictionary<ScriptableBuff, BuffAbstract> _buffs = new Dictionary<ScriptableBuff, BuffAbstract>();

    private void Start()
    {
        
    }

    private void OnDestroy()
    {
        
    }

    public void AddBuff(BuffAbstract buff)
    {
        if (_buffs.ContainsKey(buff.Buff))
        {
            _buffs[buff.Buff].Activate();
        }
        else
        {
            _buffs.Add(buff.Buff, buff);
            buff.Activate();
        }
    }
}