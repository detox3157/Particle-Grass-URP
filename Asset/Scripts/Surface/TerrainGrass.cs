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
			TerrainCallbacks.heightmapChanged += OnHeightmapChanged;
            
			RecalculateBounds();
			ReallocateHeightmap();
            
			base.Initialize(grassChunkDivider);
		}
		
		public override void Deinitialize()
		{
			TerrainCallbacks.heightmapChanged -= OnHeightmapChanged;
			_heightmap?.Release();
            
			base.Deinitialize();
		}

		public override void ManagedUpdate()
		{
			if (!Transform.hasChanged)
			{
				return;
			}
			
			Transform.hasChanged = false;
			RecalculateBounds();
			RecalculateChunks();
		}

		private void RecalculateBounds()
		{
			_bounds = new Bounds(Transform.position + _terrainData.bounds.size * 0.5f, _terrainData.bounds.size);
		}
		
		private void ReallocateHeightmap()
		{
			_heightmap?.Release();
			_heightmap = RTHandles.Alloc(_terrainData.heightmapTexture);
		}
		
		private void OnHeightmapChanged(Terrain changedTerrain, RectInt region, bool sync)
		{
			if (terrain != changedTerrain)
			{
				return;
			}
			
			RecalculateBounds();
			RecalculateChunks();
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