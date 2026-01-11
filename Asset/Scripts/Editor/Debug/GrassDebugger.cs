using System.Collections.Generic;
using System.Linq;
using detox3157.ParticleGrass.Chunks;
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
		private static void DrawGrassSurfaceGizmo(GrassSurface target, GizmoType gizmoType)
		{
			DrawChunksGizmo(target, gizmoType);
			DrawRenderChunksGizmo(target, gizmoType);
		}

		private static void DrawChunksGizmo(GrassSurface target, GizmoType gizmoType)
		{
			if (((DebugType)gizmoType & _config.DebugChunkBounds) == 0)
			{
				return;
			}
			
			DrawChunkArrayGizmo(target.GrassChunkDivider.GrassChunks, _config.DebugChunkBoundsColor);
		}
		
		private static void DrawRenderChunksGizmo(GrassSurface target, GizmoType gizmoType)
		{
			if (((DebugType)gizmoType & _config.DebugRenderChunkBounds) == 0)
			{
				return;
			}
			
			var cameras = new List<Camera>();

			if (!string.IsNullOrEmpty(_config.DebugCameraTag))
			{
				var cameraTagGo = GameObject.FindGameObjectsWithTag(_config.DebugCameraTag);

				foreach (var go in cameraTagGo)
				{
					if (go.TryGetComponent<Camera>(out var camera))
					{
						cameras.Add(camera);
					}
				}
			}

			if (cameras.Count == 0)
			{
				cameras.Add(SceneView.currentDrawingSceneView.camera);
			}

			foreach (var renderChunks in cameras.Select(camera => target.GrassChunkDivider.GetRenderChunks(camera)))
			{
				DrawChunkArrayGizmo(renderChunks, _config.DebugRenderChunkBoundsColor);
			}
		}

		private static void DrawChunkArrayGizmo(GrassChunk[] chunks, Color color)
		{
			Gizmos.color = color;
			
			foreach (var chunk in chunks)
			{
				Gizmos.DrawWireCube(chunk.Center, chunk.Size);
			}
		}
	}
}