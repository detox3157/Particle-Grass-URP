using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public abstract class FieldInspector : VisualElement
	{
		private const string RootClassName = "input-labeled-field";
		private const string ValuesContainerClassName = "property-field-values";
		private const string LabelClassName = "value-label";
		private const string PropertyFieldClassName = "property-field";
		
		protected readonly SerializedProperty _property;
		
		protected VisualElement _valuesContainer;
		protected Label _label;
		protected VisualElement _field;
		
		protected FieldInspector(SerializedProperty property)
		{
			_property = property;
			
			name = $"{_property.name}-Inspector";
			tooltip = _property.tooltip;
			AddToClassList(RootClassName);

			AddLabel();
			AddValues();
		}

		protected abstract VisualElement GetField();
		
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

			_field = GetField();
            
			_field.AddToClassList(PropertyFieldClassName);
			_valuesContainer.Add(_field);
		}
	}
}