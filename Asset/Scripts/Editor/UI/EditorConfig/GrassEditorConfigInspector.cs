using System;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.EditorConfig
{
	public class GrassEditorConfigInspector : ScriptableObjectInspector
	{
		private const string DebugChunkBoundsBinding = "debugChunkBounds";
		private const string DebugChunkBoundsColorBinding = "debugChunkBoundsColor";
		private const string DebugCameraTagBinding = "debugCameraTag";
		private const string DebugRenderChunkBoundsBinding = "debugRenderChunkBounds";
		private const string DebugRenderChunkBoundsColorBinding = "debugRenderChunkBoundsColor";
		
		public override VisualElement Visualize(SerializedObject serializedObject, Action applyAction)
		{
			var root = new VisualElement();
			
			AddPropertyFieldInspector(serializedObject, root, DebugChunkBoundsBinding);
			AddPropertyFieldInspector(serializedObject, root, DebugChunkBoundsColorBinding);
			AddPropertyFieldInspector(serializedObject, root, DebugCameraTagBinding);
			AddPropertyFieldInspector(serializedObject, root, DebugRenderChunkBoundsBinding);
			AddPropertyFieldInspector(serializedObject, root, DebugRenderChunkBoundsColorBinding);
			
			root.name = $"{serializedObject.targetObject.name}-Inspector";
			return root;
		}
	}
}