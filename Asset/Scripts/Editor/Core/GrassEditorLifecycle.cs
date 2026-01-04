using detox3157.ParticleGrass.Editor.Debug;
using UnityEditor;

namespace detox3157.ParticleGrass.Editor.Core
{
	[InitializeOnLoad]
	public static class GrassEditorLifecycle {
		
		static GrassEditorLifecycle()
		{
			EditorApplication.update += EditorUpdate;

			EditorInitialize();
		}

		private static void EditorInitialize()
		{
			GrassDebugger.Initialize();
		}

		private static void EditorUpdate()
		{
			
		}
	}
}