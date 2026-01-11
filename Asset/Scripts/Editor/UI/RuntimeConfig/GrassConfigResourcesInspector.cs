using System;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.RuntimeConfig
{
	public class GrassConfigResourcesInspector : ScriptableObjectInspector
	{
		private const string HeightmapUtilsComputeBinding = "heightmapUtilsCompute";
		
		public override VisualElement Visualize(SerializedObject serializedObject, Action applyAction)
		{
			var root = new VisualElement();
			
			AddPropertyFieldInspector(serializedObject, root, HeightmapUtilsComputeBinding);
			
			root.name = $"{serializedObject.targetObject.name}-Inspector";
			return root;
		}
	}
}