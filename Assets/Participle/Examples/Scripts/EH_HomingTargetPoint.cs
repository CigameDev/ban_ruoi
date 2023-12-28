using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using UnityEngine;

public class EH_HomingTargetPoint : MonoBehaviour
{
    private ParticleSystem.Particle workParticle;
    public Transform target;
    public Vector3 offsetTarget;
    public bool mode2D;
    public float angleChangingSpeed;
    public float minSpeed = 1;
    public bool killParticleOnReachTarget = false;
    private float maxSpeed;

    protected Vector3 point;
    public ParticleEventDispatcher.ParticleConditionalEvent OnReachTarget;
    protected bool startTarget;

    public void LockPoint()
    {
        if (target)
            point = target.transform.position;
        startTarget = true;
    }

    public void MoveToTarget (ParticleEventDispatcher.ParticleConditionalInfo eventInfo)
    {

        if (!startTarget) return;
        workParticle = eventInfo.particles[eventInfo.index];
    
        Vector3 direction =point  + offsetTarget - workParticle.position;

        direction.Normalize();
        var velocity = workParticle.velocity;
        velocity.Normalize();
        var movementSpeed = Vector3.Magnitude(workParticle.velocity);
        if (movementSpeed > maxSpeed)
        {
            maxSpeed = movementSpeed;
        }

        var dropSpeed = 1 - minSpeed;
        var angle = Vector3.Angle(direction, workParticle.velocity);
        var anglePercent = ( angle / 180);
        dropSpeed = dropSpeed * anglePercent;
        movementSpeed = maxSpeed * (1 - dropSpeed);
        workParticle.velocity  =  Vector3.RotateTowards(velocity, direction, Mathf .Deg2Rad*angleChangingSpeed*Time.deltaTime,movementSpeed).normalized * movementSpeed;
        workParticle.rotation3D = Quaternion.LookRotation(workParticle.velocity, Vector3.up).eulerAngles;
        eventInfo.particles[eventInfo.index] = workParticle;
        if (Vector3.Distance(workParticle.position, (Vector3) point + offsetTarget) <=
            Time.deltaTime * movementSpeed)
        {
            startTarget = false;
            if (killParticleOnReachTarget)
            {
                workParticle.remainingLifetime = 0;
                eventInfo.particles[eventInfo.index] = workParticle;

            }
              
            OnReachTarget.Invoke(eventInfo);
            // _onCompleteMove?.Invoke();
            // if (GetComponent<Despawner>())
            // {
            //     GetComponent<Despawner>().Despawn(delayDestroyProjAfterHit);
            // }
            // else
            // {
            //     Destroy(gameObject,delayDestroyProjAfterHit);
            // }
        }
    }

    public void AddTarget(GameObject targetObject)
    {
        target = targetObject.transform;
        point = target.transform.position;
    }

    public void RemoveTarget(GameObject targetObject)
    {
        if (target.transform == targetObject.transform)
        {
            target = null;
        }
    }
}
