using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    /// <summary>
    /// This component gets the collision impulse value, 
    /// applies a multiplier and forwards it to another bound value.
    /// 
    /// It serves as an example of a very simple forwarding from a read-only bind to a write-only one.
    /// </summary>
    public class HitAbsorber : MonoBehaviour
    {
        public ReadOnlyBind<float> factor = 1f.Bind();

        [Space]
        // The attribute BindMode.Write is used to indicate that
        // the following bind data will accept write-only paths.
        // Any attempt to read a value from onHit will raise an exception
		[Bind(BindMode.Write)]
		public Bind<float> onHit;

        private void OnCollisionEnter(Collision collision)
        {
            // factor here is implicitly converted into a float value
            onHit.Value = collision.impulse.magnitude * factor;
        }
    }
}
