using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;



public class ActionTriggerWarningEliteVfxWithName : Action
{
    public BossController bossController;
    public string nameAnim;
    public bool loopAnim = false;
    public float timeScaleAnim = 1f;


    private bool isFinish;
    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        bossController.TriggerAnimWarningWithName(nameAnim, timeScaleAnim, loopAnim);
        isFinish = false;
    }

    public override TaskStatus OnUpdate()
    {
        if (loopAnim == true)
        {
            return TaskStatus.Success;
        }
        SetFinish();
        if(isFinish == true)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private void SetFinish()
    {
        //isFinish = bossController.warningAttackElite.IsSuccessTrackEntry();
        bool finish = true;

        foreach (var warning in bossController.warningAttackElites)
        {
            if(warning.IsSuccessTrackEntry()==false)
            {
                finish = false;
                break;
            }    
        }
        isFinish = finish;
    }

}
