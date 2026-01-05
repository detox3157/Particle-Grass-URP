using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class GrassEditorToolTab : IDisposable
	{
		public readonly GrassEditorToolTabButton Button;
		public readonly VisualElement Content;
		
		private bool _active;

		public GrassEditorToolTab(IScriptableObjectInspector inspector, SerializedObject serializedObject, Action<GrassEditorToolTab> onActivatedAction)
		{
			Button = new GrassEditorToolTabButton(serializedObject.targetObject.name, () => onActivatedAction.Invoke(this));
			
			Content = inspector.Visualize(serializedObject, () => serializedObject.ApplyModifiedProperties());
			Content.Bind(serializedObject);
			Content.style.display = DisplayStyle.None;
		}

		public void SetActive(bool active)
		{
			_active = active;
			
			Content.style.display = _active ? DisplayStyle.Flex : DisplayStyle.None;
			Button.SetActive(_active);
		}

		public void Dispose()
		{
			Button?.Dispose();
		}
	}
}