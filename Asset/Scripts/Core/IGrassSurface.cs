using detox3157.ParticleGrass.Chunks;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	public interface IGrassSurface
	{
		RTHandle Heightmap { get; }
		
		Bounds Bounds { get; }
		
		Transform Transform { get; }

		void Initialize(IGrassChunkDivider grassChunkDivider);

		void Deinitialize();
	}
}