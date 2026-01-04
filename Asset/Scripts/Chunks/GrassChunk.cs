using Unity.Mathematics;

namespace detox3157.ParticleGrass.Chunks
{
	public struct GrassChunk
	{
		public readonly float3 Center;
		public readonly float3 Size;

		public GrassChunk(float3 center, float3 size)
		{
			Center = center;
			Size = size;
		}
	}
}