using detox3157.ParticleGrass.Core;
using detox3157.ParticleGrass.Editor.Core;

namespace detox3157.ParticleGrass.Editor.Debug
{
	public static class GrassDebugger
	{
		public static void Initialize()
		{
			
		}

		public static void EditorUpdate()
		{
			if (GrassEditorLifecycle.GrassSimulation == null || GrassEditorLifecycle.GrassSimulation.Surfaces == null)
			{
				return;
			}

			foreach (var surface in GrassEditorLifecycle.GrassSimulation.Surfaces)
			{
				DebugSurface(surface);
			}
		}
		
		private static void DebugSurface(IGrassSurface surface) {
			var selected = UnityEditor.Selection.activeObject == surface.GameObject;
		}
	}
}