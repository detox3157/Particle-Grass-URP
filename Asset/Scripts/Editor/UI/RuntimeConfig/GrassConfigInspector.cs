using System;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.RuntimeConfig
{
	public class GrassConfigInspector : ScriptableObjectInspector
	{
		private const string ChunkSizeBinding = "chunkSize";
		private const string ChunkHeightThresholdBinding = "chunkHeightThreshold";
		private const string LoggingBinding = "logging";
		
		public override VisualElement Visualize(SerializedObject serializedObject, Action applyAction)
		{
			var root = new VisualElement();
			
			var chunkSizeInspector = new PropertyFieldInspector(serializedObject.FindProperty(ChunkSizeBinding));
			chunkSizeInspector.AddDefaultValues(new [] {25f, 50f, 75f, 100f}, applyAction);
			
			var chunkHeightThresholdInspector = new PropertyFieldInspector(serializedObject.FindProperty(ChunkHeightThresholdBinding));
			chunkHeightThresholdInspector.AddDefaultValues(new [] {0f, 1f, 3f, 5f}, applyAction);
			
			var loggingInspector = new PropertyFieldInspector(serializedObject.FindProperty(LoggingBinding));
			
			root.Add(chunkSizeInspector);
			root.Add(chunkHeightThresholdInspector);
			root.Add(loggingInspector);
			root.name = $"{serializedObject.targetObject.name}-Inspector";
			return root;
		}
	}
}