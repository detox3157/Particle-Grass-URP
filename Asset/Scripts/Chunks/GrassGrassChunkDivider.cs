using System;
using detox3157.ParticleGrass.Config;
using Unity.Mathematics;
using UnityEngine;

namespace detox3157.ParticleGrass.Chunks
{
	public class GrassGrassChunkDivider : IGrassChunkDivider
	{
		private readonly GrassConfig _config;
		
		private int2 _chunksResolution;
		private float3 _chunkSize;
		
		public GrassChunk[] GrassChunks { get; private set; }

		public GrassGrassChunkDivider(GrassConfig config)
		{
			_config = config;
			GrassChunks = Array.Empty<GrassChunk>();
		}
		
		public void SetupWithBounds(Bounds bounds)
		{
			_chunksResolution = new int2(
				Mathf.CeilToInt(bounds.size.x / _config.ChunkSize), 
				Mathf.CeilToInt(bounds.size.z / _config.ChunkSize)
			);

			_chunkSize = new float3(
				bounds.size.x / _chunksResolution.x,
				_config.ChunkHeightThreshold,
				bounds.size.z / _chunksResolution.y
			);
            
			GrassChunks = new GrassChunk[_chunksResolution.x * _chunksResolution.y];

			FillChunks(new float3(bounds.min.x, 0f, bounds.min.z));
		}
		
		private void FillChunks(float3 offset)
		{
			var chunksX = _chunksResolution.x;
			var chunksZ = _chunksResolution.y;

			for (var x = 0; x < chunksX; x++)
			{
				for (var z = 0; z < chunksZ; z++)
				{
					var center = new float3(
						(x + 0.5f) * _chunkSize.x,
						0,
						(z + 0.5f) * _chunkSize.z
					) + offset;
                    
					GrassChunks[x * chunksZ + z] = new GrassChunk(center, _chunkSize);
				}
			}
		}
	}
}