#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	[CustomEditor(typeof(MMF_Player))]
	public class CustomMMF_PlayerEditor : OdinEditor { }
	
}
#endif