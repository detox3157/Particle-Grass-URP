using Unity.Mathematics;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Compute
{
	public class MinMaxPerChunkKernelData
	{
		public readonly RTHandle HeightmapTexture;
		
		public readonly int2 HeightmapResolution;
		
		public readonly float2 ChunkResolution;
		
		public readonly int2 ChunksResolution;

		public MinMaxPerChunkKernelData(RTHandle heightmapTexture, int2 heightmapResolution, float2 chunkResolution, int2 chunksResolution)
		{
			HeightmapTexture = heightmapTexture;
			ChunkResolution = chunkResolution;
			ChunksResolution = chunksResolution;
			HeightmapResolution = heightmapResolution;
		}
	}
}