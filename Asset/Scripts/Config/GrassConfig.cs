using UnityEngine;

namespace detox3157.ParticleGrass.Config
{
	public class GrassConfig : ScriptableObject
	{
		private const float MinChunkSize = 10f;
		private const float MaxChunkSize = 1000f;
		private const float MinChunkHeightThreshold = 0f;
		private const float MaxChunkHeightThreshold = 10f;
		
		[SerializeField] private float chunkSize = 50f;
		[SerializeField] private float chunkHeightThreshold = 5f;
		[SerializeField] private bool logging = true;

		public float ChunkSize
		{
			get => chunkSize;
			set => chunkSize = Mathf.Clamp(value, MinChunkSize, MaxChunkSize);
		}
		
		public float ChunkHeightThreshold
		{
			get => chunkHeightThreshold;
			set => chunkHeightThreshold = Mathf.Clamp(value, MinChunkHeightThreshold, MaxChunkHeightThreshold);
		}
		
		public bool Logging => logging;

#if UNITY_EDITOR
		private void OnValidate()
		{
			chunkSize = Mathf.Clamp(chunkSize, MinChunkSize, MaxChunkSize);
			chunkHeightThreshold = Mathf.Clamp(chunkSize, MinChunkHeightThreshold, MaxChunkHeightThreshold);
		}
#endif
	}
}