using Unity.Mathematics;

namespace detox3157.ParticleGrass.Chunks
{
	public static class GrassChunkExtensions
	{
		internal static GrassChunk[] Subdivide(this GrassChunk chunk)
		{
			var result = new GrassChunk[4];

			var offsetX = new float3(chunk.Size.x * 0.25f, 0, 0);
			var offsetZ = new float3(0, 0 , chunk.Size.z * 0.25f);
            
			var newSize = new float3(chunk.Size.x * 0.5f, chunk.Size.y, chunk.Size.z * 0.5f);

			for (var x = 0; x <= 1; x++)
			{
				for (var y = 0; y <= 1; y++)
				{
					var center = chunk.Center + offsetX * (x > 0 ? 1 : -1) + offsetZ * (y > 0 ? 1 : -1);
					result[x * 2 + y] = new GrassChunk(center, newSize);
				}
			}

			return result;
		}
	}
}