using Postica.BindingSystem.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Postica.BindingSystem
{
    [InitializeOnLoad]
    class BindingSystemEditorInit
    {
        private static bool _initialized;

        [UnityEditor.Callbacks.DidReloadScripts]
        [InitializeOnLoadMethod]
        static void Init()
        {
            if (_initialized) { return; }

            _initialized = true;

            RegisterReflectionFilters();
        }

        private static void RegisterReflectionFilters()
        {
            // Hide Unity hidden types
            ReflectionFactory.HideTypeTreeOfRoot<string>(Hide.InternalsOnly);
            ReflectionFactory.HideTypeTreeOfRoot<Matrix4x4>(Hide.InternalsOnly);
            //ReflectionFactory.HideTypeTreeOfRoot<Scene>(Hide.InternalsOnly);

            // Hide special members
            ReflectionFactory.HideMemberOf<Vector4>(v => v.normalized, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Vector3>(v => v.normalized, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Vector2>(v => v.normalized, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Color>(v => v.linear, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Color>(v => v.gamma, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Transform>(v => v.root, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Transform>(v => v.parent, Hide.ShowOnlyOnce);
            ReflectionFactory.HideMemberOf<Scene>(v => v.isDirty, Hide.Completely);
            ReflectionFactory.HideMemberOf<Scene>(v => v.isSubScene, Hide.Completely);
            ReflectionFactory.HideMemberOf<Scene>(v => v.buildIndex, Hide.Completely);
            ReflectionFactory.HideMemberOf<Scene>(v => v.handle, Hide.Completely);

            // Hide redundant members
            ReflectionFactory.HideMemberOf<GameObject>(v => v.transform, Hide.Completely);
            ReflectionFactory.HideMemberOf<GameObject>(v => v.gameObject, Hide.Completely);
            ReflectionFactory.HideMemberOf<Component>(v => v.gameObject, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<Component>(v => v.transform, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<Component>(v => v.hideFlags, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<Component>(v => v.name, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<Component>(v => v.tag, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<MonoBehaviour>(v => v.useGUILayout, Hide.Completely, true);
            ReflectionFactory.HideMemberOf<MonoBehaviour>(v => v.runInEditMode, Hide.Completely, true);
        }
    }
}
