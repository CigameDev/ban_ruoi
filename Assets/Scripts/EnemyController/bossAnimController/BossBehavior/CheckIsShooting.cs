using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class CheckIsShooting : Conditional
{
    public SharedBool isShooting;

    public override TaskStatus OnUpdate()
    {
        if (isShooting.Value) return TaskStatus.Success;
        return TaskStatus.Running;
    }
}