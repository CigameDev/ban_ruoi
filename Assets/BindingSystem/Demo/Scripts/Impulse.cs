using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    public struct Impulse
    {
        private bool _value;
        private int _frame;

        public bool Value {
            get => _value && Time.frameCount == _frame;
            set
            {
                _value = value;
                _frame = Time.frameCount;
            }
        }

        public static implicit operator bool(Impulse value) => value.Value;
        public static implicit operator Impulse(bool value) => new Impulse { Value = value };
    }
}