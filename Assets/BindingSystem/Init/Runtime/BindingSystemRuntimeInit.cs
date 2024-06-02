using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Postica.BindingSystem
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoad]
#endif
    class BindingSystemRuntimeInit
    {
        private static bool _initialized = false;

        static BindingSystemRuntimeInit() => Init();

        [RuntimeInitializeOnLoadMethod]
        static void Init()
        {
            if (_initialized) { return; }
            _initialized = true;

            RegisterConverters();
            RegisterModifiers();
            RegisterProviders();
        }

        private static void RegisterConverters()
        {
            // Register primitives conversions
            ConvertersFactory.Register<string, byte>(byte.Parse, false);
            ConvertersFactory.Register<string, short>(short.Parse, false);
            ConvertersFactory.Register<string, int>(int.Parse, false);
            ConvertersFactory.Register<string, long>(long.Parse, false);
            ConvertersFactory.Register<string, float>(float.Parse, false);
            ConvertersFactory.Register<string, double>(double.Parse, false);
            ConvertersFactory.Register<string, uint>(uint.Parse, false);

            // Please be aware that most of these casts do not throw when an overflow is in place
            ConvertersFactory.Register<float, byte>(f => (byte)f);
            ConvertersFactory.Register<float, short>(f => (short)f);
            ConvertersFactory.Register<float, int>(f => (int)f);
            ConvertersFactory.Register<float, long>(f => (long)f);

            // Please be aware that most of these casts do not throw when an overflow is in place
            ConvertersFactory.Register<double, byte>(f => (byte)f);
            ConvertersFactory.Register<double, short>(f => (short)f);
            ConvertersFactory.Register<double, int>(f => (int)f);
            ConvertersFactory.Register<double, long>(f => (long)f);

            ConvertersFactory.Register<byte, float>(v => v);
            ConvertersFactory.Register<short, float>(v => v);
            ConvertersFactory.Register<int, float>(v => v);
            ConvertersFactory.Register<long, float>(v => v);

            ConvertersFactory.Register<byte, double>(v => v);
            ConvertersFactory.Register<short, double>(v => v);
            ConvertersFactory.Register<int, double>(v => v);
            ConvertersFactory.Register<long, double>(v => v);

            ConvertersFactory.Register<float, double>(v => v);
            ConvertersFactory.Register<double, float>(v => (float)v);

            ConvertersFactory.Register<object, string>(o => o?.ToString());

            // Special Converters
            ConvertersFactory.Register<float, Vector2>(v => new Vector2(v, v));
            ConvertersFactory.Register<float, Vector3>(v => new Vector3(v, v, v));
            ConvertersFactory.Register<float, Vector4>(v => new Vector4(v, v, v, v));
            ConvertersFactory.Register<Vector2, Vector4>(v => v);
            ConvertersFactory.Register<Vector2, Vector3>(v => v);
            ConvertersFactory.Register<Vector3, Vector2>(v => v);
            ConvertersFactory.Register<Vector3, Vector4>(v => v);
            ConvertersFactory.Register<Vector4, Vector2>(v => v);
            ConvertersFactory.Register<Vector4, Vector3>(v => v);
            ConvertersFactory.Register<Vector4, Color>(v => v);
            ConvertersFactory.Register<float, Color>(c => new Color(c, c, c, 1));
            ConvertersFactory.Register<Color, Vector4>(v => v);

            // Register Templates
            ConvertersFactory.RegisterTemplate<FormatStringConverter>();

            // Register Default Types
            FormatStringConverters.RegisterDefaultTypes();
            ListArrayConverters.RegisterDefaultTypes();
        }

        private static void RegisterModifiers()
        {
            ModifiersFactory.Register<AbsoluteValueModifier>();
            ModifiersFactory.Register<NormalizeValueModifier>();
            ModifiersFactory.Register<ClampValueModifier>();
            ModifiersFactory.Register<ModulusValueModifier>();
            ModifiersFactory.Register<OperationModifier>();
            ModifiersFactory.Register<StringFormatModifier>();
            ModifiersFactory.Register<StringConcatModifier>();
            ModifiersFactory.Register<InvertBoolModifier>();
            ModifiersFactory.Register<LogicOperationModifier>();
        }

        private static void RegisterProviders()
        {
            AccessorsFactory.RegisterAccessorProvider(new Accessors.MaterialsAccessorProvider());
        }
    }
}
