using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public interface IScriptableObjectInspector
	{
		VisualElement Visualize(SerializedObject serializedObject, Action applyAction);
	}
}