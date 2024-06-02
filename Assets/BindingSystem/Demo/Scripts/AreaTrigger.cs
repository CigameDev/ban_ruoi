using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    public class AreaTrigger : MonoBehaviour
    {
        public string acceptedTag = "Player";

        // WriteOnlyBind will allow the write operation of the bind
        [WriteOnlyBind]
        public Bind<bool> isActive;

        private HashSet<Collider> colliders = new HashSet<Collider>();

        private void OnTriggerEnter(Collider other)
        {
            if(!string.IsNullOrEmpty(acceptedTag) && other.attachedRigidbody && !other.attachedRigidbody.CompareTag(acceptedTag))
            {
                return;
            }
            if(colliders.Add(other) && colliders.Count == 1)
            {
                isActive.Value = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!string.IsNullOrEmpty(acceptedTag) && other.attachedRigidbody && !other.attachedRigidbody.CompareTag(acceptedTag))
            {
                return;
            }
            if (colliders.Remove(other) && colliders.Count == 0)
            {
                isActive.Value = false;
            }
        }
    } 
}
