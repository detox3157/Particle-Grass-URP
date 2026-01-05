using UnityEngine;

namespace detox3157.ParticleGrass.Editor.Config
{
	public class GrassEditorConfig : ScriptableObject
	{
		private const DebugType DebugChunkBoundsDefaultValue = DebugType.Selected;
		private const string DebugChunkBoundsTooltip = "Chunk bounds gizmos (Always / When surface selected / Never)";
		
		[SerializeField, Tooltip(DebugChunkBoundsTooltip)] private DebugType debugChunkBounds = DebugChunkBoundsDefaultValue;
		
		public DebugType DebugChunkBounds => debugChunkBounds;
	}
}