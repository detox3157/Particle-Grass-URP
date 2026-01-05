using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class PropertyFieldInspector : VisualElement
	{
		private const string RootClassName = "input-labeled-field";
		private const string ValuesContainerClassName = "property-field-values";
		private const string LabelClassName = "value-label";
		private const string PropertyFieldClassName = "property-field";
		private const string DefaultValueButtonsClassName = "default-value-buttons";
		private const string DefaultValueButtonClassName = "default-value-button";
		
		private readonly SerializedProperty _property;
		
		private VisualElement _valuesContainer;
		private Label _label;
		private PropertyField _propertyField;
		
		public PropertyFieldInspector(SerializedProperty property)
		{
			_property = property;
			
			name = $"{_property.name}-Inspector";
			tooltip = _property.tooltip;
			AddToClassList(RootClassName);

			AddLabel();
			AddValues();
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

		private void AddLabel()
		{
			_label = new Label(_property.displayName)
			{
				name = $"{_property.name}-Label"
			};
            
			_label.AddToClassList(LabelClassName);
			Add(_label);
		}

		private void AddValues()
		{
			_valuesContainer = new VisualElement
			{
				name = $"{_property.name}-Values"
			};
            
			_valuesContainer.AddToClassList(ValuesContainerClassName);
			Add(_valuesContainer);
			
			_propertyField = new PropertyField(_property)
			{
				name = $"{_property.name}-PropertyField",
				label = "",
				bindingPath = _property.propertyPath,
			};
            
			_propertyField.AddToClassList(PropertyFieldClassName);
			_valuesContainer.Add(_propertyField);
		}
	}
}