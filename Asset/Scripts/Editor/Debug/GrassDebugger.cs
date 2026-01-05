using detox3157.ParticleGrass.Core;
using detox3157.ParticleGrass.Editor.Config;
using UnityEditor;
using UnityEngine;

namespace detox3157.ParticleGrass.Editor.Debug
{
	public static class GrassDebugger
	{
		private const string GrassEditorConfigGuid = "d213d13e0515543edb9b50547354fcce";
		
		private static GrassEditorConfig _config;

		public static void Initialize()
		{
			_config = AssetDatabase.LoadAssetAtPath<GrassEditorConfig>(AssetDatabase.GUIDToAssetPath(GrassEditorConfigGuid));
		}

		[DrawGizmo(GizmoType.Active | GizmoType.Selected | GizmoType.NonSelected)]
		private static void DrawMyComponentGizmo(GrassSurface target, GizmoType gizmoType)
		{
			if (((DebugType)gizmoType & _config.DebugChunkBounds) == 0)
			{
				return;
			}
			
			Gizmos.color = Color.white;
			
			foreach (var chunk in target.GrassChunkDivider.GrassChunks)
			{
				Gizmos.DrawWireCube(chunk.Center, chunk.Size);
			}
		}
	}
}