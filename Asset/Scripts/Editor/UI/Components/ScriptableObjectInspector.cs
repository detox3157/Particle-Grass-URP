using System;
using detox3157.ParticleGrass.Editor.Config;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public abstract class ScriptableObjectInspector : IScriptableObjectInspector
	{
		public abstract VisualElement Visualize(SerializedObject serializedObject, Action applyAction);

		protected static void AddPropertyFieldInspector(SerializedObject serializedObject, VisualElement root, string binding)
		{
			var property = serializedObject.FindProperty(binding);
			
			if (IsTagProperty(property))
			{
				root.Add(new TagFieldInspector(property));
			}
			else
			{
				root.Add(new PropertyFieldInspector(property));
			}
		}

		protected static void AddPropertyFieldInspector<T>(SerializedObject serializedObject, VisualElement root, string binding, T[] defaultValues, Action applyAction)
		{
			var inspector = new PropertyFieldInspector(serializedObject.FindProperty(binding));
			inspector.AddDefaultValues(defaultValues, applyAction);
			root.Add(inspector);
		}

		private static bool IsTagProperty(SerializedProperty property)
		{
			return property.propertyType == SerializedPropertyType.String &&
			       (property.name.Contains("Tag", StringComparison.OrdinalIgnoreCase) ||
			        property.name.EndsWith("tag", StringComparison.OrdinalIgnoreCase));
		}
	}
}