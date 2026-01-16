using detox3157.ParticleGrass.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Chunks
{
	public interface IGrassChunkDivider
	{
		GrassChunk[] GrassChunks { get; }
		
		void Setup(Bounds bounds, Heightmap heightmap);

		GrassChunk[] GetRenderChunks(Camera camera);
	}
}