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
		private const string SubdivisionDistancesBinding = "subdivisionDistances";
		private const string LoggingBinding = "logging";
		
		private static readonly float[] ChunkSizeDefaultValues = {25f, 50f, 75f, 100f};
		private static readonly float[] ChunkHeightThresholdDefaultValues = {0f, 1f, 3f, 5f};
		
		public override VisualElement Visualize(SerializedObject serializedObject, Action applyAction)
		{
			var root = new VisualElement();
			
			AddPropertyFieldInspector(serializedObject, root, ChunkSizeBinding, ChunkSizeDefaultValues, applyAction);
			AddPropertyFieldInspector(serializedObject, root, ChunkHeightThresholdBinding, ChunkHeightThresholdDefaultValues, applyAction);
			AddPropertyFieldInspector(serializedObject, root, SubdivisionDistancesBinding);
			AddPropertyFieldInspector(serializedObject, root, LoggingBinding);
			AddPropertyFieldInspector(serializedObject, root, "heightmapUtilsCompute");
			
			
			root.name = $"{serializedObject.targetObject.name}-Inspector";
			return root;
		}
	}
}