using UnityEngine;

namespace detox3157.ParticleGrass.Config
{
	public class GrassConfig : ScriptableObject
	{
		private const string ChunkSizeTooltip = "When surface is subdivided into chunks, this value will be the maximum horizontal size of chunk.";
		private const float MinChunkSize = 10f;
		
		private const string ChunkHeightThresholdTooltip = "When surface is subdivided into chunks, this value will be the minimum height of chunk.";
		private const float MinChunkHeightThreshold = 0f;
		
		[SerializeField, Min(MinChunkSize), Tooltip(ChunkSizeTooltip)] private float chunkSize = 50f;
		[SerializeField, Min(MinChunkHeightThreshold), Tooltip(ChunkHeightThresholdTooltip)] private float chunkHeightThreshold = 5f;
		[SerializeField] private bool logging = true;

		public float ChunkSize
		{
			get => chunkSize;
			set => chunkSize = Mathf.Max(value, MinChunkSize);
		}
		
		public float ChunkHeightThreshold
		{
			get => chunkHeightThreshold;
			set => chunkHeightThreshold = Mathf.Max(value, MinChunkHeightThreshold);
		}
		
		public bool Logging => logging;
	}
}