using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using BehaviorDesigner.Runtime;
using SpaceShip.Core;
using UnityEngine.Playables;

public class BindBossData : MonoBehaviour
{
    [SerializeField] private StatSOListKeyValue options;
    [SerializeReference] private IBindDataController controller;

    private void Awake()
    {
        controller.BindData(options);
    }
}

public interface IBindDataController
{
    public void BindData(StatSOListKeyValue options);
}

public abstract class BindDataController<T> : IBindDataController where T : BindDataController<T>, new()
{ 
    public virtual void BindData(StatSOListKeyValue options)
    {

    }
}

[System.Serializable]
public class BindDataToMMFeedbackTime: BindDataController<BindDataToMMFeedbackTime>
{
    public MMF_Player player;
    public StatSOListKeyValue fields;

    public override void BindData(StatSOListKeyValue options)
    {
        foreach (KeyValuePair<string, string> field in fields.optionValues)
        {
            var feedback = player.FeedbacksList.Find(fb => fb.Label == field.Key);
            if(feedback != null)
            {
                feedback.Timing.InitialDelay = options.GetFloatValue(field.Value);
            }
        }
    }
}

public class BindDataToShot: BindDataController<BindDataToShot>
{
    public List<UbhBaseShot> listBaseShots;

    public override void BindData(StatSOListKeyValue options)
    {
        foreach(KeyValuePair<string, string> option in options.optionValues)
        {
            switch (option.Key)
            {
                case "skill_bullet_numb":
                    foreach (UbhBaseShot baseShot in listBaseShots)
                    {
                        baseShot.UpdateBulletNum(int.Parse(option.Value));
                    }
                    break;
                case "skill_bullet_speed":
                    foreach (UbhBaseShot baseShot in listBaseShots)
                    {
                        baseShot.BulletSpeed = float.Parse(option.Value);
                    }
                    break;
            }
        }
    }
}

public class BindDataToBlindOverlay: BindDataController<BindDataToBlindOverlay>
{
    public Material blindMat;

    public override void BindData(StatSOListKeyValue options)
    {
        if (options.optionValues.ContainsKey("visionRadius"))
        {
            var value = float.Parse(options.optionValues["visionRadius"]);
            blindMat.SetFloat("Disappear Amount", value);
        }

        if (options.optionValues.ContainsKey("blindDuration"))
        {
            var value = float.Parse(options.optionValues["blindDuration"]);
            PlaneController.Instance.blindDuration = value;
        }
    }
}

public class BindDataToBulletCtrlFormations: BindDataController<BindDataToBulletCtrlFormations>
{
    public AbilityBaseUbhShot baseShot;

    public override void BindData(StatSOListKeyValue options)
    {
        List<Vector3> listPos = new();
        var pos1 = new Vector3();
        var pos2 = new Vector3();
        if (options.optionValues.ContainsKey("summon_y"))
        {
            var value = float.Parse(options.optionValues["summon_y"]);
            pos1.y = value;
            pos2.y = value;
        }

        if (options.optionValues.ContainsKey("summon_x_1"))
        {
            var value = float.Parse(options.optionValues["summon_x_1"]);
            pos1.x = value;
        }

        if (options.optionValues.ContainsKey("summon_x_2"))
        {
            var value = float.Parse(options.optionValues["summon_x_2"]);
            pos2.x = value;
        }
        listPos.Add(pos1);
        listPos.Add(pos2);

        if(baseShot.shotBulletCtrl is ShotBulletCtrlFormation)
        {
            var shotFormation = (ShotBulletCtrlFormation)baseShot.shotBulletCtrl;
            shotFormation.UpdateLstPos(listPos);
        }
    }
}

public class BindDataModifiedBaseStat : BindDataController<BindDataModifiedBaseStat>
{
    public CharacterStatComponent characterStatComponent;
    [SerializeReference]
    public Dictionary<string, StatModifier> listModifiers;
    public override void BindData(StatSOListKeyValue options)
    {
        foreach(KeyValuePair<string, StatModifier> modifier in listModifiers)
        {
            if (options.optionValues.ContainsKey(modifier.Key))
            {
                var value = float.Parse(options.optionValues[modifier.Key]);
                StatModifier statModifier = modifier.Value;
                statModifier.Value = value;
                characterStatComponent.AddBuff(statModifier);
            }
        }
        
    }
}

public class BindDataModifiedDamage : BindDataController<BindDataModifiedDamage>
{
    public CharacterStatComponent characterStatComponent;
    [SerializeReference]
    private string dataFieldName;
    public override void BindData(StatSOListKeyValue options)
    {
        if (options.optionValues.ContainsKey(dataFieldName))
        {
            var value = float.Parse(options.optionValues[dataFieldName]);
            StatModifier statModifier = new StatModifier(value, StatModType.PercentMult, StatType.damage, this);
            statModifier.priority = 99;
            characterStatComponent.AddBuff(statModifier);
        }
    }
}

public class BindDataToSharedFloat : BindDataController<BindDataToSharedFloat>
{
    public BehaviorTree tree;

    public string varName = "";

    public string dataFieldName = "";

    public SharedFloat floatVariable;

    public override void BindData(StatSOListKeyValue options)
    {
        floatVariable = (SharedFloat)tree.GetVariable(varName);
        if (floatVariable != null && options.optionValues.ContainsKey(dataFieldName))
        {
            var value = float.Parse(options.optionValues[dataFieldName]);
            floatVariable.SetValue(value);
        }
    }
}

public class BindDataToChangeScale : BindDataController<BindDataToChangeScale>
{
    public Transform objTransform;
    public string keyScale;

    public override void BindData(StatSOListKeyValue options)
    {
        if (options.optionValues.ContainsKey(keyScale))
        {
            objTransform.localScale *= options.GetFloatValue(keyScale);
        }
    }
}

public class BindDataToTimeline : BindDataController<BindDataToTimeline>
{
    public PlayableAsset playableAsset;
    public string keyScale;

    public override void BindData(StatSOListKeyValue options)
    {
        if (options.optionValues.ContainsKey(keyScale))
        {
            //objTransform.localScale *= options.GetFloatValue(keyScale);
        }
    }
}