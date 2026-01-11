using UnityEngine;

namespace detox3157.ParticleGrass.Chunks
{
	public interface IGrassChunkDivider
	{
		GrassChunk[] GrassChunks { get; }
		
		void SetupWithBounds(Bounds bounds);

		GrassChunk[] GetRenderChunks(Camera camera);
	}
}