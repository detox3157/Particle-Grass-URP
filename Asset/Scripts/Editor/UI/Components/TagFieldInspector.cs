using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class TagFieldInspector : FieldInspector
	{
		public TagFieldInspector(SerializedProperty property) : base(property)
		{
		}

		protected override VisualElement GetField()
		{
			return new TagField
			{
				value = _property.stringValue,
				name = $"{_property.name}-TagField",
				label = "",
				bindingPath = _property.propertyPath,
			};
		}
	}
}