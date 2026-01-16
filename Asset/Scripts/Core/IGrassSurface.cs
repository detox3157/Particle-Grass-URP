using detox3157.ParticleGrass.Chunks;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	public interface IGrassSurface
	{
		IGrassChunkDivider GrassChunkDivider { get; }
		
		Heightmap Heightmap { get; }
		
		Bounds Bounds { get; }
		
		Transform Transform { get; }
		
		GameObject GameObject { get; }

		void Initialize(IGrassChunkDivider grassChunkDivider);

		void Deinitialize();
	}
}