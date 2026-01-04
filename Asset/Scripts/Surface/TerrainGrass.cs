using detox3157.ParticleGrass.Chunks;
using detox3157.ParticleGrass.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Surface
{
	[RequireComponent(typeof(Terrain))]
	public class TerrainGrass : GrassSurface
	{
		[SerializeField] private Terrain terrain;
		
		private Bounds _bounds;
		private RTHandle _heightmap;
		private TerrainData _terrainData;

		public override RTHandle Heightmap => _heightmap;
		public override Bounds Bounds => _bounds;
		
		public override void Initialize(IGrassChunkDivider grassChunkDivider)
		{
			_terrainData = terrain.terrainData;
            
			RecalculateBounds();
			ReallocateHeightmap();
            
			base.Initialize(grassChunkDivider);
		}
		
		public override void Deinitialize()
		{
			_heightmap?.Release();
            
			base.Deinitialize();
		}
		
		private void RecalculateBounds()
		{
			_bounds = new Bounds(Transform.position, _terrainData.size);
		}
		
		private void ReallocateHeightmap()
		{
			_heightmap?.Release();
			_heightmap = RTHandles.Alloc(_terrainData.heightmapTexture);
		}
		
#if UNITY_EDITOR
        
		private void Awake()
		{
			Validate();
		}

		private void OnValidate()
		{
			Validate();
		}
        
		private void Validate() 
		{
			if (terrain == null)
			{
				terrain = GetComponent<Terrain>();
			}
		}
        
#endif
	}
}