using System;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using UnityEngine;

public class EH_HomingTarget : MonoBehaviour
{
    private ParticleSystem.Particle workParticle;
    public Transform target;
    public Vector3 offsetTarget;
    public bool mode2D;
    public float angleChangingSpeed;
    public float minSpeed = 1;
    public bool killParticleOnReachTarget = false;
    private float maxSpeed;

    public float delayStart = 0f;
    private float trackTime = 0f;

    private Vector3 _memoryVelo = Vector3.zero;

    public ParticleEventDispatcher.ParticleConditionalEvent OnReachTarget;
    public void MoveToTarget(ParticleEventDispatcher.ParticleConditionalInfo eventInfo)
    {
        if (target == null)
        {
            return;
        }


        workParticle = eventInfo.particles[eventInfo.index];
        if (delayStart > trackTime)
        {
            trackTime += Time.deltaTime;
            if (trackTime >= delayStart)
            {
                workParticle.velocity = _memoryVelo;
                eventInfo.particles[eventInfo.index] = workParticle;
            }

            Debug.Log($"ThangTT wait time {trackTime}/{delayStart}/{eventInfo.particles[eventInfo.index].velocity}");
            return;
        }

        Vector3 direction = (Vector3)target.position + offsetTarget - workParticle.position;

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
        var anglePercent = (angle / 180);
        dropSpeed = dropSpeed * anglePercent;
        movementSpeed = maxSpeed * (1 - dropSpeed);
        workParticle.velocity = Vector3.RotateTowards(velocity, direction, Mathf.Deg2Rad * angleChangingSpeed * Time.deltaTime, movementSpeed).normalized * movementSpeed;
        Debug.Log($"ThangTT MoveToTarget run {Vector3.RotateTowards(velocity, direction, Mathf.Deg2Rad * angleChangingSpeed * Time.deltaTime, movementSpeed).normalized * movementSpeed}");
        // workParticle.velocity = Vector3.left;
        workParticle.rotation3D = Quaternion.LookRotation(workParticle.velocity, Vector3.up).eulerAngles;
        eventInfo.particles[eventInfo.index] = workParticle;
        if (Vector3.Distance(workParticle.position, (Vector3)target.transform.position + offsetTarget) <=
            Time.deltaTime * movementSpeed)
        {
            if (killParticleOnReachTarget)
                workParticle.remainingLifetime = 0;
            OnReachTarget.Invoke(eventInfo);
            trackTime = 0f;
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

    public void OnParticleStart(ParticleEventDispatcher.ParticleBirthInfo eventInfo)
    {
        trackTime = 0f;
        workParticle = eventInfo.particles[eventInfo.index];
        _memoryVelo = workParticle.velocity;
        workParticle.velocity = Vector3.zero;
        workParticle.position = gameObject.transform.position;
        eventInfo.particles[eventInfo.index] = workParticle;
        Debug.Log($"ThangTT OnParticleStart");
    }

    private IEnumerator DelayAction(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

    public void AddTarget(GameObject targetObject)
    {
        if (target != targetObject.transform)
        {
            trackTime = 0f;
        }
        target = targetObject.transform;
    }

    public void RemoveTarget(GameObject targetObject)
    {
        if (target.transform == targetObject.transform)
        {
            target = null;
        }
    }
}
