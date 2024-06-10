using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    /// <summary>
    /// This component represents a very basic PID (Proportional-Integral-Derivative) controller.
    /// It is typically used to make a certain signal follow a desired output.
    /// 
    /// This class serves as a more advanced example involving multiple different types of bind types.
    /// </summary>
    public class PIDController : MonoBehaviour
    {
        public enum UpdateType
        {
            Update,
            LateUpdate,
            FixedUpdate,
        }

        [Tooltip("When to perform PID computations")]
        public UpdateType computeOn = UpdateType.Update;

        [Space]
		public ReadOnlyBind<float> input;
		public ReadOnlyBind<float> desiredOutput;
        [Space]
		[Bind(BindMode.Write)]
		public Bind<float> output;
        [Tooltip("The value to clamp each frame result. The clamp will be symmetric (-x, x)")]
        public ReadOnlyBind<float> clampValue = 1f.Bind();

		[Header("Constants")]
		[Tooltip("Proportional constant (counters current error)")]
		public ReadOnlyBind<float> Kp = 0.2f.Bind();
		[Tooltip("Integral constant (counters cumulated error)")]
		public ReadOnlyBind<float> Ki = 0.05f.Bind();
		[Tooltip("Derivative constant (fights oscillation)")]
		public ReadOnlyBind<float> Kd = 1f.Bind();

        private float lastError;
        private float integral;

        private float Compute(float input, float targetOutput, float clamp, float dt)
        {
            var error = targetOutput - input;
            float derivative = (error - lastError) / dt;
            integral += error * dt;
            lastError = error;
            var result = Mathf.Clamp(Kp * error + Ki * integral + Kd * derivative, -clamp, clamp);
            return result;
        }

        private void Update()
        {
            if(computeOn != UpdateType.Update)
            {
                return;
            }

            Spin(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if(computeOn != UpdateType.FixedUpdate)
            {
                return;
            }

            Spin(Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            if(computeOn != UpdateType.LateUpdate)
            {
                return;
            }

            Spin(Time.deltaTime);
        }

        private void Spin(float dt)
        {
            output.Value += Compute(input, desiredOutput, clampValue, dt);
        }
    }
}
