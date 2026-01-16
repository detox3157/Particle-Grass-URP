using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	public readonly struct Heightmap : IDisposable
	{
		public readonly RTHandle Texture;
		public readonly int2 Resolution;
		public readonly float MaxHeight;

		public Heightmap(RTHandle texture, int2 resolution, float maxHeight)
		{
			Texture = texture;
			Resolution = resolution;
			MaxHeight = maxHeight;
		}

		public Heightmap(RenderTexture texture, float maxHeight)
		{
			Texture = RTHandles.Alloc(texture);
			Resolution = new int2(texture.width, texture.height);
			MaxHeight = maxHeight;
		}

		public Heightmap(TerrainData terrainData)
		{
			var texture = terrainData.heightmapTexture;
			Texture = RTHandles.Alloc(texture);
			Resolution = new int2(texture.width, texture.height);
			MaxHeight = terrainData.size.y * 2f;
		}

		public void Dispose()
		{
			Texture?.Release();
		}
	}
}