using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    /// <summary>
    /// This component reads a string value, applies formatting 
    /// and send the result to multiple bound properties.
    /// 
    /// This class serves as an example on how to use arrays of bind types.
    /// It also showcases the power of applying the modifiers. 
    /// The input string could be formatted up to 3 times before reaching the output:
    ///   1. When reading the string with a <see cref="IReadModifier{T}"/> of <see cref="string"/>.
    ///   2. When applying the <see cref="_format"/> string.
    ///   3. Just before sending the string to the output, with a <see cref="IWriteModifier{String}"/> of <see cref="string"/>
    /// </summary>
    public class TextFormatter : MonoBehaviour
    {
        [SerializeField]
        private ReadOnlyBind<string> _input;
        [SerializeField]
        private string _format = "{0}";

        [Space]
        [SerializeField]
        [Bind(BindMode.Write)]
        private Bind<string>[] _outputs;

        public string Input { get => _input; }

        private void Start()
        {
            _input.ValueChanged += Input_ValueChanged;
        }

        private void Input_ValueChanged(string oldValue, string newValue)
        {
            var value = string.IsNullOrEmpty(_format) ? newValue : string.Format(_format, newValue);
            foreach(var output in _outputs)
            {
                // This approach is interesting, because it allows
                // forwarding the result to multiple, completely different targets
                // E.g.: a player score could be formatted and then forwarded
                // to a billboard, a text file and an online scoring system.
                // The formats can be applied to output as well.
                output.Value = value;
            }
        }
    }
}
