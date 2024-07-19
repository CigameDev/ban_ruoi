using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using BehaviorDesigner.Runtime;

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
            var feedback = player.Feedbacks.Find(fb => fb.Label == field.Key);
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