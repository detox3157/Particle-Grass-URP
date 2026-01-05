using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public abstract class ScriptableObjectInspector : IScriptableObjectInspector
	{
		public abstract VisualElement Visualize(SerializedObject serializedObject, Action applyAction);
	}
}