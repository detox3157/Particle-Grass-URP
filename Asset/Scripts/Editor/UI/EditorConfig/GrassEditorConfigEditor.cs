using detox3157.ParticleGrass.Editor.Config;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;

namespace detox3157.ParticleGrass.Editor.UI.EditorConfig
{
	[CustomEditor(typeof(GrassEditorConfig))]
	public class GrassEditorConfigEditor : ScriptableObjectEditor
	{
		protected override IScriptableObjectInspector Inspector => new GrassEditorConfigInspector();
	}
}