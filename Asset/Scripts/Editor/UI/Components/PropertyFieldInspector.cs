using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class PropertyFieldInspector : FieldInspector
	{
		private const string DefaultValueButtonsClassName = "default-value-buttons";
		private const string DefaultValueButtonClassName = "default-value-button";

		public PropertyFieldInspector(SerializedProperty property) : base(property)
		{
		}
		
		protected override VisualElement GetField()
		{
			return new PropertyField(_property)
			{
				name = $"{_property.name}-PropertyField",
				label = "",
				bindingPath = _property.propertyPath,
			};
		}

		public void AddDefaultValues<T>(T[] values, Action onValueChanged)
		{
			var buttonsContainer = new VisualElement
			{
				name = $"{_property.name}-DefaultValueButtons",
			};
			
			buttonsContainer.AddToClassList(DefaultValueButtonsClassName);
			
			foreach (var defaultValue in values)
			{
				var valueButton = new Button
				{
					name = $"{_property.name}-DefaultValueButton-{defaultValue}",
					text = defaultValue?.ToString() ?? "null"
				};
                
				valueButton.clicked += () =>
				{
					_property.boxedValue = defaultValue;
					onValueChanged.Invoke();
				};
                
				valueButton.AddToClassList(DefaultValueButtonClassName);
				buttonsContainer.Add(valueButton);
			}
			
			_valuesContainer.Add(buttonsContainer);
		}
	}
}