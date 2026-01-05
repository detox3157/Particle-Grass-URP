using System;
using UnityEngine;

namespace detox3157.ParticleGrass.Config
{
	public class GrassConfig : ScriptableObject
	{
		private const string ChunkSizeTooltip = "When surface is subdivided into chunks, this value will be the maximum horizontal size of chunk.";
		private const float MinChunkSize = 10f;
		
		private const string ChunkHeightThresholdTooltip = "When surface is subdivided into chunks, this value will be the minimum height of chunk.";
		private const float MinChunkHeightThreshold = 0f;

		public static event Action OnConfigChunkSettingsChanged;
		
		[SerializeField, Min(MinChunkSize), Tooltip(ChunkSizeTooltip)] private float chunkSize = 50f;
		[SerializeField, Min(MinChunkHeightThreshold), Tooltip(ChunkHeightThresholdTooltip)] private float chunkHeightThreshold = 5f;
		[SerializeField] private bool logging = true;

		public float ChunkSize
		{
			get => chunkSize;
			set
			{
				chunkSize = Mathf.Max(value, MinChunkSize);
				OnConfigChunkSettingsChanged?.Invoke();
			}
		}

		public float ChunkHeightThreshold
		{
			get => chunkHeightThreshold;
			set
			{
				chunkHeightThreshold = Mathf.Max(value, MinChunkHeightThreshold);
				OnConfigChunkSettingsChanged?.Invoke();
			}
		}

		public bool Logging => logging;
		
#if UNITY_EDITOR
		private void OnValidate()
		{
			OnConfigChunkSettingsChanged?.Invoke();
		}
#endif
	}
}