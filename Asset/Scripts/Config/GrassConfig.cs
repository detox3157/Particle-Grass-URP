using System;
using UnityEngine;

namespace detox3157.ParticleGrass.Config
{
	public partial class GrassConfig : ScriptableObject
	{
		#region Constants
		
		private const string ChunkSizeTooltip = "When surface is subdivided into chunks, this value will be the maximum horizontal size of chunk.";
		private const string ChunkHeightThresholdTooltip = "When surface is subdivided into chunks, this value will be the minimum height of chunk.";
		private const string SubdivisionDistancesTooltip = "Distances (in meters) from camera to unsubdivided chunk, where chunks get subdivided";
		private const string RenderDistanceTooltip = "Distance (in meters) from player to grass blade, where grass is rendered.";
		
		private const float DefaultChunkSize = 50f;
		private const float DefaultChunkHeightThreshold = 5f;
		private static readonly float[] DefaultSubdivisionDistances = { 125f, 75f, 40f };
		private const float DefaultRenderDistance = 250f;
		private const bool DefaultLogging = true;
		
		private const float MinChunkSize = 10f;
		private const float MinChunkHeightThreshold = 0f;
		private const float MinRenderDistance = 0f;
		
		#endregion
		
		#region Serialize Fields
		
		[SerializeField, Min(MinChunkSize), Tooltip(ChunkSizeTooltip)] private float chunkSize = DefaultChunkSize;
		[SerializeField, Min(MinChunkHeightThreshold), Tooltip(ChunkHeightThresholdTooltip)] private float chunkHeightThreshold = DefaultChunkHeightThreshold;
		[SerializeField, Tooltip(SubdivisionDistancesTooltip)] private float[] subdivisionDistances = DefaultSubdivisionDistances;
		[SerializeField, Min(MinRenderDistance), Tooltip(RenderDistanceTooltip)] private float renderDistance = DefaultRenderDistance;
		[SerializeField] private bool logging = DefaultLogging;
		[SerializeField] private ComputeShader heightmapUtilsCompute;
		
		#endregion
		
		#region Public Interface
		
		public static event Action OnConfigChunkSettingsChanged;

		public float ChunkSize
		{
			get => chunkSize;
			set
			{
				ValidateOutOfRange(value, nameof(value), value >= MinChunkSize,
					$"Can not be less than {MinChunkSize}");
				chunkSize = value;
				OnConfigChunkSettingsChanged?.Invoke();
			}
		}

		public float ChunkHeightThreshold
		{
			get => chunkHeightThreshold;
			set
			{
				ValidateOutOfRange(value, nameof(value), value >= MinChunkHeightThreshold,
					$"Can not be less than {MinChunkHeightThreshold}");
				chunkHeightThreshold = value;
				OnConfigChunkSettingsChanged?.Invoke();
			}
		}

		public float RenderDistance
		{
			get => renderDistance;
			set
			{
				ValidateOutOfRange(value, nameof(value), value >= MinRenderDistance,
					$"Can not be less than {MinRenderDistance}");
				renderDistance = value;
			}
		}
		
		public float[] SubdivisionDistances => subdivisionDistances;

		public bool Logging => logging;

		public ComputeShader HeightmapUtilsCompute => heightmapUtilsCompute;
		
		#endregion
		
		#region Validati

		private static void ValidateOutOfRange<T>(T value, string nameOfValue, bool ok, string message = "")
		{
			if (!ok)
			{
				throw new ArgumentOutOfRangeException(nameOfValue, value, message);
			}
		}
		
		#endregion
	}
}