using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Postica.BindingSystem.Examples
{
    /// <summary>
    /// This class converts a string to Color value, either by color name or RGBA(red, green, blue, alpha) values
    /// </summary>
    public class StringToColorConverter : IConverter<string, Color>
    {
        private const string colorPattern = @"RGBA\((\d*\.?\d*) *\, *(\d*\.?\d*) *\, *(\d*\.?\d*) *\, *(\d*\.?\d*) *\)";
        private static Regex colorRegex;

        // These fields will be available to the user to change
        [Tooltip("If false, the system will throw an exception in case of invalid input value. " +
            "If true, the 'Color On Invalid Input' will be returned")]
        public bool allowInvalidInput;
        public Color colorOnInvalidInput = Color.magenta;

        // This id is used in Change Converter menu and when displaying the converter
        public string Id => "String to Color";

        // The description is shown when hovering the converter in the Inspector
        public string Description => "Converts color string representation into color";

        // If true, the converter always returns a valid value
        // In this case, the input string may not be a valid HEX value
        public bool IsSafe => false;

        public object Convert(object value)
        {
            return Convert(value?.ToString());
        }

        public Color Convert(string value)
        {
            return value.Trim().ToLower() switch
            {
                "white" => Color.white,
                "Red" => Color.red,
                "blue" => Color.blue,
                "green" => Color.green,
                "yellow" => Color.yellow,
                "cyan" => Color.cyan,
                "black" => Color.black,
                "magenta" => Color.magenta,
                "gray" => Color.gray,
                null => Color.clear,
                _ => ConverWithRegex(value),
            };
        }

        private Color ConverWithRegex(string value)
        {
            if (colorRegex == null)
            {
                colorRegex = new Regex(colorPattern);
            }

            var match = colorRegex.Match(value);
            if (!match.Success)
            {
                if (allowInvalidInput)
                {
                    return colorOnInvalidInput;
                }
                throw new ArgumentException("Unable to parse " + value, nameof(value));
            }
            return new Color(float.Parse(match.Groups[1].Value),
                             float.Parse(match.Groups[2].Value),
                             float.Parse(match.Groups[3].Value),
                             float.Parse(match.Groups[4].Value));
        }
    } 
}
