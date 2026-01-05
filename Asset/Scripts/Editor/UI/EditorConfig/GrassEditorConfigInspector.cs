using System;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.EditorConfig
{
	public class GrassEditorConfigInspector : ScriptableObjectInspector
	{
		private const string DebugChunkBoundsBinding = "debugChunkBounds";
		
		public override VisualElement Visualize(SerializedObject serializedObject, Action applyAction)
		{
			var root = new VisualElement();
			
			var debugChunkBoundsInspector = new PropertyFieldInspector(serializedObject.FindProperty(DebugChunkBoundsBinding));
			
			root.Add(debugChunkBoundsInspector);
			root.name = $"{serializedObject.targetObject.name}-Inspector";
			return root;
		}
	}
}