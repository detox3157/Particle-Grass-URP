using System;
using System.Collections.Generic;
using System.Linq;
using detox3157.ParticleGrass.Compute;
using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Core;
using Unity.Mathematics;
using UnityEngine;
using static Unity.Mathematics.math;

namespace detox3157.ParticleGrass.Chunks
{
	public class GrassChunkDivider : IGrassChunkDivider
	{
		private readonly GrassConfig _config;
		
		private int2 _chunksResolution;
		private float3 _chunkSize;
		private float3 _boundsOffset;
		private Heightmap _heightmap;
		private float2[] _chunksMinMax;
		
		public GrassChunk[] GrassChunks { get; private set; }

		public GrassChunkDivider(GrassConfig config)
		{
			_config = config;
			GrassChunks = Array.Empty<GrassChunk>();
		}
		
		public void Setup(Bounds bounds, Heightmap heightmap)
		{
			_heightmap = heightmap;
			_boundsOffset = bounds.min;
			
			_chunksResolution = int2(
				Mathf.CeilToInt(bounds.size.x / _config.ChunkSize), 
				Mathf.CeilToInt(bounds.size.z / _config.ChunkSize)
			);

			_chunkSize = float3(
				bounds.size.x / _chunksResolution.x,
				bounds.size.y + _config.ChunkHeightThreshold,
				bounds.size.z / _chunksResolution.y
			);
            
			GrassChunks = new GrassChunk[_chunksResolution.x * _chunksResolution.y];

			GetChunkMinMaxHeights();
			FillChunks();
		}

		public GrassChunk[] GetRenderChunks(Camera camera)
		{
			var cameraPosition = camera.transform.position;
			var subdivisionDistances = GetSortedSubdivisionDistances(_config);
			
			var chunkPosition = GetChunkPosition(cameraPosition, _boundsOffset, _chunkSize);
			var frustumPlanes = GeometryUtility.CalculateFrustumPlanes(camera);
			var chunks = GetChunksInChunkRange(chunkPosition, GetChunkRange(_config.RenderDistance, _chunkSize));
			
			DistanceCullChunks(ref chunks, cameraPosition, _config.RenderDistance);

			foreach (var distance in subdivisionDistances)
			{
				SubdivideGrassChunks(ref chunks, cameraPosition, distance);
			}

			FrustumCullChunks(ref chunks, frustumPlanes);
            
			return chunks.ToArray();
		}

		private void GetChunkMinMaxHeights()
		{
			var chunkResolution = (float2) _heightmap.Resolution / _chunksResolution;

			var heightmapUtils = ComputeShaders.Instance;
			var minMaxPerChunkKernelData = new MinMaxPerChunkKernelData(_heightmap.Texture, _heightmap.Resolution, chunkResolution, _chunksResolution);
			_chunksMinMax = heightmapUtils.CalculateMinMaxPerChunk(minMaxPerChunkKernelData);
		}

		private void FillChunks()
		{
			var chunksX = _chunksResolution.x;
			var chunksZ = _chunksResolution.y;

			for (var x = 0; x < chunksX; x++)
			{
				for (var z = 0; z < chunksZ; z++)
				{
					var minMax = _chunksMinMax[x * chunksZ + z];
					var size = new float3(_chunkSize.x, (minMax.y - minMax.x) * _heightmap.MaxHeight + _config.ChunkHeightThreshold, _chunkSize.z);
					
					var center = new float3(
						(x + 0.5f) * _chunkSize.x,
						minMax.x * _heightmap.MaxHeight + size.y * 0.5f,
						(z + 0.5f) * _chunkSize.z
					) + _boundsOffset;
                    
					GrassChunks[x * chunksZ + z] = new GrassChunk(center, size);
				}
			}
		}
		
		private List<GrassChunk> GetChunksInChunkRange(int2 chunkPosition, int2 chunkRange)
		{
			var rangeMin = int2(chunkPosition.x - chunkRange.x, chunkPosition.y - chunkRange.y);
			var rangeMax = int2(chunkPosition.x + chunkRange.x, chunkPosition.y + chunkRange.y);

			rangeMin.x = max(rangeMin.x, 0);
			rangeMin.y = max(rangeMin.y, 0);
			rangeMax.x = min(rangeMax.x, _chunksResolution.x - 1);
			rangeMax.y = min(rangeMax.y, _chunksResolution.y - 1);

			var result = new List<GrassChunk>(max(0, (rangeMax.x - rangeMin.y) * (rangeMax.y - rangeMin.y)));
            
			for (var x = rangeMin.x; x <= rangeMax.x; x++)
			{
				for (var y = rangeMin.y; y <= rangeMax.y; y++)
				{
					result.Add(GrassChunks[x * _chunksResolution.y + y]);
				}
			}

			return result;
		}
		
		private static void SubdivideGrassChunks(ref List<GrassChunk> chunks, float3 point, float subdivisionDistance)
		{
			var count = chunks.Count;
            
			for (var chunkId = 0; chunkId < count; chunkId++)
			{
				var chunk = chunks[chunkId];

				if (DistanceToChunk(point, chunk) > subdivisionDistance)
				{
					continue;
				}

				var subdivisionResult = chunk.Subdivide();
				chunks[chunkId] = subdivisionResult[0];
                    
				for (var i = 1; i < subdivisionResult.Length; i++)
				{
					chunks.Add(subdivisionResult[i]);
				}
			}
		}

		private static float[] GetSortedSubdivisionDistances(GrassConfig config)
		{
			var subdivisionDistances = config.SubdivisionDistances;
			Array.Sort(subdivisionDistances, (a, b) => a < b? 1 : -1);
			return subdivisionDistances;
		}

		private static int2 GetChunkRange(float renderDistance, float3 chunkSize)
		{
			return int2(Mathf.CeilToInt(renderDistance / chunkSize.x), Mathf.CeilToInt(renderDistance / chunkSize.z));
		}
		
		private static int2 GetChunkPosition(float3 position, float3 boundsOffset, float3 chunkSize)
		{
			return new int2(new float2(position.x - boundsOffset.x, position.z - boundsOffset.z) / chunkSize.xz);
		}
		
		private static void FrustumCullChunks(ref List<GrassChunk> chunks, Plane[] frustumPlanes)
		{
			chunks = chunks.Where(chunk => GeometryUtility.TestPlanesAABB(frustumPlanes, new Bounds(chunk.Center, chunk.Size))).ToList();
		}

		private static void DistanceCullChunks(ref List<GrassChunk> chunks, float3 position, float renderDistance)
		{
			chunks = chunks.Where(chunk => DistanceToChunk(position, chunk) < renderDistance).ToList();
		}

		private static float DistanceToChunk(float3 position, GrassChunk chunk)
		{
			var closestPoint = (float3) new Bounds(chunk.Center, chunk.Size).ClosestPoint(position);
			return distance(closestPoint.xz, position.xz);
		}
	}
}