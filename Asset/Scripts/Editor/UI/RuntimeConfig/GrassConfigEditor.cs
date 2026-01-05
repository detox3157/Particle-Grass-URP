using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Editor.UI.Components;
using UnityEditor;

namespace detox3157.ParticleGrass.Editor.UI.RuntimeConfig
{
	[CustomEditor(typeof(GrassConfig))]
	public class GrassConfigEditor : ScriptableObjectEditor
	{
		protected override IScriptableObjectInspector Inspector => new GrassConfigInspector();
	}
}