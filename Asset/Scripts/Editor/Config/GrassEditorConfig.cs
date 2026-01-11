using UnityEngine;

namespace detox3157.ParticleGrass.Editor.Config
{
	public class GrassEditorConfig : ScriptableObject
	{
		private const string DebugChunkBoundsTooltip = "Chunk bounds gizmos";
		private const string DebugChunkBoundsColorTooltip = "Chunk bounds gizmos color.";
		private const string DebugCameraTagTooltip = "Debug render chunks (chunks after culling and subdivision) for cameras with tag. Scene camera if not assigned.";
		private const string DebugRenderChunkBoundsTooltip = "Render chunk (chunks after culling and subdivision) bounds gizmos.";
		private const string DebugRenderChunkBoundsColorTooltip = "Render chunk (chunks after culling and subdivision) bounds gizmos color.";
		
		private const DebugType DebugChunkBoundsDefaultValue = 0;
		private static readonly Color DebugChunkBoundsDefaultColor = new (255f, 255f, 255f, 50f);
		private const string DebugCameraTagDefaultValue = "";
		private const DebugType DebugRenderChunkBoundsDefaultValue = 0;
		private static readonly Color DebugRenderChunkBoundsDefaultColor = new (255f, 255f, 255f, 255f);
		
		[SerializeField, Tooltip(DebugChunkBoundsTooltip)] private DebugType debugChunkBounds = DebugChunkBoundsDefaultValue;
		[SerializeField, Tooltip(DebugChunkBoundsColorTooltip)] private Color debugChunkBoundsColor = DebugChunkBoundsDefaultColor;
		[SerializeField, Tooltip(DebugCameraTagTooltip)] private string debugCameraTag = DebugCameraTagDefaultValue;
		[SerializeField, Tooltip(DebugRenderChunkBoundsTooltip)] private DebugType debugRenderChunkBounds = DebugRenderChunkBoundsDefaultValue;
		[SerializeField, Tooltip(DebugRenderChunkBoundsColorTooltip)] private Color debugRenderChunkBoundsColor = DebugRenderChunkBoundsDefaultColor;
		
		public DebugType DebugChunkBounds => debugChunkBounds;
		public Color DebugChunkBoundsColor => debugChunkBoundsColor;
		public string DebugCameraTag => debugCameraTag;
		public DebugType DebugRenderChunkBounds => debugRenderChunkBounds;
		public Color DebugRenderChunkBoundsColor => debugRenderChunkBoundsColor;
	}
}