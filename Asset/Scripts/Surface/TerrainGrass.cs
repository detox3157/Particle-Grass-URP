using detox3157.ParticleGrass.Chunks;
using detox3157.ParticleGrass.Core;
using UnityEngine;

namespace detox3157.ParticleGrass.Surface
{
	[RequireComponent(typeof(Terrain))]
	public class TerrainGrass : GrassSurface
	{
		[SerializeField] private Terrain terrain;
		
		private Bounds _bounds;
		private Heightmap _heightmap;
		private TerrainData _terrainData;

		public override Heightmap Heightmap => _heightmap;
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
			_heightmap.Dispose();
            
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
			_heightmap.Dispose();
			_heightmap = new Heightmap(_terrainData);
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