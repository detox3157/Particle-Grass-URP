using UnityEngine;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public abstract class ScriptableObjectEditor : UnityEditor.Editor
	{
		[SerializeField] private VisualTreeAsset xml;
		
		protected abstract IScriptableObjectInspector Inspector { get; }

		private void ApplyProperties()
		{
			serializedObject.ApplyModifiedProperties();	
		}
        
		public override VisualElement CreateInspectorGUI()
		{
			var root = new VisualElement();
            
			xml.CloneTree(root);
			root.Add(Inspector.Visualize(serializedObject, ApplyProperties));
            
			return root;
		}
	}
}