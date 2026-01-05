using System.Collections.Generic;
using detox3157.ParticleGrass.Chunks;
using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Logs;
using UnityEngine;

namespace detox3157.ParticleGrass.Core
{
	[ExecuteInEditMode]
	public class GrassSimulation : MonoBehaviour
	{
		public List<IGrassSurface> Surfaces { get; private set; }
		
		private IGrassConfigProvider _grassConfigProvider;
		private IGrassChunkDividerFactory _grassChunkDividerFactory;

		private void Awake()
		{
			UnityGrassLogger.Inject();
			_grassConfigProvider = new GrassConfigProvider();
			_grassChunkDividerFactory = new GrassGrassChunkDividerFactory();
		}

		private void Start()
		{
			_grassConfigProvider.Initialize();
			GrassLogs.Initialize(_grassConfigProvider.Config);
			_grassChunkDividerFactory.Initialize(_grassConfigProvider.Config);
		}

		private void OnDestroy()
		{
			_grassConfigProvider.Dispose();
		}

		private void OnEnable()
		{
			Surfaces = new List<IGrassSurface>();
			GrassSurface.OnSurfaceEnabled += Register;
			GrassSurface.OnSurfaceDisabled += Unregister;
			
#if UNITY_EDITOR
			RegisterExistingSurfaces();
#endif
		}

		private void OnDisable()
		{
			GrassSurface.OnSurfaceEnabled -= Register;
			GrassSurface.OnSurfaceDisabled -= Unregister;
		}
		
		private void Register(GrassSurface surface)
		{
			var chunkDivider = _grassChunkDividerFactory.Create();
			
			Surfaces.Add(surface);
			surface.Initialize(chunkDivider);
		}
        
		private void Unregister(GrassSurface surface)
		{
			Surfaces.Remove(surface);
			surface.Deinitialize();
		}
		
#if UNITY_EDITOR
		private void OnValidate()
		{
			Awake();
		}
		
		private void RegisterExistingSurfaces()
		{
			var surfaces = FindObjectsByType<GrassSurface>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

			foreach (var surface in surfaces)
			{
				if (!Surfaces.Contains(surface))
				{
					Register(surface);
				}
			}
		}
#endif
	}
}