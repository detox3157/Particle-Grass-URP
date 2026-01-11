using System;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class ObjectFieldInspector : FieldInspector
	{
		private readonly Type _type;
		
		public ObjectFieldInspector(SerializedProperty property, Type type) : base(property)
		{
			_type = type;
		}

		protected override VisualElement GetField()
		{
			return new ObjectField
			{
				objectType = typeof(Camera),
				name = $"{_property.name}-PropertyField",
				label = "",
				bindingPath = _property.propertyPath,
			};
		}
	}
}